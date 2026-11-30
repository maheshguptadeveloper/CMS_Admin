using System.Threading.Tasks;
using CMS_Admin.Models;
using CMS_Admin.Models.AI;

namespace CMS_Admin.BAL.Services
{
    public interface IAIService
    {
        bool IsAIEnabled();
        bool IsChatEnabled();
        bool IsContentGenerationEnabled();
        string GetModelName();
        Task<AIStatusDto> GetStatusAsync();
        Task<AIChatResponse> ChatAsync(AIChatRequest request, long userId);
        Task<AINewsGenerateResponse?> GenerateNewsAsync(AINewsGenerateRequest request, long userId);
        Task<AIContentGenerateResponse?> GenerateContentAsync(AIContentGenerateRequest request, long userId);
    }
}
