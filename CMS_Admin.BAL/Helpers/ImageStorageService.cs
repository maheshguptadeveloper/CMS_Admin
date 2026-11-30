using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace CMS_Admin.BAL.Helpers
{
    public interface IImageStorageService
    {
        Task<string> SaveImageAsync(IFormFile file, string subFolder = "users");
        string? SaveBase64Image(string? base64Data, string subFolder = "users");
        bool DeleteImage(string? relativePath);
    }

    public class ImageStorageService : IImageStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IFileLoggerService _logger;

        public ImageStorageService(IWebHostEnvironment env, IFileLoggerService logger)
        {
            _env = env;
            _logger = logger;
        }

        private string GetUploadsPhysicalPath(string subFolder)
        {
            var webRoot = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
            }

            var targetDir = Path.Combine(webRoot, "uploads", subFolder);
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            return targetDir;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string subFolder = "users")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided.");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(ext)) ext = ".png";

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var targetDir = GetUploadsPhysicalPath(subFolder);
            var filePath = Path.Combine(targetDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Sync to project wwwroot to ensure persistence
            try
            {
                var projectDir = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", subFolder);
                if (!Directory.Exists(projectDir))
                {
                    Directory.CreateDirectory(projectDir);
                }
                var projectFilePath = Path.Combine(projectDir, fileName);
                File.Copy(filePath, projectFilePath, true);
            }
            catch { }

            return $"/uploads/{subFolder}/{fileName}";
        }

        public string? SaveBase64Image(string? base64Data, string subFolder = "users")
        {
            if (string.IsNullOrWhiteSpace(base64Data))
                return null;

            // If it is already a relative path, Windows physical path or full URL containing /uploads/, normalize to /uploads/...
            var normalized = base64Data.Trim().Replace('\\', '/');
            var uploadIndex = normalized.IndexOf("/uploads/", StringComparison.OrdinalIgnoreCase);
            if (uploadIndex >= 0)
            {
                return normalized.Substring(uploadIndex);
            }

            if (base64Data.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || base64Data.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return base64Data;

            try
            {
                string rawBase64 = base64Data;
                string extension = ".png";

                var match = Regex.Match(base64Data, @"^data:image/(?<type>[a-zA-Z0-9\+\-]+);base64,(?<data>.+)$");
                if (match.Success)
                {
                    var type = match.Groups["type"].Value.ToLowerInvariant();
                    extension = type switch
                    {
                        "jpeg" or "jpg" => ".jpg",
                        "webp" => ".webp",
                        "gif" => ".gif",
                        _ => ".png"
                    };
                    rawBase64 = match.Groups["data"].Value;
                }

                var bytes = Convert.FromBase64String(rawBase64);
                var fileName = $"{Guid.NewGuid():N}{extension}";
                var targetDir = GetUploadsPhysicalPath(subFolder);
                var filePath = Path.Combine(targetDir, fileName);

                File.WriteAllBytes(filePath, bytes);

                // Sync to project wwwroot to ensure persistence
                try
                {
                    var projectDir = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", subFolder);
                    if (!Directory.Exists(projectDir))
                    {
                        Directory.CreateDirectory(projectDir);
                    }
                    var projectFilePath = Path.Combine(projectDir, fileName);
                    File.Copy(filePath, projectFilePath, true);
                }
                catch { }

                return $"/uploads/{subFolder}/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to convert base64 image data to file.", ex, nameof(ImageStorageService));
                return base64Data;
            }
        }

        public bool DeleteImage(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/"))
                return false;

            try
            {
                var webRoot = _env.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
                var cleanPath = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                var fullPath = Path.Combine(webRoot, cleanPath);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete image at {relativePath}", ex, nameof(ImageStorageService));
            }

            return false;
        }
    }
}
