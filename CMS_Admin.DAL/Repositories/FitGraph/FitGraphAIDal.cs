using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public class FitGraphAIDal : IFitGraphAIDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public FitGraphAIDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public long CreateConversation(long? customerId, string sessionKey, string title)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_AI_CreateConversation", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CmsUserId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
            cmd.Parameters.Add("@SessionKey", SqlDbType.NVarChar, 120).Value = sessionKey;
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;

            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt64(res) : 0;
        }

        public List<AIConversationSummaryDto> GetConversations(long? customerId, string? sessionKey)
        {
            var list = new List<AIConversationSummaryDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_AI_GetConversations", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CmsUserId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
            cmd.Parameters.Add("@SessionKey", SqlDbType.NVarChar, 120).Value = (object?)sessionKey ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AIConversationSummaryDto
                {
                    ConversationId = reader.GetInt64(reader.GetOrdinal("AIConversationId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    StartedAtUtc = reader.GetDateTime(reader.GetOrdinal("StartedAtUtc")),
                    LastActivityAtUtc = reader.GetDateTime(reader.GetOrdinal("LastActivityAtUtc"))
                });
            }
            return list;
        }

        public List<AIMessageDto> GetMessages(long conversationId, long? customerId, string? sessionKey)
        {
            var list = new List<AIMessageDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_AI_GetMessages", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@AIConversationId", SqlDbType.BigInt).Value = conversationId;
            cmd.Parameters.Add("@CmsUserId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
            cmd.Parameters.Add("@SessionKey", SqlDbType.NVarChar, 120).Value = (object?)sessionKey ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var grounding = reader.IsDBNull(reader.GetOrdinal("GroundingJson")) ? null : reader.GetString(reader.GetOrdinal("GroundingJson"));
                var intentJson = reader.IsDBNull(reader.GetOrdinal("ExtractedIntentJson")) ? null : reader.GetString(reader.GetOrdinal("ExtractedIntentJson"));

                list.Add(new AIMessageDto
                {
                    MessageId = reader.GetInt64(reader.GetOrdinal("AIMessageId")),
                    ConversationId = reader.GetInt64(reader.GetOrdinal("AIConversationId")),
                    Role = reader.GetString(reader.GetOrdinal("Role")),
                    MessageText = reader.GetString(reader.GetOrdinal("MessageText")),
                    Products = string.IsNullOrWhiteSpace(grounding) ? null : SafeDeserialize<List<AIStudioProductDto>>(grounding),
                    ExtractedIntent = string.IsNullOrWhiteSpace(intentJson) ? null : SafeDeserialize<ExtractedShoppingIntent>(intentJson),
                    CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
                });
            }
            return list;
        }

        public long InsertMessage(long conversationId, string role, string messageText, string? groundingJson, string? extractedIntentJson, string? titleIfEmpty)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_AI_InsertMessage", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@AIConversationId", SqlDbType.BigInt).Value = conversationId;
            cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;
            cmd.Parameters.Add("@MessageText", SqlDbType.NVarChar, -1).Value = messageText;
            cmd.Parameters.Add("@GroundingJson", SqlDbType.NVarChar, -1).Value = (object?)groundingJson ?? DBNull.Value;
            cmd.Parameters.Add("@ExtractedIntentJson", SqlDbType.NVarChar, -1).Value = (object?)extractedIntentJson ?? DBNull.Value;
            cmd.Parameters.Add("@TitleIfEmpty", SqlDbType.NVarChar, 200).Value = (object?)titleIfEmpty ?? DBNull.Value;

            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt64(res) : 0;
        }

        public void DeleteConversation(long conversationId, long? customerId, string? sessionKey)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_AI_DeleteConversation", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@AIConversationId", SqlDbType.BigInt).Value = conversationId;
            cmd.Parameters.Add("@CmsUserId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
            cmd.Parameters.Add("@SessionKey", SqlDbType.NVarChar, 120).Value = (object?)sessionKey ?? DBNull.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<AIStudioProductDto> SearchProductsForIntent(
            string? categoryKeyword,
            string? brandKeyword,
            decimal? maxBudget,
            string? searchKeyword,
            string? specKeyword,
            string sortBy,
            int topCount)
        {
            var products = new Dictionary<long, AIStudioProductDto>();
            var ordered = new List<AIStudioProductDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_AI_SearchProductsForIntent", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CategoryKeyword", SqlDbType.NVarChar, 100).Value = (object?)categoryKeyword ?? DBNull.Value;
            cmd.Parameters.Add("@BrandKeyword", SqlDbType.NVarChar, 100).Value = (object?)brandKeyword ?? DBNull.Value;
            cmd.Parameters.Add("@MaxBudget", SqlDbType.Decimal).Value = (object?)maxBudget ?? DBNull.Value;
            cmd.Parameters.Add("@SearchKeyword", SqlDbType.NVarChar, 200).Value = (object?)searchKeyword ?? DBNull.Value;
            cmd.Parameters.Add("@SpecKeyword", SqlDbType.NVarChar, 100).Value = (object?)specKeyword ?? DBNull.Value;
            cmd.Parameters.Add("@SortBy", SqlDbType.NVarChar, 30).Value = sortBy;
            cmd.Parameters.Add("@TopCount", SqlDbType.Int).Value = topCount;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var item = new AIStudioProductDto
                {
                    ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                    Sku = reader.GetString(reader.GetOrdinal("SKU")),
                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    BrandId = reader.IsDBNull(reader.GetOrdinal("BrandId")) ? null : reader.GetInt32(reader.GetOrdinal("BrandId")),
                    BrandName = reader.IsDBNull(reader.GetOrdinal("BrandName")) ? null : reader.GetString(reader.GetOrdinal("BrandName")),
                    ShortDescription = reader.IsDBNull(reader.GetOrdinal("ShortDescription")) ? null : reader.GetString(reader.GetOrdinal("ShortDescription")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    CompareAtPrice = reader.IsDBNull(reader.GetOrdinal("CompareAtPrice")) ? null : reader.GetDecimal(reader.GetOrdinal("CompareAtPrice")),
                    CurrencyCode = reader.GetString(reader.GetOrdinal("CurrencyCode")),
                    StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                    IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                    WarrantyMonths = reader.IsDBNull(reader.GetOrdinal("WarrantyMonths")) ? null : reader.GetInt16(reader.GetOrdinal("WarrantyMonths")),
                    PrimaryImageUrl = reader.IsDBNull(reader.GetOrdinal("PrimaryImageUrl")) ? null : reader.GetString(reader.GetOrdinal("PrimaryImageUrl"))
                };
                products[item.ProductId] = item;
                ordered.Add(item);
            }

            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    var pid = reader.GetInt64(reader.GetOrdinal("ProductId"));
                    if (!products.TryGetValue(pid, out var prod)) continue;

                    var attr = new FitProductAttributeDto
                    {
                        ProductAttributeId = reader.GetInt64(reader.GetOrdinal("ProductAttributeId")),
                        ProductId = pid,
                        AttributeKey = reader.GetString(reader.GetOrdinal("AttributeKey")),
                        AttributeValue = reader.GetString(reader.GetOrdinal("AttributeValue")),
                        Unit = reader.IsDBNull(reader.GetOrdinal("Unit")) ? null : reader.GetString(reader.GetOrdinal("Unit")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        SourceNote = reader.IsDBNull(reader.GetOrdinal("SourceNote")) ? null : reader.GetString(reader.GetOrdinal("SourceNote"))
                    };
                    prod.Attributes.Add(attr);

                    var keyLower = attr.AttributeKey.ToLowerInvariant();
                    var valDisplay = string.IsNullOrWhiteSpace(attr.Unit) ? attr.AttributeValue : $"{attr.AttributeValue} {attr.Unit}";
                    if (keyLower.Contains("processor") || keyLower.Contains("cpu")) prod.Processor ??= valDisplay;
                    else if (keyLower.Contains("ram") || keyLower.Contains("memory")) prod.Ram ??= valDisplay;
                    else if (keyLower.Contains("storage") || keyLower.Contains("ssd")) prod.Storage ??= valDisplay;
                }
            }

            return ordered;
        }

        private static T? SafeDeserialize<T>(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<T>(json, JsonOpts);
            }
            catch
            {
                return default;
            }
        }
    }
}
