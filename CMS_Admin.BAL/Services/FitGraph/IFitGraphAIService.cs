using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public interface IFitGraphAIService
    {
        Task<AIStudioChatResponse> ChatAsync(AIStudioChatRequest request, long? customerId, string sessionKey, CancellationToken ct = default);
        List<AIConversationSummaryDto> GetConversations(long? customerId, string? sessionKey);
        List<AIMessageDto> GetMessages(long conversationId, long? customerId, string? sessionKey);
        void DeleteConversation(long conversationId, long? customerId, string? sessionKey);
    }
}
