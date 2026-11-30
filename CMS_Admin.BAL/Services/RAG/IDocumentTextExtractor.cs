using System.IO;
using System.Threading.Tasks;

namespace CMS_Admin.BAL.Services.RAG
{
    public interface IDocumentTextExtractor
    {
        bool CanHandle(string fileExtension);
        Task<string> ExtractTextAsync(Stream fileStream, string fileName);
    }
}
