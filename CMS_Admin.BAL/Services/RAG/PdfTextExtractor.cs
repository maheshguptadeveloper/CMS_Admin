using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace CMS_Admin.BAL.Services.RAG
{
    public class PdfTextExtractor : IDocumentTextExtractor
    {
        public bool CanHandle(string fileExtension)
        {
            return string.Equals(fileExtension, ".pdf", StringComparison.OrdinalIgnoreCase);
        }

        public Task<string> ExtractTextAsync(Stream fileStream, string fileName)
        {
            if (fileStream == null)
            {
                throw new ArgumentNullException(nameof(fileStream));
            }

            if (fileStream.CanSeek)
            {
                fileStream.Position = 0;
            }

            // Copy to memory stream if needed to ensure seekable access
            MemoryStream? memStream = null;
            Stream streamToUse;

            if (fileStream.CanSeek)
            {
                streamToUse = fileStream;
            }
            else
            {
                memStream = new MemoryStream();
                fileStream.CopyTo(memStream);
                memStream.Position = 0;
                streamToUse = memStream;
            }

            try
            {
                using var pdf = PdfDocument.Open(streamToUse);
                var sb = new StringBuilder();

                foreach (var page in pdf.GetPages())
                {
                    var pageText = page.Text;
                    if (!string.IsNullOrWhiteSpace(pageText))
                    {
                        sb.AppendLine(pageText);
                    }
                }

                return Task.FromResult(sb.ToString().Trim());
            }
            finally
            {
                memStream?.Dispose();
            }
        }
    }
}
