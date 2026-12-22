using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public class FitGraphCatalogueDal : IFitGraphCatalogueDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public FitGraphCatalogueDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<FitCategoryDto> GetCategories()
        {
            var list = new List<FitCategoryDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Catalogue_GetCategories", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new FitCategoryDto
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    ParentCategoryId = reader.IsDBNull(reader.GetOrdinal("ParentCategoryId")) ? null : reader.GetInt32(reader.GetOrdinal("ParentCategoryId")),
                    CategoryCode = reader.GetString(reader.GetOrdinal("CategoryCode")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    ProductCount = reader.GetInt32(reader.GetOrdinal("ProductCount"))
                });
            }
            return list;
        }

        public List<FitBrandDto> GetBrands()
        {
            var list = new List<FitBrandDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Catalogue_GetBrands", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new FitBrandDto
                {
                    BrandId = reader.GetInt32(reader.GetOrdinal("BrandId")),
                    BrandName = reader.GetString(reader.GetOrdinal("BrandName")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug"))
                });
            }
            return list;
        }

        public FitProductSearchResultDto SearchProducts(FitProductSearchQuery query)
        {
            var result = new FitProductSearchResultDto
            {
                Page = query.Page < 1 ? 1 : query.Page,
                PageSize = query.PageSize < 1 ? 24 : Math.Min(query.PageSize, 60)
            };

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Catalogue_SearchProducts", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = (object?)query.Search ?? DBNull.Value;
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object?)query.CategoryId ?? DBNull.Value;
            cmd.Parameters.Add("@BrandId", SqlDbType.Int).Value = (object?)query.BrandId ?? DBNull.Value;
            cmd.Parameters.Add("@BrandIds", SqlDbType.NVarChar, 200).Value = (object?)query.BrandIds ?? DBNull.Value;
            cmd.Parameters.Add("@MinPrice", SqlDbType.Decimal).Value = (object?)query.MinPrice ?? DBNull.Value;
            cmd.Parameters.Add("@MaxPrice", SqlDbType.Decimal).Value = (object?)query.MaxPrice ?? DBNull.Value;
            cmd.Parameters.Add("@InStockOnly", SqlDbType.Bit).Value = query.InStockOnly;
            cmd.Parameters.Add("@Availability", SqlDbType.NVarChar, 20).Value = query.Availability ?? "all";
            cmd.Parameters.Add("@HasDiscount", SqlDbType.Bit).Value = query.HasDiscount;
            cmd.Parameters.Add("@SpecKey", SqlDbType.NVarChar, 100).Value = (object?)query.SpecKey ?? DBNull.Value;
            cmd.Parameters.Add("@SpecValue", SqlDbType.NVarChar, 500).Value = (object?)query.SpecValue ?? DBNull.Value;
            cmd.Parameters.Add("@SortBy", SqlDbType.NVarChar, 30).Value = query.SortBy ?? "relevance";
            cmd.Parameters.Add("@Page", SqlDbType.Int).Value = result.Page;
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = result.PageSize;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (result.TotalCount == 0)
                {
                    result.TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"));
                }

                result.Items.Add(new FitProductListItemDto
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
                });
            }

            return result;
        }

        public FitProductDetailDto? GetProductById(long productId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Catalogue_GetProductById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            var detail = new FitProductDetailDto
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
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                CompareAtPrice = reader.IsDBNull(reader.GetOrdinal("CompareAtPrice")) ? null : reader.GetDecimal(reader.GetOrdinal("CompareAtPrice")),
                CurrencyCode = reader.GetString(reader.GetOrdinal("CurrencyCode")),
                StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                WarrantyMonths = reader.IsDBNull(reader.GetOrdinal("WarrantyMonths")) ? null : reader.GetInt16(reader.GetOrdinal("WarrantyMonths"))
            };

            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    var img = new FitProductImageDto
                    {
                        ProductImageId = reader.GetInt64(reader.GetOrdinal("ProductImageId")),
                        ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                        ImageUrl = reader.GetString(reader.GetOrdinal("ImageUrl")),
                        AltText = reader.IsDBNull(reader.GetOrdinal("AltText")) ? null : reader.GetString(reader.GetOrdinal("AltText")),
                        DisplayOrder = reader.GetInt16(reader.GetOrdinal("DisplayOrder")),
                        IsPrimary = reader.GetBoolean(reader.GetOrdinal("IsPrimary")),
                        ImageSource = reader.GetString(reader.GetOrdinal("ImageSource"))
                    };
                    if (img.IsPrimary && string.IsNullOrEmpty(detail.PrimaryImageUrl))
                    {
                        detail.PrimaryImageUrl = img.ImageUrl;
                    }
                    detail.Images.Add(img);
                }
            }

            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    detail.Attributes.Add(new FitProductAttributeDto
                    {
                        ProductAttributeId = reader.GetInt64(reader.GetOrdinal("ProductAttributeId")),
                        ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                        AttributeKey = reader.GetString(reader.GetOrdinal("AttributeKey")),
                        AttributeValue = reader.GetString(reader.GetOrdinal("AttributeValue")),
                        Unit = reader.IsDBNull(reader.GetOrdinal("Unit")) ? null : reader.GetString(reader.GetOrdinal("Unit")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        SourceNote = reader.IsDBNull(reader.GetOrdinal("SourceNote")) ? null : reader.GetString(reader.GetOrdinal("SourceNote"))
                    });
                }
            }

            return detail;
        }

        public FitStorefrontConfigDto GetStorefrontConfig()
        {
            var dto = new FitStorefrontConfigDto();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Catalogue_GetStorefrontConfig", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var key = reader.GetString(reader.GetOrdinal("SettingKey"));
                var val = reader.IsDBNull(reader.GetOrdinal("SettingValue")) ? string.Empty : reader.GetString(reader.GetOrdinal("SettingValue"));
                dto.Settings[key] = val;
            }
            return dto;
        }

        public FitCatalogueFiltersDto GetFilters(int? categoryId)
        {
            var dto = new FitCatalogueFiltersDto();
            var groups = new Dictionary<string, FitSpecFacetGroupDto>(StringComparer.OrdinalIgnoreCase);

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Catalogue_GetFilters", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object?)categoryId ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                dto.MinPrice = reader.GetDecimal(reader.GetOrdinal("MinPrice"));
                dto.MaxPrice = reader.GetDecimal(reader.GetOrdinal("MaxPrice"));
            }

            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    var key = reader.GetString(reader.GetOrdinal("AttributeKey"));
                    var val = reader.GetString(reader.GetOrdinal("AttributeValue"));
                    var cnt = reader.GetInt32(reader.GetOrdinal("ProductCount"));

                    if (!groups.TryGetValue(key, out var group))
                    {
                        group = new FitSpecFacetGroupDto { AttributeKey = key };
                        groups[key] = group;
                        dto.Specifications.Add(group);
                    }
                    group.Options.Add(new FitSpecFacetOptionDto { Value = val, ProductCount = cnt });
                }
            }

            return dto;
        }

        public FitCompatibilityResultDto CheckCompatibility(long productId, long targetProductId)
        {
            var res = new FitCompatibilityResultDto
            {
                ProductId = productId,
                TargetProductId = targetProductId,
                Status = "Not Verified",
                Explanation = "No verified compatibility rule exists in the database for this product pair yet.",
                IsVerified = false
            };

            if (productId == targetProductId)
            {
                res.Explanation = "Please select a different product to check compatibility.";
                return res;
            }

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_GetCompatibility", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
            cmd.Parameters.Add("@TargetProductId", SqlDbType.BigInt).Value = targetProductId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var cType = reader.GetString(reader.GetOrdinal("CompatibilityType"));
                var isVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified"));
                res.CompatibilityType = cType;
                res.ConfidenceScore = reader.IsDBNull(reader.GetOrdinal("ConfidenceScore")) ? null : reader.GetDecimal(reader.GetOrdinal("ConfidenceScore"));
                res.IsVerified = isVerified;
                res.Explanation = reader.IsDBNull(reader.GetOrdinal("EvidenceNote"))
                    ? $"Compatibility type: {cType}."
                    : reader.GetString(reader.GetOrdinal("EvidenceNote"));

                res.Status = !isVerified
                    ? "Not Verified"
                    : cType.Contains("Partial", StringComparison.OrdinalIgnoreCase)
                        ? "Partially Compatible"
                        : cType.Contains("Incompatible", StringComparison.OrdinalIgnoreCase) || cType.Contains("Not", StringComparison.OrdinalIgnoreCase)
                            ? "Not Compatible"
                            : "Compatible";
            }

            return res;
        }

        public FitProductAlternativesDto GetAlternatives(long productId)
        {
            var dto = new FitProductAlternativesDto();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_GetAlternatives", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) dto.Similar.Add(MapListItem(reader));
            if (reader.NextResult()) while (reader.Read()) dto.Better.Add(MapListItem(reader));
            if (reader.NextResult()) while (reader.Read()) dto.Budget.Add(MapListItem(reader));

            return dto;
        }

        public FitProductReviewSummaryDto GetReviews(long productId)
        {
            var summary = new FitProductReviewSummaryDto();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_GetReviews", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var rating = reader.GetByte(reader.GetOrdinal("Rating"));
                summary.Reviews.Add(new FitProductReviewDto
                {
                    ProductReviewId = reader.GetInt64(reader.GetOrdinal("ProductReviewId")),
                    ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                    ReviewerName = reader.GetString(reader.GetOrdinal("ReviewerName")),
                    Rating = rating,
                    Title = reader.IsDBNull(reader.GetOrdinal("Title")) ? null : reader.GetString(reader.GetOrdinal("Title")),
                    Comment = reader.GetString(reader.GetOrdinal("Comment")),
                    IsVerifiedPurchase = reader.GetBoolean(reader.GetOrdinal("IsVerifiedPurchase")),
                    CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
                });
                if (summary.Distribution.ContainsKey(rating)) summary.Distribution[rating]++;
            }

            summary.TotalReviews = summary.Reviews.Count;
            if (summary.TotalReviews > 0)
            {
                summary.AverageRating = Math.Round(summary.Reviews.Average(r => (double)r.Rating), 1);
            }
            return summary;
        }

        public long AddReview(long productId, long customerId, string reviewerName, CreateProductReviewRequest request)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_AddReview", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
            cmd.Parameters.Add("@ReviewerName", SqlDbType.NVarChar, 150).Value = reviewerName;
            cmd.Parameters.Add("@Rating", SqlDbType.TinyInt).Value = request.Rating;
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = (object?)request.Title?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 2000).Value = request.Comment.Trim();

            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt64(res) : 0;
        }

        public List<FitProductQuestionDto> GetQuestions(long productId)
        {
            var list = new List<FitProductQuestionDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_GetQuestions", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new FitProductQuestionDto
                {
                    ProductQuestionId = reader.GetInt64(reader.GetOrdinal("ProductQuestionId")),
                    ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                    AskerName = reader.GetString(reader.GetOrdinal("AskerName")),
                    QuestionText = reader.GetString(reader.GetOrdinal("QuestionText")),
                    AnswerText = reader.IsDBNull(reader.GetOrdinal("AnswerText")) ? null : reader.GetString(reader.GetOrdinal("AnswerText")),
                    AnsweredBy = reader.IsDBNull(reader.GetOrdinal("AnsweredBy")) ? null : reader.GetString(reader.GetOrdinal("AnsweredBy")),
                    IsVerifiedAnswer = reader.GetBoolean(reader.GetOrdinal("IsVerifiedAnswer")),
                    CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
                });
            }
            return list;
        }

        public long AddQuestion(long productId, long? customerId, string askerName, string questionText)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_AddQuestion", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
            cmd.Parameters.Add("@AskerName", SqlDbType.NVarChar, 150).Value = askerName;
            cmd.Parameters.Add("@QuestionText", SqlDbType.NVarChar, 1000).Value = questionText.Trim();

            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt64(res) : 0;
        }

        public List<FitProductDetailDto> GetProductsForComparison(List<long> productIds)
        {
            var map = new Dictionary<long, FitProductDetailDto>();
            var ordered = new List<FitProductDetailDto>();
            if (productIds == null || productIds.Count == 0) return ordered;

            var idsCsv = string.Join(",", productIds.Distinct().Take(4));
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_CompareByIds", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductIds", SqlDbType.NVarChar, 200).Value = idsCsv;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var item = MapListItem(reader);
                var detail = new FitProductDetailDto
                {
                    ProductId = item.ProductId,
                    Sku = item.Sku,
                    ProductName = item.ProductName,
                    Slug = item.Slug,
                    CategoryId = item.CategoryId,
                    CategoryName = item.CategoryName,
                    BrandId = item.BrandId,
                    BrandName = item.BrandName,
                    ShortDescription = item.ShortDescription,
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    Price = item.Price,
                    CompareAtPrice = item.CompareAtPrice,
                    CurrencyCode = item.CurrencyCode,
                    StockQuantity = item.StockQuantity,
                    IsVerified = item.IsVerified,
                    WarrantyMonths = item.WarrantyMonths,
                    PrimaryImageUrl = item.PrimaryImageUrl
                };
                map[detail.ProductId] = detail;
                ordered.Add(detail);
            }

            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    var pid = reader.GetInt64(reader.GetOrdinal("ProductId"));
                    if (!map.TryGetValue(pid, out var prod)) continue;
                    prod.Attributes.Add(new FitProductAttributeDto
                    {
                        ProductAttributeId = reader.GetInt64(reader.GetOrdinal("ProductAttributeId")),
                        ProductId = pid,
                        AttributeKey = reader.GetString(reader.GetOrdinal("AttributeKey")),
                        AttributeValue = reader.GetString(reader.GetOrdinal("AttributeValue")),
                        Unit = reader.IsDBNull(reader.GetOrdinal("Unit")) ? null : reader.GetString(reader.GetOrdinal("Unit")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        SourceNote = reader.IsDBNull(reader.GetOrdinal("SourceNote")) ? null : reader.GetString(reader.GetOrdinal("SourceNote"))
                    });
                }
            }

            return ordered;
        }

        public List<FitProductListItemDto> GetCompareAlternatives(List<long> productIds)
        {
            var list = new List<FitProductListItemDto>();
            if (productIds == null || productIds.Count == 0) return list;

            var idsCsv = string.Join(",", productIds.Distinct().Take(4));
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Product_GetCompareAlternatives", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductIds", SqlDbType.NVarChar, 200).Value = idsCsv;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapListItem(reader));
            return list;
        }

        private static FitProductListItemDto MapListItem(SqlDataReader reader)
        {
            return new FitProductListItemDto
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
        }

        public StorefrontOffersDto GetPublicOffers()
        {
            var dto = new StorefrontOffersDto();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using (var pCmd = new SqlCommand(@"
                SELECT PromotionId, Title, PromoType, DiscountPercent, StartDateUtc, EndDateUtc, IsActive
                FROM fit.Promotion
                WHERE IsActive = 1 AND (EndDateUtc IS NULL OR EndDateUtc >= SYSUTCDATETIME())
                ORDER BY PromotionId DESC;", conn))
            using (var r = pCmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dto.Promotions.Add(new AdminPromotionDto
                    {
                        PromotionId = r.GetInt32(0),
                        Title = r.GetString(1),
                        PromoType = r.GetString(2),
                        DiscountPercent = r.GetDecimal(3),
                        StartDateUtc = r.GetDateTime(4),
                        EndDateUtc = r.IsDBNull(5) ? null : r.GetDateTime(5),
                        IsActive = r.GetBoolean(6)
                    });
                }
            }
            using (var cCmd = new SqlCommand(@"
                SELECT CouponId, Code, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount, UsageLimit, UsedCount, ExpiresAtUtc, IsActive
                FROM fit.Coupon
                WHERE IsActive = 1 AND (ExpiresAtUtc IS NULL OR ExpiresAtUtc >= SYSUTCDATETIME())
                ORDER BY CouponId DESC;", conn))
            using (var r = cCmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dto.Coupons.Add(new AdminCouponDto
                    {
                        CouponId = r.GetInt32(0),
                        Code = r.GetString(1),
                        DiscountType = r.GetString(2),
                        DiscountValue = r.GetDecimal(3),
                        MinOrderAmount = r.GetDecimal(4),
                        MaxDiscountAmount = r.IsDBNull(5) ? null : r.GetDecimal(5),
                        UsageLimit = r.IsDBNull(6) ? null : r.GetInt32(6),
                        UsedCount = r.GetInt32(7),
                        ExpiresAtUtc = r.IsDBNull(8) ? null : r.GetDateTime(8),
                        IsActive = r.GetBoolean(9)
                    });
                }
            }
            return dto;
        }

        public ValidateCouponResponseDto ValidateCoupon(string code, decimal orderAmount)
        {
            var normalized = (code ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(normalized))
                return new ValidateCouponResponseDto { Valid = false, Message = "Enter a coupon code." };

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand(@"
                SELECT TOP 1 Code, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount, UsageLimit, UsedCount, ExpiresAtUtc, IsActive
                FROM fit.Coupon WHERE Code = @Code;", conn);
            cmd.Parameters.AddWithValue("@Code", normalized);
            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read())
                return new ValidateCouponResponseDto { Valid = false, Code = normalized, Message = "Invalid coupon code." };

            var isActive = r.GetBoolean(8);
            var exp = r.IsDBNull(7) ? (DateTime?)null : r.GetDateTime(7);
            var limit = r.IsDBNull(5) ? (int?)null : r.GetInt32(5);
            var used = r.GetInt32(6);
            var minOrder = r.GetDecimal(3);
            var type = r.GetString(1);
            var val = r.GetDecimal(2);
            var maxDisc = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4);

            if (!isActive || (exp.HasValue && exp.Value < DateTime.UtcNow))
                return new ValidateCouponResponseDto { Valid = false, Code = normalized, Message = "This coupon has expired or is inactive." };
            if (limit.HasValue && used >= limit.Value)
                return new ValidateCouponResponseDto { Valid = false, Code = normalized, Message = "Coupon usage limit reached." };
            if (orderAmount < minOrder)
                return new ValidateCouponResponseDto { Valid = false, Code = normalized, Message = $"Minimum order amount ₹{minOrder:N0} required for {normalized}." };

            decimal discount = type.Equals("Percent", StringComparison.OrdinalIgnoreCase)
                ? Math.Round(orderAmount * (val / 100m), 2)
                : val;
            if (maxDisc.HasValue && maxDisc.Value > 0)
                discount = Math.Min(discount, maxDisc.Value);
            discount = Math.Min(discount, orderAmount);

            return new ValidateCouponResponseDto
            {
                Valid = true,
                Code = normalized,
                DiscountAmount = discount,
                Message = $"Coupon {normalized} applied! You save ₹{discount:N0}."
            };
        }
    }
}
