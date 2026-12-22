using System.Collections.Generic;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public interface IFitGraphAIDal
    {
        long CreateConversation(long? customerId, string sessionKey, string title);
        List<AIConversationSummaryDto> GetConversations(long? customerId, string? sessionKey);
        List<AIMessageDto> GetMessages(long conversationId, long? customerId, string? sessionKey);
        long InsertMessage(long conversationId, string role, string messageText, string? groundingJson, string? extractedIntentJson, string? titleIfEmpty);
        void DeleteConversation(long conversationId, long? customerId, string? sessionKey);
        List<AIStudioProductDto> SearchProductsForIntent(string? categoryKeyword, string? brandKeyword, decimal? maxBudget, string? searchKeyword, string? specKeyword, string sortBy, int topCount);
    }
}
