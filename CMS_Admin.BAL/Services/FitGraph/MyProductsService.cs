using System.Text;
using System.Text.Json;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace CMS_Admin.BAL.Services.FitGraph;

public class MyProductsService : IMyProductsService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".jpg", ".jpeg", ".png", ".webp"
    };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private readonly IMyProductsDal _dal;
    private readonly IFitGraphCatalogueDal _catalogueDal;
    private readonly HttpClient _httpClient;
    private readonly AISettings _aiSettings;

    public MyProductsService(
        IMyProductsDal dal,
        IFitGraphCatalogueDal catalogueDal,
        HttpClient httpClient,
        IOptions<AISettings> aiSettings)
    {
        _dal = dal;
        _catalogueDal = catalogueDal;
        _httpClient = httpClient;
        _aiSettings = aiSettings.Value;
    }

    public MyProductsDashboardDto GetDashboard(long customerId)
    {
        var (products, maintenanceDueCount) = _dal.GetAllOwnedProducts(customerId);
        var activity = _dal.GetActivity(customerId, null).Take(15).ToList();

        return new MyProductsDashboardDto
        {
            Summary = new MyProductsSummaryDto
            {
                TotalOwnedProducts = products.Count,
                ActiveWarranties = products.Count(p => p.WarrantyStatus is "Active" or "Expiring Soon"),
                ExpiringSoonWarranties = products.Count(p => p.WarrantyStatus == "Expiring Soon"),
                ExpiredWarranties = products.Count(p => p.WarrantyStatus == "Expired"),
                MaintenanceDue = maintenanceDueCount
            },
            Products = products,
            RecentActivity = activity
        };
    }

    public MyOwnedProductDetailDto? GetProductDetail(long ownedProductId, long customerId)
    {
        var (products, _) = _dal.GetAllOwnedProducts(customerId);
        var product = products.FirstOrDefault(p => p.CustomerOwnedProductId == ownedProductId);
        if (product == null) return null;

        var maintenance = _dal.GetMaintenance(ownedProductId, customerId);
        var serviceHistory = _dal.GetServiceHistory(ownedProductId, customerId);
        var documents = _dal.GetDocuments(ownedProductId, customerId);
        var activity = _dal.GetActivity(customerId, ownedProductId);

        var insight = BuildLifetimeInsight(product, maintenance, serviceHistory, documents);

        return new MyOwnedProductDetailDto
        {
            Product = product,
            Maintenance = maintenance,
            ServiceHistory = serviceHistory,
            Documents = documents,
            Activity = activity,
            LifetimeInsight = insight
        };
    }

    public long RegisterOwnedProduct(long customerId, RegisterMyProductRequest request)
        => _dal.RegisterOwnedProduct(customerId, request);

    public bool UpdateOwnedProduct(long ownedProductId, long customerId, UpdateMyProductRequest request)
        => _dal.UpdateOwnedProduct(ownedProductId, customerId, request);

    public bool DeleteOwnedProduct(long ownedProductId, long customerId)
        => _dal.DeleteOwnedProduct(ownedProductId, customerId);

    public List<MyProductMaintenanceDto> GetMaintenance(long ownedProductId, long customerId)
        => _dal.GetMaintenance(ownedProductId, customerId);

    public long AddMaintenance(long ownedProductId, long customerId, AddMaintenanceRequest request)
        => _dal.AddMaintenance(ownedProductId, customerId, request);

    public bool UpdateMaintenanceStatus(long maintenanceId, long customerId, string status)
        => _dal.UpdateMaintenanceStatus(maintenanceId, customerId, status);

    public List<MyProductServiceRecordDto> GetServiceHistory(long ownedProductId, long customerId)
        => _dal.GetServiceHistory(ownedProductId, customerId);

    public long AddServiceRecord(long ownedProductId, long customerId, AddServiceRecordRequest request)
        => _dal.AddServiceRecord(ownedProductId, customerId, request);

    public List<MyProductDocumentDto> GetDocuments(long ownedProductId, long customerId)
        => _dal.GetDocuments(ownedProductId, customerId);

    public async Task<MyProductDocumentDto?> UploadDocumentAsync(
        long ownedProductId,
        long customerId,
        string documentType,
        IFormFile file,
        string contentRootPath)
    {
        var (products, _) = _dal.GetAllOwnedProducts(customerId);
        if (!products.Any(p => p.CustomerOwnedProductId == ownedProductId))
        {
            return null;
        }

        if (file == null || file.Length <= 0 || file.Length > MaxFileSizeBytes)
        {
            throw new ArgumentException("File must be between 1 byte and 5 MB.");
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            throw new ArgumentException("Only PDF, JPG, JPEG, PNG, and WEBP files are allowed.");
        }

        var folder = Path.Combine(contentRootPath, "App_Data", "FitGraphDocs", customerId.ToString());
        Directory.CreateDirectory(folder);

        var storedFileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, storedFileName);

        await using (var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream);
        }

        var safeDocType = string.IsNullOrWhiteSpace(documentType) ? "Other" : documentType.Trim();
        var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType;
        var docId = _dal.AddDocument(
            ownedProductId,
            customerId,
            safeDocType,
            Path.GetFileName(file.FileName),
            storedFileName,
            contentType,
            file.Length);

        return _dal.GetDocumentById(docId, customerId);
    }

    public async Task<MyProductDocumentDownloadDto?> DownloadDocumentAsync(long documentId, long customerId, string contentRootPath)
    {
        var doc = _dal.GetDocumentById(documentId, customerId);
        if (doc == null) return null;

        var fullPath = Path.Combine(contentRootPath, "App_Data", "FitGraphDocs", customerId.ToString(), doc.StoredFileName);
        if (!File.Exists(fullPath)) return null;

        var bytes = await File.ReadAllBytesAsync(fullPath);
        return new MyProductDocumentDownloadDto
        {
            OriginalFileName = doc.OriginalFileName,
            StoredFileName = doc.StoredFileName,
            ContentType = doc.ContentType,
            FileBytes = bytes
        };
    }

    public bool DeleteDocument(long documentId, long customerId, string contentRootPath)
    {
        var doc = _dal.GetDocumentById(documentId, customerId);
        if (doc == null) return false;

        var deleted = _dal.DeleteDocument(documentId, customerId);
        if (deleted)
        {
            var fullPath = Path.Combine(contentRootPath, "App_Data", "FitGraphDocs", customerId.ToString(), doc.StoredFileName);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        return deleted;
    }

    public List<MyProductActivityDto> GetActivity(long customerId, long? ownedProductId = null)
        => _dal.GetActivity(customerId, ownedProductId);

    public async Task<AskMyProductsResponseDto> AskAboutMyProductsAsync(long customerId, AskMyProductsRequest request, CancellationToken ct = default)
    {
        var (products, maintenanceDueCount) = _dal.GetAllOwnedProducts(customerId);
        if (products.Count == 0)
        {
            return new AskMyProductsResponseDto
            {
                Answer = "You do not have any registered products in My Products yet. Add a product from the FitGraph catalogue or via manual entry so I can answer questions about your warranties, maintenance, and ownership records.",
                UsedAiModel = false,
                ReferencedProducts = new List<string>()
            };
        }

        var targetProducts = request.CustomerOwnedProductId.HasValue
            ? products.Where(p => p.CustomerOwnedProductId == request.CustomerOwnedProductId.Value).ToList()
            : products;

        if (targetProducts.Count == 0)
        {
            targetProducts = products;
        }

        var contextItems = new List<object>();
        foreach (var p in targetProducts.Take(10))
        {
            var maint = _dal.GetMaintenance(p.CustomerOwnedProductId, customerId);
            var svc = _dal.GetServiceHistory(p.CustomerOwnedProductId, customerId);
            var docs = _dal.GetDocuments(p.CustomerOwnedProductId, customerId);
            contextItems.Add(new
            {
                p.CustomerOwnedProductId,
                p.ProductName,
                p.BrandName,
                p.CategoryName,
                p.CustomModel,
                p.SerialNumber,
                PurchaseDate = p.PurchaseDate?.ToString("yyyy-MM-dd"),
                p.PurchaseSource,
                p.PurchasePrice,
                WarrantyEndDate = p.WarrantyEndDate?.ToString("yyyy-MM-dd"),
                p.WarrantyProvider,
                p.WarrantyStatus,
                p.ConditionStatus,
                DataSource = p.IsManualEntry ? "Manual / Unverified" : "Verified Catalogue",
                PendingMaintenance = maint.Where(m => m.Status == "Pending").Select(m => new { m.Title, DueDate = m.DueDate?.ToString("yyyy-MM-dd") }),
                ServiceRecordsCount = svc.Count,
                TotalServiceCost = svc.Sum(s => s.Cost ?? 0m),
                DocumentsCount = docs.Count
            });
        }

        var deterministicAnswer = BuildDeterministicQaAnswer(request.Question, targetProducts, maintenanceDueCount);
        var referenced = targetProducts.Select(p => p.ProductName).Distinct().ToList();

        if (!_aiSettings.IsEnableAI || string.IsNullOrWhiteSpace(_aiSettings.BaseUrl))
        {
            return new AskMyProductsResponseDto
            {
                Answer = deterministicAnswer,
                UsedAiModel = false,
                ReferencedProducts = referenced
            };
        }

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(10));

            var systemPrompt =
                "You are FitGraph AI Product Ownership Assistant. Answer strictly using the provided JSON of the customer's registered products. " +
                "NEVER invent warranties, lifespans, maintenance schedules, repair providers, or hardware upgradeability. " +
                "If a field is null or missing, state clearly that it is not recorded yet. Keep the answer concise, helpful, and factual.";

            var payload = new
            {
                model = _aiSettings.Model,
                stream = false,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = $"Question: {request.Question}\nOwnedProductsData: {JsonSerializer.Serialize(contextItems)}" }
                }
            };

            var url = $"{_aiSettings.BaseUrl.TrimEnd('/')}/api/chat";
            using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var resp = await _httpClient.PostAsync(url, content, cts.Token);
            if (!resp.IsSuccessStatusCode)
            {
                return new AskMyProductsResponseDto
                {
                    Answer = deterministicAnswer,
                    UsedAiModel = false,
                    ReferencedProducts = referenced
                };
            }

            var json = await resp.Content.ReadAsStringAsync(cts.Token);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("message", out var msg) &&
                msg.TryGetProperty("content", out var msgContent))
            {
                var aiText = msgContent.GetString();
                if (!string.IsNullOrWhiteSpace(aiText))
                {
                    return new AskMyProductsResponseDto
                    {
                        Answer = aiText.Trim(),
                        UsedAiModel = true,
                        ReferencedProducts = referenced
                    };
                }
            }
        }
        catch
        {
            // Fall back cleanly to deterministic SQL-grounded summary
        }

        return new AskMyProductsResponseDto
        {
            Answer = deterministicAnswer,
            UsedAiModel = false,
            ReferencedProducts = referenced
        };
    }

    public List<MyProductUpgradeDto> GetUpgradeRecommendations(long customerId, long? ownedProductId = null)
    {
        var (products, _) = _dal.GetAllOwnedProducts(customerId);
        var ownedProductIds = products.Where(p => p.ProductId.HasValue).Select(p => p.ProductId!.Value).ToHashSet();

        var focus = ownedProductId.HasValue
            ? products.FirstOrDefault(p => p.CustomerOwnedProductId == ownedProductId.Value)
            : products.FirstOrDefault();

        var searchTerm = focus?.CategoryName ?? focus?.BrandName;
        var searchResult = _catalogueDal.SearchProducts(new FitProductSearchQuery
        {
            Search = searchTerm,
            InStockOnly = true,
            Page = 1,
            PageSize = 8
        });

        var candidates = searchResult.Items
            .Where(item => !ownedProductIds.Contains(item.ProductId))
            .Take(4)
            .ToList();

        if (candidates.Count == 0 && !string.IsNullOrWhiteSpace(searchTerm))
        {
            var fallback = _catalogueDal.SearchProducts(new FitProductSearchQuery
            {
                InStockOnly = true,
                Page = 1,
                PageSize = 6
            });
            candidates = fallback.Items
                .Where(item => !ownedProductIds.Contains(item.ProductId))
                .Take(4)
                .ToList();
        }

        return candidates.Select(c => new MyProductUpgradeDto
        {
            ProductId = c.ProductId,
            ProductName = c.ProductName,
            BrandName = c.BrandName,
            CategoryName = c.CategoryName,
            Price = c.Price,
            PrimaryImageUrl = c.PrimaryImageUrl,
            MatchReason = focus != null && !string.IsNullOrWhiteSpace(focus.CategoryName)
                ? $"In-stock {c.CategoryName ?? "catalogue"} option compared to your owned {focus.ProductName}"
                : "Verified in-stock FitGraph catalogue product",
            IsVerifiedCatalogueProduct = true
        }).ToList();
    }

    private static MyProductLifetimeInsightDto BuildLifetimeInsight(
        MyOwnedProductDto product,
        List<MyProductMaintenanceDto> maintenance,
        List<MyProductServiceRecordDto> serviceHistory,
        List<MyProductDocumentDto> documents)
    {
        var today = DateTime.UtcNow.Date;
        int? ageMonths = product.PurchaseDate.HasValue
            ? Math.Max(0, ((today.Year - product.PurchaseDate.Value.Year) * 12) + today.Month - product.PurchaseDate.Value.Month)
            : null;
        int? daysUntilExpiry = product.WarrantyEndDate.HasValue
            ? (int)(product.WarrantyEndDate.Value.Date - today).TotalDays
            : null;

        var pendingCount = maintenance.Count(m => m.Status == "Pending");
        var totalCost = serviceHistory.Sum(s => s.Cost ?? 0m);

        var highlights = new List<string>();
        highlights.Add(product.IsManualEntry
            ? "Manual / unverified entry: specifications and warranty details come from your personal record."
            : "Verified FitGraph catalogue item linked to live product specifications.");

        if (ageMonths.HasValue)
        {
            highlights.Add($"Recorded ownership age: {ageMonths.Value} month(s) since {product.PurchaseDate:dd MMM yyyy}.");
        }
        else
        {
            highlights.Add("Purchase date is not recorded yet — add it to track product age.");
        }

        if (daysUntilExpiry.HasValue)
        {
            highlights.Add(daysUntilExpiry.Value >= 0
                ? $"Warranty status is {product.WarrantyStatus} ({daysUntilExpiry.Value} day(s) remaining until {product.WarrantyEndDate:dd MMM yyyy})."
                : $"Recorded warranty expired on {product.WarrantyEndDate:dd MMM yyyy}.");
        }
        else
        {
            highlights.Add("Warranty end date is not recorded yet — add warranty details in the Warranty Centre.");
        }

        var recommendations = new List<string>();
        if (documents.Count == 0)
        {
            recommendations.Add("Upload your invoice or warranty card to the Private Document Vault for quick claim access.");
        }
        if (pendingCount > 0)
        {
            recommendations.Add($"You have {pendingCount} pending maintenance reminder(s) scheduled for this product.");
        }
        if (product.WarrantyStatus == "Expiring Soon")
        {
            recommendations.Add("Your warranty is expiring within 45 days — review coverage or log any needed inspection before expiry.");
        }
        if (recommendations.Count == 0)
        {
            recommendations.Add("Ownership records are up to date. Log future service visits or reminders here as needed.");
        }

        return new MyProductLifetimeInsightDto
        {
            CustomerOwnedProductId = product.CustomerOwnedProductId,
            ProductName = product.ProductName,
            AgeInMonths = ageMonths,
            DaysUntilWarrantyExpiry = daysUntilExpiry,
            WarrantyStatus = product.WarrantyStatus,
            DataSourceBadge = product.IsManualEntry ? "Manual / Unverified" : "Verified Catalogue",
            PendingMaintenanceCount = pendingCount,
            ServiceRecordCount = serviceHistory.Count,
            TotalServiceCost = totalCost,
            DocumentCount = documents.Count,
            GroundedHighlights = highlights,
            CareRecommendations = recommendations
        };
    }

    private static string BuildDeterministicQaAnswer(string question, List<MyOwnedProductDto> products, int maintenanceDueCount)
    {
        var q = question.ToLowerInvariant();
        var sb = new StringBuilder();

        if (q.Contains("warrant"))
        {
            var active = products.Where(p => p.WarrantyStatus == "Active").ToList();
            var expiring = products.Where(p => p.WarrantyStatus == "Expiring Soon").ToList();
            var expired = products.Where(p => p.WarrantyStatus == "Expired").ToList();
            var unknown = products.Where(p => p.WarrantyStatus == "Unknown").ToList();

            sb.Append($"Across {products.Count} registered product(s): ");
            sb.Append($"{active.Count} Active, {expiring.Count} Expiring Soon, {expired.Count} Expired, and {unknown.Count} without a recorded warranty end date.");
            if (expiring.Count > 0)
            {
                sb.Append(" Expiring soon: " + string.Join(", ", expiring.Select(p => $"{p.ProductName} (ends {p.WarrantyEndDate:dd MMM yyyy})")) + ".");
            }
            return sb.ToString();
        }

        if (q.Contains("maint") || q.Contains("due") || q.Contains("care") || q.Contains("reminder"))
        {
            return $"You currently have {maintenanceDueCount} pending maintenance reminder(s) across your {products.Count} registered product(s). Open any product's Care & Maintenance tab to complete, disable, or add reminders.";
        }

        var summaryList = string.Join("; ", products.Take(5).Select(p =>
            $"{p.ProductName} (Warranty: {p.WarrantyStatus}, Condition: {p.ConditionStatus})"));
        return $"Based on your {products.Count} registered product(s): {summaryList}. Ask about specific warranties, maintenance reminders, or select a product for detailed lifetime records.";
    }
}
