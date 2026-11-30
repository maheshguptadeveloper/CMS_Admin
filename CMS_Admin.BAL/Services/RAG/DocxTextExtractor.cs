using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CMS_Admin.BAL.Services.RAG
{
    public class DocxTextExtractor : IDocumentTextExtractor
    {
        public bool CanHandle(string fileExtension)
        {
            return string.Equals(fileExtension, ".docx", StringComparison.OrdinalIgnoreCase);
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
                using var archive = new ZipArchive(streamToUse, ZipArchiveMode.Read, leaveOpen: true);
                var documentEntry = archive.GetEntry("word/document.xml");

                if (documentEntry == null)
                {
                    return Task.FromResult(string.Empty);
                }

                using var entryStream = documentEntry.Open();
                var xDoc = XDocument.Load(entryStream);

                XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                var paragraphs = xDoc.Descendants(w + "p")
                    .Select(p => string.Join("", p.Descendants(w + "t").Select(t => t.Value)))
                    .Where(text => !string.IsNullOrWhiteSpace(text));

                var fullText = string.Join(Environment.NewLine, paragraphs);
                return Task.FromResult(fullText.Trim());
            }
            finally
            {
                memStream?.Dispose();
            }
        }
    }
}
