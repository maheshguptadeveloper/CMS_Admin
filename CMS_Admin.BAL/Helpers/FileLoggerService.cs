using System;
using System.IO;

namespace CMS_Admin.BAL.Helpers
{
    public interface IFileLoggerService
    {
        void LogInformation(string message, string? source = null);
        void LogWarning(string message, string? source = null);
        void LogError(string message, Exception? ex = null, string? source = null);
    }

    public class FileLoggerService : IFileLoggerService
    {
        private static readonly object _lock = new object();
        private readonly string _logDirectory;

        public FileLoggerService(string? customPath = null)
        {
            _logDirectory = !string.IsNullOrWhiteSpace(customPath) 
                ? customPath 
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }

        public void LogInformation(string message, string? source = null)
        {
            WriteLog("INFO", message, null, source);
        }

        public void LogWarning(string message, string? source = null)
        {
            WriteLog("WARN", message, null, source);
        }

        public void LogError(string message, Exception? ex = null, string? source = null)
        {
            WriteLog("ERROR", message, ex, source);
        }

        private void WriteLog(string level, string message, Exception? ex, string? source)
        {
            lock (_lock)
            {
                try
                {
                    string dateStr = DateTime.Now.ToString("yyyy-MM-dd");
                    string filePath = Path.Combine(_logDirectory, $"App_Log_{dateStr}.txt");

                    using (var writer = new StreamWriter(filePath, append: true))
                    {
                        writer.WriteLine("--------------------------------------------------------------------------------");
                        writer.WriteLine($"Timestamp : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
                        writer.WriteLine($"Level     : {level}");
                        if (!string.IsNullOrEmpty(source))
                        {
                            writer.WriteLine($"Source    : {source}");
                        }
                        writer.WriteLine($"Message   : {message}");

                        if (ex != null)
                        {
                            writer.WriteLine($"Exception : {ex.GetType().FullName}: {ex.Message}");
                            writer.WriteLine($"StackTrace: {ex.StackTrace}");
                            if (ex.InnerException != null)
                            {
                                writer.WriteLine($"InnerEx   : {ex.InnerException.Message}");
                            }
                        }
                        writer.WriteLine();
                    }
                }
                catch
                {
                    // Fail silently so logging never breaks request execution
                }
            }
        }
    }
}

