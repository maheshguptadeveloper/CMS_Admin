using System;
using System.Collections.Generic;
using System.Linq;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public class CompatibilityService : ICompatibilityService
    {
        private readonly ICompatibilityDal _compatDal;
        private readonly IFitGraphCatalogueDal _catalogueDal;

        public CompatibilityService(ICompatibilityDal compatDal, IFitGraphCatalogueDal catalogueDal)
        {
            _compatDal = compatDal;
            _catalogueDal = catalogueDal;
        }

        public List<CompatibilityConnectionTypeDto> GetConnectionTypes() => _compatDal.GetConnectionTypes();

        public List<CustomerOwnedProductDto> GetOwnedProducts(long customerId) => _compatDal.GetOwnedProducts(customerId);

        public long RegisterOwnedProduct(long customerId, RegisterOwnedProductRequest request)
            => _compatDal.RegisterOwnedProduct(customerId, request);

        public bool DeleteOwnedProduct(long ownedProductId, long customerId)
            => _compatDal.DeleteOwnedProduct(ownedProductId, customerId);

        public CompatibilityCheckResponseDto EvaluateCompatibility(CompatibilityCheckRequest request, long? customerId)
        {
            var prodB = _catalogueDal.GetProductById(request.ProductBId);
            var prodBName = prodB?.ProductName ?? $"Product #{request.ProductBId}";

            long? prodAId = request.ProductAId;
            var prodAName = request.ProductACustomName ?? "Your Device";

            // Resolve owned product if provided (verifying customer ownership!)
            if (request.OwnedProductId.HasValue && customerId.HasValue)
            {
                var owned = _compatDal.GetOwnedProducts(customerId.Value)
                    .FirstOrDefault(o => o.CustomerOwnedProductId == request.OwnedProductId.Value);
                if (owned != null)
                {
                    prodAId = owned.ProductId;
                    prodAName = owned.ProductName;
                }
            }

            var prodA = prodAId.HasValue ? _catalogueDal.GetProductById(prodAId.Value) : null;
            if (prodA != null) prodAName = prodA.ProductName;

            var response = new CompatibilityCheckResponseDto
            {
                ProductAId = prodAId,
                ProductBId = request.ProductBId,
                ProductAName = prodAName,
                ProductBName = prodBName,
                ConnectionType = request.ConnectionType
            };

            if (prodB == null)
            {
                response.Status = "Not Verified";
                response.SimpleExplanation = "Target catalogue product was not found.";
                response.EvidenceBasis = "Missing product record.";
                return response;
            }

            // 1. Check verified compatibility rule in fit.ProductCompatibility
            if (prodAId.HasValue)
            {
                var rule = _catalogueDal.CheckCompatibility(prodAId.Value, request.ProductBId);
                response.Status = rule.Status;
                response.IsVerified = rule.IsVerified;
                response.ConfidenceScore = rule.ConfidenceScore;

                if (rule.IsVerified)
                {
                    response.SimpleExplanation = $"{prodAName} and {prodBName} are {rule.Status.ToLowerInvariant()} based on verified compatibility rules.";
                    response.TechnicalExplanation = rule.Explanation;
                    response.EvidenceBasis = "Configured & Verified Compatibility Rule (fit.ProductCompatibility)";
                }
                else
                {
                    response.SimpleExplanation = $"Sufficient verified compatibility evidence is not yet recorded between {prodAName} and {prodBName}.";
                    response.TechnicalExplanation = rule.Explanation;
                    response.PotentialIssues = "Ports, wattage, or protocol compatibility cannot be confirmed until verified specifications are added.";
                    response.EvidenceBasis = "No verified rule found in fit.ProductCompatibility";
                }
            }
            else
            {
                // Manual customer-entered device: never claim verified compatibility!
                response.Status = "Not Verified";
                response.IsVerified = false;
                response.SimpleExplanation = $"'{prodAName}' is a manually entered device without verified manufacturer specifications.";
                response.TechnicalExplanation = "Manual entries cannot be automatically verified against catalogue hardware rules.";
                response.PotentialIssues = "Verify physical connectors, wattage, and OS/driver support before purchasing.";
                response.EvidenceBasis = "Customer-provided manual entry (Unverified)";
            }

            // 2. Compare technical attributes between Product A and Product B
            if (prodA != null)
            {
                var allKeys = prodA.Attributes.Select(a => a.AttributeKey)
                    .Concat(prodB.Attributes.Select(b => b.AttributeKey))
                    .Distinct(StringComparer.OrdinalIgnoreCase);

                foreach (var key in allKeys)
                {
                    var aAttr = prodA.Attributes.FirstOrDefault(x => string.Equals(x.AttributeKey, key, StringComparison.OrdinalIgnoreCase));
                    var bAttr = prodB.Attributes.FirstOrDefault(x => string.Equals(x.AttributeKey, key, StringComparison.OrdinalIgnoreCase));

                    var aVal = aAttr != null ? (string.IsNullOrWhiteSpace(aAttr.Unit) ? aAttr.AttributeValue : $"{aAttr.AttributeValue} {aAttr.Unit}") : "Not specified";
                    var bVal = bAttr != null ? (string.IsNullOrWhiteSpace(bAttr.Unit) ? bAttr.AttributeValue : $"{bAttr.AttributeValue} {bAttr.Unit}") : "Not specified";

                    response.TechnicalComparison.Add(new CompatibilityAttributePairDto
                    {
                        AttributeName = key,
                        ProductAValue = aVal,
                        ProductBValue = bVal,
                        MatchStatus = (aAttr != null && bAttr != null)
                            ? (string.Equals(aVal, bVal, StringComparison.OrdinalIgnoreCase) ? "Match" : "Differs")
                            : "Missing Data"
                    });
                }
            }

            // 3. Verified compatible alternatives for Product A (if Product A is a catalogue item)
            if (prodAId.HasValue)
            {
                response.Alternatives = _compatDal.FindVerifiedCompatible(prodAId.Value);
            }

            // 4. Persist check in customer history if authenticated
            if (customerId.HasValue)
            {
                _compatDal.SaveHistory(
                    customerId.Value,
                    request.OwnedProductId,
                    prodAId,
                    request.ProductBId,
                    prodAName,
                    prodBName,
                    request.ConnectionType,
                    response.Status,
                    response.SimpleExplanation
                );
            }

            return response;
        }

        public ProductAskAIResponse AskAboutCompatibility(CompatibilityAskRequest request)
        {
            var prodB = _catalogueDal.GetProductById(request.ProductBId);
            var prodA = request.ProductAId.HasValue ? _catalogueDal.GetProductById(request.ProductAId.Value) : null;
            var nameA = prodA?.ProductName ?? request.ProductAName ?? "your existing device";
            var nameB = prodB?.ProductName ?? $"Product #{request.ProductBId}";

            if (prodA != null && prodB != null)
            {
                var rule = _catalogueDal.CheckCompatibility(prodA.ProductId, prodB.ProductId);
                if (rule.IsVerified)
                {
                    return new ProductAskAIResponse
                    {
                        Answer = $"Based on verified compatibility rules, {nameA} and {nameB} are {rule.Status}: {rule.Explanation}",
                        IsVerifiedData = true
                    };
                }
            }

            return new ProductAskAIResponse
            {
                Answer = $"Compatibility between {nameA} and {nameB} cannot be confirmed yet because verified port, power, or protocol rules are not populated in the database for this pair.",
                IsVerifiedData = false
            };
        }

        public List<CompatibleProductRecommendationDto> FindVerifiedCompatible(long productId)
            => _compatDal.FindVerifiedCompatible(productId);

        public List<CompatibilityHistoryDto> GetHistory(long customerId)
            => _compatDal.GetHistory(customerId);
    }
}
