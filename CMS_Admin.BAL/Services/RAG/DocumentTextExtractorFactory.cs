using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CMS_Admin.BAL.Services.RAG
{
    public interface IDocumentTextExtractorFactory
    {
        IDocumentTextExtractor GetExtractor(string fileExtensionOrPath);
        bool IsSupported(string fileExtensionOrPath);
    }

    public class DocumentTextExtractorFactory : IDocumentTextExtractorFactory
    {
        private readonly IEnumerable<IDocumentTextExtractor> _extractors;

        public DocumentTextExtractorFactory(IEnumerable<IDocumentTextExtractor> extractors)
        {
            _extractors = extractors ?? throw new ArgumentNullException(nameof(extractors));
        }

        public IDocumentTextExtractor GetExtractor(string fileExtensionOrPath)
        {
            var ext = GetNormalizedExtension(fileExtensionOrPath);
            var extractor = _extractors.FirstOrDefault(e => e.CanHandle(ext));

            if (extractor == null)
            {
                throw new NotSupportedException($"Unsupported file format '{ext}'. Only .txt, .pdf, and .docx are supported.");
            }

            return extractor;
        }

        public bool IsSupported(string fileExtensionOrPath)
        {
            var ext = GetNormalizedExtension(fileExtensionOrPath);
            return _extractors.Any(e => e.CanHandle(ext));
        }

        private static string GetNormalizedExtension(string fileExtensionOrPath)
        {
            if (string.IsNullOrWhiteSpace(fileExtensionOrPath))
            {
                return string.Empty;
            }

            var ext = Path.GetExtension(fileExtensionOrPath);
            if (string.IsNullOrEmpty(ext))
            {
                ext = fileExtensionOrPath.StartsWith(".") ? fileExtensionOrPath : "." + fileExtensionOrPath;
            }

            return ext.ToLowerInvariant();
        }
    }
}
