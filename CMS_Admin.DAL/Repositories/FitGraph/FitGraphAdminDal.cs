using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public class FitGraphAdminDal : IFitGraphAdminDal
{
    private readonly IDbConnectionFactory _connectionFactory;

    public FitGraphAdminDal(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<AdminFitProductDto> GetProducts(string? search, int? categoryId, int? brandId)
    {
        var list = new List<AdminFitProductDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminGetProducts", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 120).Value = (object?)search ?? DBNull.Value;
        cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object?)categoryId ?? DBNull.Value;
        cmd.Parameters.Add("@BrandId", SqlDbType.Int).Value = (object?)brandId ?? DBNull.Value;

        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminFitProductDto
            {
                ProductId = r.GetInt64(r.GetOrdinal("ProductId")),
                SKU = r.GetString(r.GetOrdinal("SKU")),
                ProductCode = HasColumn(r, "ProductCode") ? GetStr(r, "ProductCode") : null,
                ProductName = r.GetString(r.GetOrdinal("ProductName")),
                Slug = r.GetString(r.GetOrdinal("Slug")),
                CategoryId = r.GetInt32(r.GetOrdinal("CategoryId")),
                CategoryName = GetStr(r, "CategoryName"),
                BrandId = GetInt(r, "BrandId"),
                BrandName = GetStr(r, "BrandName"),
                ShortDescription = GetStr(r, "ShortDescription"),
                Description = GetStr(r, "Description"),
                Price = r.GetDecimal(r.GetOrdinal("Price")),
                CompareAtPrice = GetDec(r, "CompareAtPrice"),
                DiscountPercent = HasColumn(r, "DiscountPercent") ? (GetDec(r, "DiscountPercent") ?? 0) : 0,
                TaxPercent = HasColumn(r, "TaxPercent") ? (GetDec(r, "TaxPercent") ?? 18) : 18,
                WeightGrams = HasColumn(r, "WeightGrams") ? GetInt(r, "WeightGrams") : null,
                Dimensions = HasColumn(r, "Dimensions") ? GetStr(r, "Dimensions") : null,
                VideoUrl = HasColumn(r, "VideoUrl") ? GetStr(r, "VideoUrl") : null,
                SeoTitle = HasColumn(r, "SeoTitle") ? GetStr(r, "SeoTitle") : null,
                SeoDescription = HasColumn(r, "SeoDescription") ? GetStr(r, "SeoDescription") : null,
                Keywords = HasColumn(r, "Keywords") ? GetStr(r, "Keywords") : null,
                IsFeatured = HasColumn(r, "IsFeatured") && r.GetBoolean(r.GetOrdinal("IsFeatured")),
                IsTrending = HasColumn(r, "IsTrending") && r.GetBoolean(r.GetOrdinal("IsTrending")),
                IsNewArrival = HasColumn(r, "IsNewArrival") && r.GetBoolean(r.GetOrdinal("IsNewArrival")),
                IsExpressEligible = !HasColumn(r, "IsExpressEligible") || r.GetBoolean(r.GetOrdinal("IsExpressEligible")),
                CurrencyCode = r.GetString(r.GetOrdinal("CurrencyCode")),
                StockQuantity = r.GetInt32(r.GetOrdinal("StockQuantity")),
                WarrantyMonths = r.IsDBNull(r.GetOrdinal("WarrantyMonths")) ? 12 : Convert.ToInt32(r.GetValue(r.GetOrdinal("WarrantyMonths"))),
                IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
                IsPublished = HasColumn(r, "IsPublished") ? r.GetBoolean(r.GetOrdinal("IsPublished")) : true,
                PrimaryImageUrl = GetStr(r, "PrimaryImageUrl"),
                CreatedAtUtc = r.GetDateTime(r.GetOrdinal("CreatedAtUtc"))
            });
        }
        return list;
    }

    public long UpsertProduct(AdminUpsertProductRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminUpsertProduct", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = (object?)request.ProductId ?? DBNull.Value;
        cmd.Parameters.Add("@SKU", SqlDbType.NVarChar, 80).Value = request.SKU;
        cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar, 60).Value = (object?)request.ProductCode ?? DBNull.Value;
        cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 250).Value = request.ProductName;
        cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = request.CategoryId;
        cmd.Parameters.Add("@BrandId", SqlDbType.Int).Value = (object?)request.BrandId ?? DBNull.Value;
        cmd.Parameters.Add("@ShortDescription", SqlDbType.NVarChar, 500).Value = (object?)request.ShortDescription ?? DBNull.Value;
        cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = (object?)request.Description ?? DBNull.Value;
        cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = request.Price;
        cmd.Parameters.Add("@CompareAtPrice", SqlDbType.Decimal).Value = (object?)request.CompareAtPrice ?? DBNull.Value;
        cmd.Parameters.Add("@DiscountPercent", SqlDbType.Decimal).Value = request.DiscountPercent;
        cmd.Parameters.Add("@TaxPercent", SqlDbType.Decimal).Value = request.TaxPercent;
        cmd.Parameters.Add("@WeightGrams", SqlDbType.Int).Value = (object?)request.WeightGrams ?? DBNull.Value;
        cmd.Parameters.Add("@Dimensions", SqlDbType.NVarChar, 80).Value = (object?)request.Dimensions ?? DBNull.Value;
        cmd.Parameters.Add("@VideoUrl", SqlDbType.NVarChar, 500).Value = (object?)request.VideoUrl ?? DBNull.Value;
        cmd.Parameters.Add("@SeoTitle", SqlDbType.NVarChar, 200).Value = (object?)request.SeoTitle ?? DBNull.Value;
        cmd.Parameters.Add("@SeoDescription", SqlDbType.NVarChar, 500).Value = (object?)request.SeoDescription ?? DBNull.Value;
        cmd.Parameters.Add("@Keywords", SqlDbType.NVarChar, 300).Value = (object?)request.Keywords ?? DBNull.Value;
        cmd.Parameters.Add("@IsFeatured", SqlDbType.Bit).Value = request.IsFeatured;
        cmd.Parameters.Add("@IsTrending", SqlDbType.Bit).Value = request.IsTrending;
        cmd.Parameters.Add("@IsNewArrival", SqlDbType.Bit).Value = request.IsNewArrival;
        cmd.Parameters.Add("@IsExpressEligible", SqlDbType.Bit).Value = request.IsExpressEligible;
        cmd.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = request.StockQuantity;
        cmd.Parameters.Add("@WarrantyMonths", SqlDbType.Int).Value = request.WarrantyMonths;
        cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
        cmd.Parameters.Add("@IsPublished", SqlDbType.Bit).Value = request.IsPublished;
        cmd.Parameters.Add("@PrimaryImageUrl", SqlDbType.NVarChar, 500).Value = (object?)request.PrimaryImageUrl ?? DBNull.Value;

        conn.Open();
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public bool SetProductActive(long productId, bool isActive)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminSetProductActive", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
        cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool SetProductPublished(long productId, bool isPublished)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminSetProductPublished", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
        cmd.Parameters.Add("@IsPublished", SqlDbType.Bit).Value = isPublished;
        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public AdminCategoriesAndBrandsDto GetCategoriesAndBrands()
    {
        var dto = new AdminCategoriesAndBrandsDto();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminGetCategoriesAndBrands", conn) { CommandType = CommandType.StoredProcedure };
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            dto.Categories.Add(new AdminFitCategoryDto
            {
                CategoryId = r.GetInt32(r.GetOrdinal("CategoryId")),
                ParentCategoryId = HasColumn(r, "ParentCategoryId") ? GetInt(r, "ParentCategoryId") : null,
                ParentCategoryName = HasColumn(r, "ParentCategoryName") ? GetStr(r, "ParentCategoryName") : null,
                CategoryCode = r.GetString(r.GetOrdinal("CategoryCode")),
                CategoryName = r.GetString(r.GetOrdinal("CategoryName")),
                Slug = r.GetString(r.GetOrdinal("Slug")),
                Description = GetStr(r, "Description"),
                DisplayOrder = r.GetInt32(r.GetOrdinal("DisplayOrder")),
                IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
                ImageUrl = GetStr(r, "ImageUrl")
            });
        }
        if (r.NextResult())
        {
            while (r.Read())
            {
                dto.Brands.Add(new AdminFitBrandDto
                {
                    BrandId = r.GetInt32(r.GetOrdinal("BrandId")),
                    BrandName = r.GetString(r.GetOrdinal("BrandName")),
                    Slug = r.GetString(r.GetOrdinal("Slug")),
                    IsActive = r.GetBoolean(r.GetOrdinal("IsActive"))
                });
            }
        }
        return dto;
    }

    public int UpsertCategory(AdminUpsertCategoryRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminUpsertCategory", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object?)request.CategoryId ?? DBNull.Value;
        cmd.Parameters.Add("@ParentCategoryId", SqlDbType.Int).Value = (object?)request.ParentCategoryId ?? DBNull.Value;
        cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 120).Value = request.CategoryName;
        cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 400).Value = (object?)request.Description ?? DBNull.Value;
        cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = request.DisplayOrder;
        cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
        cmd.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 500).Value = (object?)request.ImageUrl ?? DBNull.Value;
        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int UpsertBrand(AdminUpsertBrandRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminUpsertBrand", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@BrandId", SqlDbType.Int).Value = (object?)request.BrandId ?? DBNull.Value;
        cmd.Parameters.Add("@BrandName", SqlDbType.NVarChar, 120).Value = request.BrandName;
        cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public List<AdminFitOrderDto> GetOrders(string? search, string? orderStatus)
    {
        var list = new List<AdminFitOrderDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminGetOrders", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
        cmd.Parameters.Add("@OrderStatus", SqlDbType.NVarChar, 30).Value = (object?)orderStatus ?? DBNull.Value;
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminFitOrderDto
            {
                OrderId = r.GetInt64(r.GetOrdinal("OrderId")),
                OrderNumber = r.GetString(r.GetOrdinal("OrderNumber")),
                CustomerId = r.GetInt64(r.GetOrdinal("CustomerId")),
                CustomerName = r.GetString(r.GetOrdinal("CustomerName")),
                CustomerEmail = r.GetString(r.GetOrdinal("CustomerEmail")),
                SubtotalAmount = r.GetDecimal(r.GetOrdinal("SubtotalAmount")),
                TaxAmount = r.GetDecimal(r.GetOrdinal("TaxAmount")),
                ShippingAmount = r.GetDecimal(r.GetOrdinal("ShippingAmount")),
                TotalAmount = r.GetDecimal(r.GetOrdinal("TotalAmount")),
                CurrencyCode = r.GetString(r.GetOrdinal("CurrencyCode")),
                OrderStatus = r.GetString(r.GetOrdinal("OrderStatus")),
                PaymentStatus = r.GetString(r.GetOrdinal("PaymentStatus")),
                ItemCount = r.GetInt32(r.GetOrdinal("ItemCount")),
                CreatedAtUtc = r.GetDateTime(r.GetOrdinal("CreatedAtUtc"))
            });
        }
        return list;
    }

    public bool UpdateOrderStatus(long orderId, string orderStatus, string? updatedBy = null)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminUpdateOrderStatus", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@OrderId", SqlDbType.BigInt).Value = orderId;
        cmd.Parameters.Add("@OrderStatus", SqlDbType.NVarChar, 30).Value = orderStatus;
        conn.Open();
        var ok = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        if (ok)
        {
            using var hCmd = new SqlCommand(@"
                INSERT INTO fit.OrderStatusHistory (OrderId, Status, Remarks, UpdatedBy)
                VALUES (@OrderId, @Status, @Remarks, @By);", conn);
            hCmd.Parameters.AddWithValue("@OrderId", orderId);
            hCmd.Parameters.AddWithValue("@Status", orderStatus);
            hCmd.Parameters.AddWithValue("@Remarks", $"Status updated to {orderStatus}");
            hCmd.Parameters.AddWithValue("@By", (object?)updatedBy ?? DBNull.Value);
            hCmd.ExecuteNonQuery();
        }
        return ok;
    }

    public List<AdminFitCustomerDto> GetCustomers()
    {
        var list = new List<AdminFitCustomerDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminGetCustomers", conn) { CommandType = CommandType.StoredProcedure };
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminFitCustomerDto
            {
                CustomerId = r.GetInt64(r.GetOrdinal("CustomerId")),
                FullName = r.GetString(r.GetOrdinal("FullName")),
                Email = r.GetString(r.GetOrdinal("Email")),
                MobileNumber = GetStr(r, "MobileNumber"),
                IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
                CreatedAtUtc = r.GetDateTime(r.GetOrdinal("CreatedAtUtc")),
                OrderCount = r.GetInt32(r.GetOrdinal("OrderCount")),
                OwnedProductCount = r.GetInt32(r.GetOrdinal("OwnedProductCount"))
            });
        }
        return list;
    }

    public List<AdminFeatureSettingDto> GetFeatureSettings()
    {
        var list = new List<AdminFeatureSettingDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminGetFeatureSettings", conn) { CommandType = CommandType.StoredProcedure };
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminFeatureSettingDto
            {
                FeatureSettingId = r.GetInt32(r.GetOrdinal("FeatureSettingId")),
                SettingKey = r.GetString(r.GetOrdinal("SettingKey")),
                SettingValue = GetStr(r, "SettingValue") ?? string.Empty,
                Description = GetStr(r, "Description"),
                IsActive = r.GetBoolean(r.GetOrdinal("IsActive"))
            });
        }
        return list;
    }

    public AdminFeatureSettingDto UpsertFeatureSetting(string settingKey, string settingValue)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspAdminUpsertFeatureSetting", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@SettingKey", SqlDbType.NVarChar, 150).Value = settingKey;
        cmd.Parameters.Add("@SettingValue", SqlDbType.NVarChar, 500).Value = settingValue;
        conn.Open();
        using var r = cmd.ExecuteReader();
        if (r.Read())
        {
            return new AdminFeatureSettingDto
            {
                FeatureSettingId = r.GetInt32(r.GetOrdinal("FeatureSettingId")),
                SettingKey = r.GetString(r.GetOrdinal("SettingKey")),
                SettingValue = GetStr(r, "SettingValue") ?? string.Empty,
                Description = GetStr(r, "Description"),
                IsActive = r.GetBoolean(r.GetOrdinal("IsActive"))
            };
        }
        return new AdminFeatureSettingDto { SettingKey = settingKey, SettingValue = settingValue };
    }

    public AdminDashboardDto GetDashboardMetrics(DateTime fromUtc, DateTime toUtc, string rangeLabel)
    {
        var dto = new AdminDashboardDto
        {
            DateRangeLabel = rangeLabel,
            FromUtc = fromUtc,
            ToUtc = toUtc
        };

        var todayStart = DateTime.UtcNow.Date;
        var todayEnd = todayStart.AddDays(1);

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        // 1. Order & Revenue KPIs
        using (var cmd = new SqlCommand(@"
            SELECT
                ISNULL(SUM(CASE WHEN CreatedAtUtc >= @From AND CreatedAtUtc < @To AND OrderStatus <> 'Cancelled' THEN TotalAmount ELSE 0 END), 0) AS TotalRevenue,
                ISNULL(SUM(CASE WHEN CreatedAtUtc >= @TodayStart AND CreatedAtUtc < @TodayEnd AND OrderStatus <> 'Cancelled' THEN TotalAmount ELSE 0 END), 0) AS TodaysRevenue,
                COUNT(CASE WHEN CreatedAtUtc >= @From AND CreatedAtUtc < @To THEN 1 END) AS TotalOrders,
                COUNT(CASE WHEN CreatedAtUtc >= @TodayStart AND CreatedAtUtc < @TodayEnd THEN 1 END) AS TodaysOrders,
                COUNT(CASE WHEN CreatedAtUtc >= @From AND CreatedAtUtc < @To AND OrderStatus IN ('Pending', 'Created', 'Processing', 'Confirmed') THEN 1 END) AS PendingOrders,
                COUNT(CASE WHEN CreatedAtUtc >= @From AND CreatedAtUtc < @To AND OrderStatus IN ('Completed', 'Delivered') THEN 1 END) AS CompletedOrders,
                COUNT(CASE WHEN CreatedAtUtc >= @From AND CreatedAtUtc < @To AND OrderStatus = 'Cancelled' THEN 1 END) AS CancelledOrders,
                ISNULL(AVG(CASE WHEN CreatedAtUtc >= @From AND CreatedAtUtc < @To AND OrderStatus <> 'Cancelled' THEN TotalAmount END), 0) AS AvgOrderValue
            FROM fit.[Order];", conn))
        {
            cmd.Parameters.AddWithValue("@From", fromUtc);
            cmd.Parameters.AddWithValue("@To", toUtc);
            cmd.Parameters.AddWithValue("@TodayStart", todayStart);
            cmd.Parameters.AddWithValue("@TodayEnd", todayEnd);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                dto.TotalRevenue = r.GetDecimal(0);
                dto.TodaysRevenue = r.GetDecimal(1);
                dto.TotalOrders = r.GetInt32(2);
                dto.TodaysOrders = r.GetInt32(3);
                dto.PendingOrders = r.GetInt32(4);
                dto.CompletedOrders = r.GetInt32(5);
                dto.CancelledOrders = r.GetInt32(6);
                dto.AverageOrderValue = Math.Round(r.GetDecimal(7), 2);
            }
        }

        // 2. Customer, Product & Refund KPIs
        using (var cmd = new SqlCommand(@"
            SELECT
                (SELECT COUNT(1) FROM fit.Customer WHERE IsDeleted = 0),
                (SELECT COUNT(1) FROM fit.Customer WHERE IsDeleted = 0 AND CreatedAtUtc >= @From AND CreatedAtUtc < @To),
                (SELECT COUNT(1) FROM fit.Product),
                (SELECT COUNT(1) FROM fit.Product WHERE IsActive = 1),
                (SELECT COUNT(1) FROM fit.Product WHERE IsActive = 1 AND StockQuantity <= 5),
                (SELECT COUNT(1) FROM fit.PaymentRefund WHERE Status IN ('Pending', 'Initiated'));", conn))
        {
            cmd.Parameters.AddWithValue("@From", fromUtc);
            cmd.Parameters.AddWithValue("@To", toUtc);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                dto.TotalCustomers = r.GetInt32(0);
                dto.NewCustomers = r.GetInt32(1);
                dto.TotalProducts = r.GetInt32(2);
                dto.ActiveProducts = r.GetInt32(3);
                dto.LowStockProducts = r.GetInt32(4);
                dto.PendingRefunds = r.GetInt32(5);
            }
        }

        // 3. Daily Revenue & Orders Overview
        using (var cmd = new SqlCommand(@"
            SELECT CONVERT(VARCHAR(10), CreatedAtUtc, 23) AS DayLbl,
                   ISNULL(SUM(CASE WHEN OrderStatus <> 'Cancelled' THEN TotalAmount ELSE 0 END), 0) AS Rev,
                   COUNT(1) AS Cnt
            FROM fit.[Order]
            WHERE CreatedAtUtc >= @From AND CreatedAtUtc < @To
            GROUP BY CONVERT(VARCHAR(10), CreatedAtUtc, 23)
            ORDER BY DayLbl ASC;", conn))
        {
            cmd.Parameters.AddWithValue("@From", fromUtc);
            cmd.Parameters.AddWithValue("@To", toUtc);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var lbl = r.GetString(0);
                var rev = r.GetDecimal(1);
                var cnt = r.GetInt32(2);
                dto.RevenueOverview.Add(new DashboardChartPointDto { Label = lbl, Value = rev, Count = cnt });
                dto.OrdersOverview.Add(new DashboardChartPointDto { Label = lbl, Value = cnt, Count = cnt });
            }
        }

        // 4. Monthly Sales (last 6 months)
        using (var cmd = new SqlCommand(@"
            SELECT FORMAT(CreatedAtUtc, 'yyyy-MM') AS MonthLbl,
                   ISNULL(SUM(CASE WHEN OrderStatus <> 'Cancelled' THEN TotalAmount ELSE 0 END), 0) AS Rev,
                   COUNT(1) AS Cnt
            FROM fit.[Order]
            WHERE CreatedAtUtc >= DATEADD(MONTH, -6, SYSUTCDATETIME())
            GROUP BY FORMAT(CreatedAtUtc, 'yyyy-MM')
            ORDER BY MonthLbl ASC;", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
                dto.MonthlySales.Add(new DashboardChartPointDto { Label = r.GetString(0), Value = r.GetDecimal(1), Count = r.GetInt32(2) });
        }

        // 5. Top-Selling Products
        using (var cmd = new SqlCommand(@"
            SELECT TOP 5 oi.ProductName, ISNULL(SUM(oi.LineTotal), 0) AS Rev, ISNULL(SUM(oi.Quantity), 0) AS Qty
            FROM fit.OrderItem oi
            INNER JOIN fit.[Order] o ON oi.OrderId = o.OrderId
            WHERE o.CreatedAtUtc >= @From AND o.CreatedAtUtc < @To AND o.OrderStatus <> 'Cancelled'
            GROUP BY oi.ProductName
            ORDER BY Rev DESC;", conn))
        {
            cmd.Parameters.AddWithValue("@From", fromUtc);
            cmd.Parameters.AddWithValue("@To", toUtc);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                dto.TopSellingProducts.Add(new DashboardChartPointDto { Label = r.GetString(0), Value = r.GetDecimal(1), Count = r.GetInt32(2) });
        }

        // 6. Category-wise Sales
        using (var cmd = new SqlCommand(@"
            SELECT TOP 6 ISNULL(pc.CategoryName, 'Uncategorized') AS CatName, ISNULL(SUM(oi.LineTotal), 0) AS Rev, ISNULL(SUM(oi.Quantity), 0) AS Qty
            FROM fit.OrderItem oi
            INNER JOIN fit.[Order] o ON oi.OrderId = o.OrderId
            INNER JOIN fit.Product p ON oi.ProductId = p.ProductId
            LEFT JOIN fit.ProductCategory pc ON p.CategoryId = pc.CategoryId
            WHERE o.CreatedAtUtc >= @From AND o.CreatedAtUtc < @To AND o.OrderStatus <> 'Cancelled'
            GROUP BY pc.CategoryName
            ORDER BY Rev DESC;", conn))
        {
            cmd.Parameters.AddWithValue("@From", fromUtc);
            cmd.Parameters.AddWithValue("@To", toUtc);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                dto.CategoryWiseSales.Add(new DashboardChartPointDto { Label = r.GetString(0), Value = r.GetDecimal(1), Count = r.GetInt32(2) });
        }

        // 7. Customer Acquisition
        using (var cmd = new SqlCommand(@"
            SELECT CONVERT(VARCHAR(10), CreatedAtUtc, 23) AS DayLbl, COUNT(1) AS Cnt
            FROM fit.Customer
            WHERE IsDeleted = 0 AND CreatedAtUtc >= @From AND CreatedAtUtc < @To
            GROUP BY CONVERT(VARCHAR(10), CreatedAtUtc, 23)
            ORDER BY DayLbl ASC;", conn))
        {
            cmd.Parameters.AddWithValue("@From", fromUtc);
            cmd.Parameters.AddWithValue("@To", toUtc);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                dto.CustomerAcquisition.Add(new DashboardChartPointDto { Label = r.GetString(0), Value = r.GetInt32(1), Count = r.GetInt32(1) });
        }

        // 8. Order Status Distribution
        using (var cmd = new SqlCommand(@"
            SELECT OrderStatus, COUNT(1) AS Cnt, ISNULL(SUM(TotalAmount), 0) AS Rev
            FROM fit.[Order]
            WHERE CreatedAtUtc >= @From AND CreatedAtUtc < @To
            GROUP BY OrderStatus;", conn))
        {
            cmd.Parameters.AddWithValue("@From", fromUtc);
            cmd.Parameters.AddWithValue("@To", toUtc);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                dto.OrderStatusDistribution.Add(new DashboardChartPointDto { Label = r.GetString(0), Count = r.GetInt32(1), Value = r.GetDecimal(2) });
        }

        // 9. Low-Stock Alerts
        using (var cmd = new SqlCommand(@"
            SELECT TOP 6 ProductId, SKU, ProductName, StockQuantity, Price
            FROM fit.Product
            WHERE IsActive = 1 AND StockQuantity <= 5
            ORDER BY StockQuantity ASC, ProductId DESC;", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                dto.LowStockAlerts.Add(new DashboardLowStockProductDto
                {
                    ProductId = r.GetInt64(0),
                    SKU = r.GetString(1),
                    ProductName = r.GetString(2),
                    StockQuantity = r.GetInt32(3),
                    Price = r.GetDecimal(4)
                });
            }
        }

        // 10. Pending Delivery Assignments
        using (var cmd = new SqlCommand(@"
            SELECT TOP 6 o.OrderId, o.OrderNumber, c.FullName, ISNULL(o.DeliveryType, 'Standard'),
                   ISNULL(o.DeliveryStatus, 'Order Placed'), o.PaymentStatus, o.TotalAmount,
                   o.StoreId, o.DeliveryPartnerId, dp.Name, ISNULL(o.IsDemoDelivery, 0), o.CreatedAtUtc
            FROM fit.[Order] o
            INNER JOIN fit.Customer c ON o.CustomerId = c.CustomerId
            LEFT JOIN fit.DeliveryPartner dp ON o.DeliveryPartnerId = dp.DeliveryPartnerId
            WHERE o.DeliveryPartnerId IS NULL AND o.OrderStatus <> 'Cancelled'
            ORDER BY o.CreatedAtUtc DESC;", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                dto.PendingDeliveryAssignments.Add(new AdminDeliveryOrderSummaryDto
                {
                    OrderId = r.GetInt64(0),
                    OrderNumber = r.GetString(1),
                    CustomerName = r.GetString(2),
                    DeliveryType = r.GetString(3),
                    DeliveryStatus = r.GetString(4),
                    PaymentStatus = r.GetString(5),
                    TotalAmount = r.GetDecimal(6),
                    StoreId = r.IsDBNull(7) ? null : r.GetInt64(7),
                    DeliveryPartnerId = r.IsDBNull(8) ? null : r.GetInt64(8),
                    PartnerName = r.IsDBNull(9) ? null : r.GetString(9),
                    IsDemoDelivery = r.GetBoolean(10),
                    CreatedAtUtc = r.GetDateTime(11)
                });
            }
        }

        // 11. Recent Transactions
        using (var cmd = new SqlCommand(@"
            SELECT TOP 6 pt.TransactionId, pt.TransactionRef, o.OrderNumber, pt.Amount, pt.PaymentMethod, pt.Status, pt.CreatedAtUtc
            FROM fit.PaymentTransaction pt
            INNER JOIN fit.[Order] o ON pt.OrderId = o.OrderId
            ORDER BY pt.CreatedAtUtc DESC;", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                dto.RecentTransactions.Add(new DashboardTransactionItemDto
                {
                    TransactionId = r.GetInt64(0),
                    TransactionRef = r.GetString(1),
                    OrderNumber = r.GetString(2),
                    Amount = r.GetDecimal(3),
                    PaymentMethod = r.GetString(4),
                    Status = r.GetString(5),
                    CreatedAtUtc = r.GetDateTime(6)
                });
            }
        }

        dto.RecentOrders = GetOrders(null, null).Take(6).ToList();
        dto.RecentCustomers = GetCustomers().Take(6).ToList();

        return dto;
    }

    private static string? GetStr(SqlDataReader r, string col) => r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetString(r.GetOrdinal(col));
    private static int? GetInt(SqlDataReader r, string col) => r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetInt32(r.GetOrdinal(col));
    private static decimal? GetDec(SqlDataReader r, string col) => r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetDecimal(r.GetOrdinal(col));
    private static bool HasColumn(SqlDataReader r, string col)
    {
        for (var i = 0; i < r.FieldCount; i++)
            if (r.GetName(i).Equals(col, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    public List<AdminOrderItemDto> GetOrderItems(long orderId)
    {
        var list = new List<AdminOrderItemDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT oi.OrderItemId, oi.ProductId, oi.ProductName, p.SKU, oi.Quantity, oi.UnitPrice, oi.LineTotal
            FROM fit.OrderItem oi
            LEFT JOIN fit.Product p ON oi.ProductId = p.ProductId
            WHERE oi.OrderId = @OrderId;", conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminOrderItemDto
            {
                OrderItemId = r.GetInt64(0),
                ProductId = r.GetInt64(1),
                ProductName = r.GetString(2),
                SKU = r.IsDBNull(3) ? null : r.GetString(3),
                Quantity = r.GetInt32(4),
                UnitPrice = r.GetDecimal(5),
                LineTotal = r.GetDecimal(6)
            });
        }
        return list;
    }

    public bool SetCustomerActive(long customerId, bool isActive)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.Customer SET IsActive = @IsActive WHERE CustomerId = @CustomerId;", conn);
        cmd.Parameters.AddWithValue("@IsActive", isActive);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminInventoryTransactionDto> GetInventoryTransactions()
    {
        var list = new List<AdminInventoryTransactionDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 100 it.TransactionId, it.ProductId, p.SKU, p.ProductName, it.DeltaQuantity,
                   it.PreviousStock, it.NewStock, it.Reason, it.CreatedBy, it.CreatedAtUtc
            FROM fit.InventoryTransaction it
            INNER JOIN fit.Product p ON it.ProductId = p.ProductId
            ORDER BY it.TransactionId DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminInventoryTransactionDto
            {
                TransactionId = r.GetInt64(0),
                ProductId = r.GetInt64(1),
                SKU = r.GetString(2),
                ProductName = r.GetString(3),
                DeltaQuantity = r.GetInt32(4),
                PreviousStock = r.GetInt32(5),
                NewStock = r.GetInt32(6),
                Reason = r.GetString(7),
                CreatedBy = r.IsDBNull(8) ? null : r.GetString(8),
                CreatedAtUtc = r.GetDateTime(9)
            });
        }
        return list;
    }

    public bool AdjustProductStock(long productId, int deltaQuantity, string reason, string? createdBy)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        int prevStock;
        using (var getCmd = new SqlCommand("SELECT StockQuantity FROM fit.Product WHERE ProductId = @ProductId;", conn, tx))
        {
            getCmd.Parameters.AddWithValue("@ProductId", productId);
            var obj = getCmd.ExecuteScalar();
            if (obj == null || obj == DBNull.Value) return false;
            prevStock = Convert.ToInt32(obj);
        }
        var newStock = Math.Max(0, prevStock + deltaQuantity);
        using (var updCmd = new SqlCommand("UPDATE fit.Product SET StockQuantity = @NewStock, UpdatedAtUtc = SYSUTCDATETIME() WHERE ProductId = @ProductId;", conn, tx))
        {
            updCmd.Parameters.AddWithValue("@NewStock", newStock);
            updCmd.Parameters.AddWithValue("@ProductId", productId);
            updCmd.ExecuteNonQuery();
        }
        using (var logCmd = new SqlCommand(@"
            INSERT INTO fit.InventoryTransaction (ProductId, DeltaQuantity, PreviousStock, NewStock, Reason, CreatedBy)
            VALUES (@ProductId, @Delta, @Prev, @New, @Reason, @By);", conn, tx))
        {
            logCmd.Parameters.AddWithValue("@ProductId", productId);
            logCmd.Parameters.AddWithValue("@Delta", deltaQuantity);
            logCmd.Parameters.AddWithValue("@Prev", prevStock);
            logCmd.Parameters.AddWithValue("@New", newStock);
            logCmd.Parameters.AddWithValue("@Reason", reason);
            logCmd.Parameters.AddWithValue("@By", (object?)createdBy ?? DBNull.Value);
            logCmd.ExecuteNonQuery();
        }
        tx.Commit();
        return true;
    }

    public List<AdminPaymentTransactionDto> GetPaymentTransactions()
    {
        var list = new List<AdminPaymentTransactionDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 150 pt.TransactionId, pt.OrderId, o.OrderNumber, c.FullName, pt.TransactionRef,
                   pt.Amount, pt.PaymentMethod, pt.Status, pt.CreatedAtUtc
            FROM fit.PaymentTransaction pt
            INNER JOIN fit.[Order] o ON pt.OrderId = o.OrderId
            INNER JOIN fit.Customer c ON o.CustomerId = c.CustomerId
            ORDER BY pt.TransactionId DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminPaymentTransactionDto
            {
                TransactionId = r.GetInt64(0),
                OrderId = r.GetInt64(1),
                OrderNumber = r.GetString(2),
                CustomerName = r.GetString(3),
                TransactionRef = r.GetString(4),
                Amount = r.GetDecimal(5),
                PaymentMethod = r.GetString(6),
                Status = r.GetString(7),
                CreatedAtUtc = r.GetDateTime(8)
            });
        }
        return list;
    }

    public List<AdminPaymentRefundDto> GetPaymentRefunds()
    {
        var list = new List<AdminPaymentRefundDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 150 pr.RefundId, pr.OrderId, o.OrderNumber, c.FullName, pt.TransactionRef,
                   pr.RefundRef, pr.Amount, pr.RefundType, pr.Reason, pr.Status, pr.CreatedAtUtc, pr.ProcessedAtUtc
            FROM fit.PaymentRefund pr
            INNER JOIN fit.[Order] o ON pr.OrderId = o.OrderId
            INNER JOIN fit.Customer c ON pr.CustomerId = c.CustomerId
            INNER JOIN fit.PaymentTransaction pt ON pr.TransactionId = pt.TransactionId
            ORDER BY pr.RefundId DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminPaymentRefundDto
            {
                RefundId = r.GetInt64(0),
                OrderId = r.GetInt64(1),
                OrderNumber = r.GetString(2),
                CustomerName = r.GetString(3),
                TransactionRef = r.GetString(4),
                RefundRef = r.GetString(5),
                RefundAmount = r.GetDecimal(6),
                RefundType = r.GetString(7),
                Reason = r.IsDBNull(8) ? null : r.GetString(8),
                Status = r.GetString(9),
                CreatedAtUtc = r.GetDateTime(10),
                ProcessedAtUtc = r.IsDBNull(11) ? null : r.GetDateTime(11)
            });
        }
        return list;
    }

    public bool UpdateRefundStatus(long refundId, string status)
    {
        var normalized = status.Equals("Completed", StringComparison.OrdinalIgnoreCase) || status.Equals("Approved", StringComparison.OrdinalIgnoreCase)
            ? "Success"
            : status.Equals("Rejected", StringComparison.OrdinalIgnoreCase) ? "Failed" : status;

        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspUpdateRefundStatus", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@RefundId", SqlDbType.BigInt).Value = refundId;
        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = normalized;
        conn.Open();
        bool updated = false;
        using (var r = cmd.ExecuteReader())
        {
            if (r.Read()) updated = r.GetBoolean(0);
        }
        if (updated)
        {
            using var hCmd = new SqlCommand(@"
                INSERT INTO fit.OrderStatusHistory (OrderId, Status, Remarks, UpdatedBy)
                SELECT OrderId, @StatusLbl, @Remarks, N'Admin'
                FROM fit.PaymentRefund WHERE RefundId = @RefundId;", conn);
            hCmd.Parameters.AddWithValue("@StatusLbl", normalized == "Success" ? "Refund Completed" : $"Refund {normalized}");
            hCmd.Parameters.AddWithValue("@Remarks", $"Refund #{refundId} marked as {normalized}");
            hCmd.Parameters.AddWithValue("@RefundId", refundId);
            hCmd.ExecuteNonQuery();
        }
        return updated;
    }

    public List<AdminCouponDto> GetCoupons()
    {
        var list = new List<AdminCouponDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT CouponId, Code, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount,
                   UsageLimit, UsedCount, ExpiresAtUtc, IsActive
            FROM fit.Coupon ORDER BY CouponId DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminCouponDto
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
        return list;
    }

    public int UpsertCoupon(AdminCouponDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.CouponId > 0)
        {
            using var cmd = new SqlCommand(@"
                UPDATE fit.Coupon
                SET Code = @Code, DiscountType = @Type, DiscountValue = @Val, MinOrderAmount = @Min,
                    MaxDiscountAmount = @Max, UsageLimit = @Lim, ExpiresAtUtc = @Exp, IsActive = @Active
                WHERE CouponId = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", request.CouponId);
            cmd.Parameters.AddWithValue("@Code", request.Code.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Type", request.DiscountType);
            cmd.Parameters.AddWithValue("@Val", request.DiscountValue);
            cmd.Parameters.AddWithValue("@Min", request.MinOrderAmount);
            cmd.Parameters.AddWithValue("@Max", (object?)request.MaxDiscountAmount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Lim", (object?)request.UsageLimit ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Exp", (object?)request.ExpiresAtUtc ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            cmd.ExecuteNonQuery();
            return request.CouponId;
        }
        using (var cmd = new SqlCommand(@"
            INSERT INTO fit.Coupon (Code, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount, UsageLimit, ExpiresAtUtc, IsActive)
            VALUES (@Code, @Type, @Val, @Min, @Max, @Lim, @Exp, @Active);
            SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            cmd.Parameters.AddWithValue("@Code", request.Code.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Type", request.DiscountType);
            cmd.Parameters.AddWithValue("@Val", request.DiscountValue);
            cmd.Parameters.AddWithValue("@Min", request.MinOrderAmount);
            cmd.Parameters.AddWithValue("@Max", (object?)request.MaxDiscountAmount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Lim", (object?)request.UsageLimit ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Exp", (object?)request.ExpiresAtUtc ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public bool SetCouponActive(int couponId, bool isActive)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.Coupon SET IsActive = @Active WHERE CouponId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Active", isActive);
        cmd.Parameters.AddWithValue("@Id", couponId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminProductReviewDto> GetReviews()
    {
        var list = new List<AdminProductReviewDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 150 pr.ProductReviewId, pr.ProductId, p.ProductName, ISNULL(c.FullName, pr.ReviewerName),
                   CAST(pr.Rating AS INT) AS Rating, pr.Title, pr.Comment,
                   CAST(CASE WHEN pr.IsDeleted = 0 THEN 1 ELSE 0 END AS BIT) AS IsApproved, pr.CreatedAtUtc
            FROM fit.ProductReview pr
            INNER JOIN fit.Product p ON pr.ProductId = p.ProductId
            LEFT JOIN fit.Customer c ON pr.CustomerId = c.CustomerId
            ORDER BY pr.ProductReviewId DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminProductReviewDto
            {
                ReviewId = r.GetInt64(0),
                ProductId = r.GetInt64(1),
                ProductName = r.GetString(2),
                CustomerName = r.IsDBNull(3) ? "Customer" : r.GetString(3),
                Rating = r.GetInt32(4),
                Title = r.IsDBNull(5) ? null : r.GetString(5),
                Comment = r.IsDBNull(6) ? null : r.GetString(6),
                IsApproved = r.GetBoolean(7),
                CreatedAtUtc = r.GetDateTime(8)
            });
        }
        return list;
    }

    public bool SetReviewApproved(long reviewId, bool isApproved)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.ProductReview SET IsDeleted = CASE WHEN @Approved = 1 THEN 0 ELSE 1 END WHERE ProductReviewId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Approved", isApproved);
        cmd.Parameters.AddWithValue("@Id", reviewId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminNotificationTemplateDto> GetNotificationTemplates()
    {
        var list = new List<AdminNotificationTemplateDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TemplateId, Channel, EventKey, Subject, BodyTemplate, IsEnabled, UpdatedAtUtc
            FROM fit.NotificationTemplate ORDER BY TemplateId ASC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminNotificationTemplateDto
            {
                TemplateId = r.GetInt32(0),
                Channel = r.GetString(1),
                EventKey = r.GetString(2),
                Subject = r.GetString(3),
                BodyTemplate = r.GetString(4),
                IsEnabled = r.GetBoolean(5),
                UpdatedAtUtc = r.GetDateTime(6)
            });
        }
        return list;
    }

    public bool UpsertNotificationTemplate(AdminNotificationTemplateDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            UPDATE fit.NotificationTemplate
            SET Subject = @Subject, BodyTemplate = @Body, IsEnabled = @Enabled, UpdatedAtUtc = SYSUTCDATETIME()
            WHERE TemplateId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", request.TemplateId);
        cmd.Parameters.AddWithValue("@Subject", request.Subject);
        cmd.Parameters.AddWithValue("@Body", request.BodyTemplate);
        cmd.Parameters.AddWithValue("@Enabled", request.IsEnabled);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminProductImageDto> GetProductImages(long productId)
    {
        var list = new List<AdminProductImageDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT ProductImageId, ProductId, ImageUrl, AltText, CAST(DisplayOrder AS INT) AS DisplayOrder, IsPrimary
            FROM fit.ProductImage
            WHERE ProductId = @ProductId AND IsActive = 1
            ORDER BY IsPrimary DESC, DisplayOrder ASC, ProductImageId ASC;", conn);
        cmd.Parameters.AddWithValue("@ProductId", productId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminProductImageDto
            {
                ProductImageId = r.GetInt64(0),
                ProductId = r.GetInt64(1),
                ImageUrl = r.GetString(2),
                AltText = r.IsDBNull(3) ? null : r.GetString(3),
                DisplayOrder = r.GetInt32(4),
                IsPrimary = r.GetBoolean(5)
            });
        }
        return list;
    }

    public long AddProductImage(long productId, string imageUrl, string? altText, bool isPrimary, string imageSource)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (isPrimary)
        {
            using var clearCmd = new SqlCommand("UPDATE fit.ProductImage SET IsPrimary = 0 WHERE ProductId = @ProductId;", conn);
            clearCmd.Parameters.AddWithValue("@ProductId", productId);
            clearCmd.ExecuteNonQuery();
        }
        using var cmd = new SqlCommand(@"
            DECLARE @NextOrder SMALLINT = ISNULL((SELECT MAX(DisplayOrder) FROM fit.ProductImage WHERE ProductId = @ProductId), 0) + 1;
            DECLARE @HasPrimary BIT = CASE WHEN EXISTS (SELECT 1 FROM fit.ProductImage WHERE ProductId = @ProductId AND IsActive = 1 AND IsPrimary = 1) THEN 1 ELSE 0 END;
            INSERT INTO fit.ProductImage (ProductId, ImageUrl, AltText, DisplayOrder, IsPrimary, ImageSource, IsActive)
            VALUES (@ProductId, @Url, @Alt, @NextOrder, CASE WHEN @IsPrimary = 1 OR @HasPrimary = 0 THEN 1 ELSE 0 END, @Source, 1);
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", conn);
        cmd.Parameters.AddWithValue("@ProductId", productId);
        cmd.Parameters.AddWithValue("@Url", imageUrl);
        cmd.Parameters.AddWithValue("@Alt", (object?)altText ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@IsPrimary", isPrimary);
        cmd.Parameters.AddWithValue("@Source", imageSource);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public bool SetPrimaryProductImage(long productId, long imageId)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using (var clearCmd = new SqlCommand("UPDATE fit.ProductImage SET IsPrimary = 0 WHERE ProductId = @ProductId;", conn))
        {
            clearCmd.Parameters.AddWithValue("@ProductId", productId);
            clearCmd.ExecuteNonQuery();
        }
        using var setCmd = new SqlCommand("UPDATE fit.ProductImage SET IsPrimary = 1 WHERE ProductId = @ProductId AND ProductImageId = @ImageId;", conn);
        setCmd.Parameters.AddWithValue("@ProductId", productId);
        setCmd.Parameters.AddWithValue("@ImageId", imageId);
        return setCmd.ExecuteNonQuery() > 0;
    }

    public bool DeleteProductImage(long productId, long imageId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.ProductImage SET IsActive = 0, IsPrimary = 0 WHERE ProductId = @ProductId AND ProductImageId = @ImageId;", conn);
        cmd.Parameters.AddWithValue("@ProductId", productId);
        cmd.Parameters.AddWithValue("@ImageId", imageId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminProductVariantDto> GetProductVariants(long productId)
    {
        var list = new List<AdminProductVariantDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT VariantId, ProductId, VariantSKU, Size, Colour, Weight, Material, Price, StockQuantity, IsActive
            FROM fit.ProductVariant WHERE ProductId = @ProductId ORDER BY VariantId DESC;", conn);
        cmd.Parameters.AddWithValue("@ProductId", productId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminProductVariantDto
            {
                VariantId = r.GetInt64(0),
                ProductId = r.GetInt64(1),
                VariantSKU = r.GetString(2),
                Size = r.IsDBNull(3) ? null : r.GetString(3),
                Colour = r.IsDBNull(4) ? null : r.GetString(4),
                Weight = r.IsDBNull(5) ? null : r.GetString(5),
                Material = r.IsDBNull(6) ? null : r.GetString(6),
                Price = r.GetDecimal(7),
                StockQuantity = r.GetInt32(8),
                IsActive = r.GetBoolean(9)
            });
        }
        return list;
    }

    public long UpsertProductVariant(AdminProductVariantDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.VariantId > 0)
        {
            using var cmd = new SqlCommand(@"
                UPDATE fit.ProductVariant
                SET VariantSKU = @SKU, Size = @Size, Colour = @Colour, Weight = @Weight, Material = @Mat,
                    Price = @Price, StockQuantity = @Stock, IsActive = @Active
                WHERE VariantId = @Id AND ProductId = @Pid;", conn);
            cmd.Parameters.AddWithValue("@Id", request.VariantId);
            cmd.Parameters.AddWithValue("@Pid", request.ProductId);
            cmd.Parameters.AddWithValue("@SKU", request.VariantSKU.Trim());
            cmd.Parameters.AddWithValue("@Size", (object?)request.Size ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Colour", (object?)request.Colour ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Weight", (object?)request.Weight ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Mat", (object?)request.Material ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Price", request.Price);
            cmd.Parameters.AddWithValue("@Stock", request.StockQuantity);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            cmd.ExecuteNonQuery();
            return request.VariantId;
        }
        using (var cmd = new SqlCommand(@"
            INSERT INTO fit.ProductVariant (ProductId, VariantSKU, Size, Colour, Weight, Material, Price, StockQuantity, IsActive)
            VALUES (@Pid, @SKU, @Size, @Colour, @Weight, @Mat, @Price, @Stock, @Active);
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", conn))
        {
            cmd.Parameters.AddWithValue("@Pid", request.ProductId);
            cmd.Parameters.AddWithValue("@SKU", request.VariantSKU.Trim());
            cmd.Parameters.AddWithValue("@Size", (object?)request.Size ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Colour", (object?)request.Colour ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Weight", (object?)request.Weight ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Mat", (object?)request.Material ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Price", request.Price);
            cmd.Parameters.AddWithValue("@Stock", request.StockQuantity);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
    }

    public bool DeleteProductVariant(long productId, long variantId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM fit.ProductVariant WHERE ProductId = @Pid AND VariantId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Pid", productId);
        cmd.Parameters.AddWithValue("@Id", variantId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public Guid CreateBulkImportJob(string fileName, int totalRows, string? createdBy)
    {
        var jobId = Guid.NewGuid();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            INSERT INTO fit.BulkImportJob (JobId, FileName, TotalRows, Status, CreatedBy)
            VALUES (@JobId, @FileName, @TotalRows, N'Processing', @By);", conn);
        cmd.Parameters.AddWithValue("@JobId", jobId);
        cmd.Parameters.AddWithValue("@FileName", fileName);
        cmd.Parameters.AddWithValue("@TotalRows", totalRows);
        cmd.Parameters.AddWithValue("@By", (object?)createdBy ?? DBNull.Value);
        conn.Open();
        cmd.ExecuteNonQuery();
        return jobId;
    }

    public void ProcessBulkImportRows(Guid jobId, List<(int RowNo, string SKU, string ProductName, string CategoryName, string? BrandName, decimal Price, decimal? CompareAtPrice, int StockQuantity, string? ShortDescription, bool IsPublished)> rows)
    {
        int processed = 0, success = 0, errors = 0;
        var errorLines = new System.Text.StringBuilder();
        errorLines.AppendLine("RowNo,SKU,Error");

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        var catMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        using (var cCmd = new SqlCommand("SELECT CategoryId, CategoryName FROM fit.ProductCategory;", conn))
        using (var r = cCmd.ExecuteReader())
        {
            while (r.Read()) catMap[r.GetString(1).Trim()] = r.GetInt32(0);
        }

        var brandMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        using (var bCmd = new SqlCommand("SELECT BrandId, BrandName FROM fit.Brand;", conn))
        using (var r = bCmd.ExecuteReader())
        {
            while (r.Read()) brandMap[r.GetString(1).Trim()] = r.GetInt32(0);
        }

        var defaultCatId = catMap.Values.FirstOrDefault();
        foreach (var row in rows)
        {
            processed++;
            try
            {
                if (string.IsNullOrWhiteSpace(row.SKU) || string.IsNullOrWhiteSpace(row.ProductName) || row.Price <= 0)
                    throw new InvalidOperationException("SKU, ProductName, and positive Price are required.");

                var catId = (!string.IsNullOrWhiteSpace(row.CategoryName) && catMap.TryGetValue(row.CategoryName.Trim(), out var cid))
                    ? cid
                    : defaultCatId;
                int? brandId = (!string.IsNullOrWhiteSpace(row.BrandName) && brandMap.TryGetValue(row.BrandName.Trim(), out var bid))
                    ? bid
                    : null;

                var slug = $"{row.ProductName.Trim().ToLowerInvariant().Replace(' ', '-')}-{row.SKU.Trim().ToLowerInvariant().Replace(' ', '-')}";
                using var upCmd = new SqlCommand(@"
                    IF EXISTS (SELECT 1 FROM fit.Product WHERE SKU = @SKU)
                    BEGIN
                        UPDATE fit.Product
                        SET ProductName = @Name, CategoryId = @CatId, BrandId = @BrandId, Price = @Price,
                            CompareAtPrice = @Mrp, StockQuantity = @Stock, ShortDescription = @Desc,
                            IsPublished = @Pub, UpdatedAtUtc = SYSUTCDATETIME()
                        WHERE SKU = @SKU;
                    END
                    ELSE
                    BEGIN
                        INSERT INTO fit.Product (SKU, ProductName, Slug, CategoryId, BrandId, ShortDescription, Price, CompareAtPrice, CurrencyCode, StockQuantity, WarrantyMonths, IsActive, IsPublished)
                        VALUES (@SKU, @Name, @Slug, @CatId, @BrandId, @Desc, @Price, @Mrp, N'INR', @Stock, 12, 1, @Pub);
                    END", conn);
                upCmd.Parameters.AddWithValue("@SKU", row.SKU.Trim());
                upCmd.Parameters.AddWithValue("@Name", row.ProductName.Trim());
                upCmd.Parameters.AddWithValue("@Slug", slug);
                upCmd.Parameters.AddWithValue("@CatId", catId);
                upCmd.Parameters.AddWithValue("@BrandId", (object?)brandId ?? DBNull.Value);
                upCmd.Parameters.AddWithValue("@Desc", (object?)row.ShortDescription ?? DBNull.Value);
                upCmd.Parameters.AddWithValue("@Price", row.Price);
                upCmd.Parameters.AddWithValue("@Mrp", (object?)row.CompareAtPrice ?? DBNull.Value);
                upCmd.Parameters.AddWithValue("@Stock", Math.Max(0, row.StockQuantity));
                upCmd.Parameters.AddWithValue("@Pub", row.IsPublished);
                upCmd.ExecuteNonQuery();
                success++;
            }
            catch (Exception ex)
            {
                errors++;
                errorLines.AppendLine($"{row.RowNo},\"{row.SKU.Replace("\"", "\"\"")}\",\"{ex.Message.Replace("\"", "\"\"")}\"");
            }

            if (processed % 250 == 0)
            {
                using var progCmd = new SqlCommand("UPDATE fit.BulkImportJob SET ProcessedRows = @P, SuccessCount = @S, ErrorCount = @E WHERE JobId = @Id;", conn);
                progCmd.Parameters.AddWithValue("@P", processed);
                progCmd.Parameters.AddWithValue("@S", success);
                progCmd.Parameters.AddWithValue("@E", errors);
                progCmd.Parameters.AddWithValue("@Id", jobId);
                progCmd.ExecuteNonQuery();
            }
        }

        using var doneCmd = new SqlCommand(@"
            UPDATE fit.BulkImportJob
            SET ProcessedRows = @P, SuccessCount = @S, ErrorCount = @E,
                Status = N'Completed', ErrorCsv = @ErrCsv, CompletedAtUtc = SYSUTCDATETIME()
            WHERE JobId = @Id;", conn);
        doneCmd.Parameters.AddWithValue("@P", processed);
        doneCmd.Parameters.AddWithValue("@S", success);
        doneCmd.Parameters.AddWithValue("@E", errors);
        doneCmd.Parameters.AddWithValue("@ErrCsv", errors > 0 ? errorLines.ToString() : (object)DBNull.Value);
        doneCmd.Parameters.AddWithValue("@Id", jobId);
        doneCmd.ExecuteNonQuery();
    }

    public AdminBulkImportJobDto? GetBulkImportJob(Guid jobId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT JobId, FileName, TotalRows, ProcessedRows, SuccessCount, ErrorCount, Status, ErrorCsv, CreatedAtUtc, CompletedAtUtc
            FROM fit.BulkImportJob WHERE JobId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", jobId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new AdminBulkImportJobDto
        {
            JobId = r.GetGuid(0),
            FileName = r.GetString(1),
            TotalRows = r.GetInt32(2),
            ProcessedRows = r.GetInt32(3),
            SuccessCount = r.GetInt32(4),
            ErrorCount = r.GetInt32(5),
            Status = r.GetString(6),
            ErrorCsv = r.IsDBNull(7) ? null : r.GetString(7),
            CreatedAtUtc = r.GetDateTime(8),
            CompletedAtUtc = r.IsDBNull(9) ? null : r.GetDateTime(9)
        };
    }

    public List<AdminBulkImportJobDto> GetBulkImportHistory()
    {
        var list = new List<AdminBulkImportJobDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 20 JobId, FileName, TotalRows, ProcessedRows, SuccessCount, ErrorCount, Status, ErrorCsv, CreatedAtUtc, CompletedAtUtc
            FROM fit.BulkImportJob ORDER BY CreatedAtUtc DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminBulkImportJobDto
            {
                JobId = r.GetGuid(0),
                FileName = r.GetString(1),
                TotalRows = r.GetInt32(2),
                ProcessedRows = r.GetInt32(3),
                SuccessCount = r.GetInt32(4),
                ErrorCount = r.GetInt32(5),
                Status = r.GetString(6),
                ErrorCsv = r.IsDBNull(7) ? null : r.GetString(7),
                CreatedAtUtc = r.GetDateTime(8),
                CompletedAtUtc = r.IsDBNull(9) ? null : r.GetDateTime(9)
            });
        }
        return list;
    }

    public List<AdminWarehouseDto> GetWarehouses()
    {
        var list = new List<AdminWarehouseDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT WarehouseId, WarehouseCode, WarehouseName, City, State, IsStore, IsActive FROM fit.Warehouse ORDER BY WarehouseId ASC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminWarehouseDto
            {
                WarehouseId = r.GetInt32(0),
                WarehouseCode = r.GetString(1),
                WarehouseName = r.GetString(2),
                City = r.IsDBNull(3) ? null : r.GetString(3),
                State = r.IsDBNull(4) ? null : r.GetString(4),
                IsStore = r.GetBoolean(5),
                IsActive = r.GetBoolean(6)
            });
        }
        return list;
    }

    public int UpsertWarehouse(AdminWarehouseDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.WarehouseId > 0)
        {
            using var cmd = new SqlCommand(@"
                UPDATE fit.Warehouse SET WarehouseCode = @Code, WarehouseName = @Name, City = @City, State = @State, IsStore = @Store, IsActive = @Active
                WHERE WarehouseId = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", request.WarehouseId);
            cmd.Parameters.AddWithValue("@Code", request.WarehouseCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Name", request.WarehouseName.Trim());
            cmd.Parameters.AddWithValue("@City", (object?)request.City ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@State", (object?)request.State ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Store", request.IsStore);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            cmd.ExecuteNonQuery();
            return request.WarehouseId;
        }
        using (var cmd = new SqlCommand(@"
            INSERT INTO fit.Warehouse (WarehouseCode, WarehouseName, City, State, IsStore, IsActive)
            VALUES (@Code, @Name, @City, @State, @Store, @Active);
            SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            cmd.Parameters.AddWithValue("@Code", request.WarehouseCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Name", request.WarehouseName.Trim());
            cmd.Parameters.AddWithValue("@City", (object?)request.City ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@State", (object?)request.State ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Store", request.IsStore);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public List<AdminProductStockDto> GetProductStockDetails(int? warehouseId, string? search)
    {
        var list = new List<AdminProductStockDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT p.ProductId, p.SKU, p.ProductName, c.CategoryName,
                   w.WarehouseId, w.WarehouseName,
                   ISNULL(sd.AvailableQty, CASE WHEN w.WarehouseCode = N'WH-MAIN' THEN p.StockQuantity ELSE 0 END) AS AvailableQty,
                   ISNULL(sd.ReservedQty, 0) AS ReservedQty,
                   ISNULL(sd.DamagedQty, 0) AS DamagedQty,
                   ISNULL(sd.MinStockLevel, 5) AS MinStockLevel
            FROM fit.Product p
            LEFT JOIN fit.ProductCategory c ON p.CategoryId = c.CategoryId
            CROSS JOIN fit.Warehouse w
            LEFT JOIN fit.ProductStockDetail sd ON sd.ProductId = p.ProductId AND sd.WarehouseId = w.WarehouseId
            WHERE (@WhId IS NULL OR @WhId = 0 OR w.WarehouseId = @WhId)
              AND (sd.StockDetailId IS NOT NULL OR w.WarehouseCode = N'WH-MAIN')
              AND (@Search IS NULL OR @Search = N'' OR p.ProductName LIKE N'%' + @Search + N'%' OR p.SKU LIKE N'%' + @Search + N'%')
            ORDER BY AvailableQty ASC, p.ProductId DESC;", conn);
        cmd.Parameters.AddWithValue("@WhId", (object?)warehouseId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var avail = r.GetInt32(6);
            var res = r.GetInt32(7);
            var dmg = r.GetInt32(8);
            list.Add(new AdminProductStockDto
            {
                ProductId = r.GetInt64(0),
                SKU = r.GetString(1),
                ProductName = r.GetString(2),
                CategoryName = r.IsDBNull(3) ? null : r.GetString(3),
                WarehouseId = r.GetInt32(4),
                WarehouseName = r.GetString(5),
                AvailableQty = avail,
                ReservedQty = res,
                DamagedQty = dmg,
                TotalQty = avail + res + dmg,
                MinStockLevel = r.GetInt32(9)
            });
        }
        return list;
    }

    public bool RecordStockEntry(AdminStockEntryRequest request, string? createdBy)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();

        int prevAvail = 0;
        using (var getCmd = new SqlCommand(@"
            IF NOT EXISTS (SELECT 1 FROM fit.ProductStockDetail WHERE ProductId = @Pid AND WarehouseId = @WhId)
            BEGIN
                INSERT INTO fit.ProductStockDetail (ProductId, WarehouseId, AvailableQty, ReservedQty, DamagedQty, MinStockLevel)
                VALUES (@Pid, @WhId, 0, 0, 0, 5);
            END
            SELECT AvailableQty FROM fit.ProductStockDetail WHERE ProductId = @Pid AND WarehouseId = @WhId;", conn, tx))
        {
            getCmd.Parameters.AddWithValue("@Pid", request.ProductId);
            getCmd.Parameters.AddWithValue("@WhId", request.WarehouseId);
            prevAvail = Convert.ToInt32(getCmd.ExecuteScalar());
        }

        int newAvail = prevAvail;
        int dmgDelta = 0;
        int resDelta = 0;
        if (request.MovementType.Equals("Damaged", StringComparison.OrdinalIgnoreCase))
        {
            var dmgCount = Math.Abs(request.QuantityDelta);
            newAvail = Math.Max(0, prevAvail - dmgCount);
            dmgDelta = dmgCount;
        }
        else if (request.MovementType.Equals("Reserved", StringComparison.OrdinalIgnoreCase))
        {
            newAvail = Math.Max(0, prevAvail - request.QuantityDelta);
            resDelta = request.QuantityDelta;
        }
        else
        {
            newAvail = Math.Max(0, prevAvail + request.QuantityDelta);
        }

        using (var updCmd = new SqlCommand(@"
            UPDATE fit.ProductStockDetail
            SET AvailableQty = @NewAvail,
                DamagedQty = CASE WHEN DamagedQty + @Dmg < 0 THEN 0 ELSE DamagedQty + @Dmg END,
                ReservedQty = CASE WHEN ReservedQty + @Res < 0 THEN 0 ELSE ReservedQty + @Res END,
                MinStockLevel = ISNULL(@MinLvl, MinStockLevel),
                UpdatedAtUtc = SYSUTCDATETIME()
            WHERE ProductId = @Pid AND WarehouseId = @WhId;

            UPDATE fit.Product
            SET StockQuantity = ISNULL((SELECT SUM(AvailableQty) FROM fit.ProductStockDetail WHERE ProductId = @Pid), 0),
                UpdatedAtUtc = SYSUTCDATETIME()
            WHERE ProductId = @Pid;", conn, tx))
        {
            updCmd.Parameters.AddWithValue("@NewAvail", newAvail);
            updCmd.Parameters.AddWithValue("@Dmg", dmgDelta);
            updCmd.Parameters.AddWithValue("@Res", resDelta);
            updCmd.Parameters.AddWithValue("@MinLvl", (object?)request.MinStockLevel ?? DBNull.Value);
            updCmd.Parameters.AddWithValue("@Pid", request.ProductId);
            updCmd.Parameters.AddWithValue("@WhId", request.WarehouseId);
            updCmd.ExecuteNonQuery();
        }

        using (var logCmd = new SqlCommand(@"
            INSERT INTO fit.InventoryTransaction (ProductId, WarehouseId, MovementType, DeltaQuantity, PreviousStock, NewStock, Reason, CreatedBy)
            VALUES (@Pid, @WhId, @Type, @Delta, @Prev, @New, @Reason, @By);", conn, tx))
        {
            logCmd.Parameters.AddWithValue("@Pid", request.ProductId);
            logCmd.Parameters.AddWithValue("@WhId", request.WarehouseId);
            logCmd.Parameters.AddWithValue("@Type", request.MovementType);
            logCmd.Parameters.AddWithValue("@Delta", request.QuantityDelta);
            logCmd.Parameters.AddWithValue("@Prev", prevAvail);
            logCmd.Parameters.AddWithValue("@New", newAvail);
            logCmd.Parameters.AddWithValue("@Reason", request.Reason);
            logCmd.Parameters.AddWithValue("@By", (object?)createdBy ?? DBNull.Value);
            logCmd.ExecuteNonQuery();
        }

        tx.Commit();
        return true;
    }

    public (bool Success, string Message) TransferStock(AdminStockTransferRequest request, string? createdBy)
    {
        if (request.FromWarehouseId == request.ToWarehouseId)
            return (false, "Source and destination warehouses must be different.");
        if (request.Quantity <= 0)
            return (false, "Transfer quantity must be greater than zero.");

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();

        int srcAvail;
        using (var srcCmd = new SqlCommand("SELECT ISNULL((SELECT AvailableQty FROM fit.ProductStockDetail WHERE ProductId = @Pid AND WarehouseId = @WhId), 0);", conn, tx))
        {
            srcCmd.Parameters.AddWithValue("@Pid", request.ProductId);
            srcCmd.Parameters.AddWithValue("@WhId", request.FromWarehouseId);
            srcAvail = Convert.ToInt32(srcCmd.ExecuteScalar());
        }
        if (srcAvail < request.Quantity)
            return (false, $"Insufficient available stock in source warehouse (available: {srcAvail}).");

        int dstPrev = 0;
        using (var dstCmd = new SqlCommand(@"
            IF NOT EXISTS (SELECT 1 FROM fit.ProductStockDetail WHERE ProductId = @Pid AND WarehouseId = @ToWh)
                INSERT INTO fit.ProductStockDetail (ProductId, WarehouseId, AvailableQty, ReservedQty, DamagedQty, MinStockLevel) VALUES (@Pid, @ToWh, 0, 0, 0, 5);
            SELECT AvailableQty FROM fit.ProductStockDetail WHERE ProductId = @Pid AND WarehouseId = @ToWh;", conn, tx))
        {
            dstCmd.Parameters.AddWithValue("@Pid", request.ProductId);
            dstCmd.Parameters.AddWithValue("@ToWh", request.ToWarehouseId);
            dstPrev = Convert.ToInt32(dstCmd.ExecuteScalar());
        }

        using (var upd = new SqlCommand(@"
            UPDATE fit.ProductStockDetail SET AvailableQty = AvailableQty - @Qty, UpdatedAtUtc = SYSUTCDATETIME() WHERE ProductId = @Pid AND WarehouseId = @FromWh;
            UPDATE fit.ProductStockDetail SET AvailableQty = AvailableQty + @Qty, UpdatedAtUtc = SYSUTCDATETIME() WHERE ProductId = @Pid AND WarehouseId = @ToWh;
            INSERT INTO fit.InventoryTransaction (ProductId, WarehouseId, TargetWarehouseId, MovementType, DeltaQuantity, PreviousStock, NewStock, Reason, CreatedBy)
            VALUES (@Pid, @FromWh, @ToWh, N'Transfer', @Qty, @SrcPrev, @SrcPrev - @Qty, @Reason, @By);", conn, tx))
        {
            upd.Parameters.AddWithValue("@Qty", request.Quantity);
            upd.Parameters.AddWithValue("@Pid", request.ProductId);
            upd.Parameters.AddWithValue("@FromWh", request.FromWarehouseId);
            upd.Parameters.AddWithValue("@ToWh", request.ToWarehouseId);
            upd.Parameters.AddWithValue("@SrcPrev", srcAvail);
            upd.Parameters.AddWithValue("@Reason", string.IsNullOrWhiteSpace(request.Reason) ? $"Transfer WH#{request.FromWarehouseId} -> WH#{request.ToWarehouseId}" : request.Reason);
            upd.Parameters.AddWithValue("@By", (object?)createdBy ?? DBNull.Value);
            upd.ExecuteNonQuery();
        }

        tx.Commit();
        return (true, "Stock transferred successfully.");
    }

    public AdminOrderDetailDto? GetOrderDetail(long orderId)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        AdminOrderDetailDto? dto = null;
        using (var cmd = new SqlCommand(@"
            SELECT o.OrderId, o.OrderNumber, o.CustomerId, c.FullName, c.Email, c.MobileNumber,
                   o.SubtotalAmount, o.DiscountAmount, o.TaxAmount, o.ShippingAmount, o.DeliveryCharges,
                   o.TotalAmount, o.CurrencyCode, o.OrderStatus, o.PaymentStatus, o.DeliveryType,
                   o.DeliveryStatus, o.DeliveryPartnerId, dp.Name, o.ShippingAddressJson,
                   o.InternalNotes, o.CancelReason, o.CreatedAtUtc
            FROM fit.[Order] o
            INNER JOIN fit.Customer c ON o.CustomerId = c.CustomerId
            LEFT JOIN fit.DeliveryPartner dp ON o.DeliveryPartnerId = dp.DeliveryPartnerId
            WHERE o.OrderId = @OrderId;", conn))
        {
            cmd.Parameters.AddWithValue("@OrderId", orderId);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                dto = new AdminOrderDetailDto
                {
                    OrderId = r.GetInt64(0),
                    OrderNumber = r.GetString(1),
                    CustomerId = r.GetInt64(2),
                    CustomerName = r.GetString(3),
                    CustomerEmail = r.GetString(4),
                    CustomerMobile = r.IsDBNull(5) ? null : r.GetString(5),
                    SubtotalAmount = r.GetDecimal(6),
                    DiscountAmount = r.GetDecimal(7),
                    TaxAmount = r.GetDecimal(8),
                    ShippingAmount = r.GetDecimal(9),
                    DeliveryCharges = r.GetDecimal(10),
                    TotalAmount = r.GetDecimal(11),
                    CurrencyCode = r.GetString(12),
                    OrderStatus = r.GetString(13),
                    PaymentStatus = r.GetString(14),
                    DeliveryType = r.GetString(15),
                    DeliveryStatus = r.GetString(16),
                    DeliveryPartnerId = r.IsDBNull(17) ? null : r.GetInt64(17),
                    DeliveryPartnerName = r.IsDBNull(18) ? null : r.GetString(18),
                    ShippingAddressJson = r.IsDBNull(19) ? null : r.GetString(19),
                    InternalNotes = r.IsDBNull(20) ? null : r.GetString(20),
                    CancelReason = r.IsDBNull(21) ? null : r.GetString(21),
                    CreatedAtUtc = r.GetDateTime(22)
                };
            }
        }
        if (dto == null) return null;
        dto.Items = GetOrderItems(orderId);
        using (var hCmd = new SqlCommand("SELECT HistoryId, Status, Remarks, UpdatedBy, CreatedAtUtc FROM fit.OrderStatusHistory WHERE OrderId = @OrderId ORDER BY HistoryId DESC;", conn))
        {
            hCmd.Parameters.AddWithValue("@OrderId", orderId);
            using var r = hCmd.ExecuteReader();
            while (r.Read())
            {
                dto.Timeline.Add(new AdminOrderHistoryDto
                {
                    HistoryId = r.GetInt64(0),
                    Status = r.GetString(1),
                    Remarks = r.IsDBNull(2) ? null : r.GetString(2),
                    UpdatedBy = r.IsDBNull(3) ? null : r.GetString(3),
                    CreatedAtUtc = r.GetDateTime(4)
                });
            }
        }
        return dto;
    }

    public bool SaveOrderNote(long orderId, string note)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.[Order] SET InternalNotes = @Note, UpdatedAtUtc = SYSUTCDATETIME() WHERE OrderId = @OrderId;", conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        cmd.Parameters.AddWithValue("@Note", note);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool CancelOrderWithReason(long orderId, string reason, string? updatedBy)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        using (var cmd = new SqlCommand(@"
            UPDATE fit.[Order]
            SET OrderStatus = N'Cancelled', DeliveryStatus = N'Cancelled', CancelReason = @Reason, UpdatedAtUtc = SYSUTCDATETIME()
            WHERE OrderId = @OrderId AND OrderStatus <> N'Cancelled';", conn, tx))
        {
            cmd.Parameters.AddWithValue("@OrderId", orderId);
            cmd.Parameters.AddWithValue("@Reason", reason);
            if (cmd.ExecuteNonQuery() == 0) return false;
        }
        using (var restock = new SqlCommand(@"
            UPDATE p SET p.StockQuantity = p.StockQuantity + oi.Quantity
            FROM fit.Product p
            INNER JOIN fit.OrderItem oi ON oi.ProductId = p.ProductId
            WHERE oi.OrderId = @OrderId;", conn, tx))
        {
            restock.Parameters.AddWithValue("@OrderId", orderId);
            restock.ExecuteNonQuery();
        }
        using (var hCmd = new SqlCommand(@"
            INSERT INTO fit.OrderStatusHistory (OrderId, Status, Remarks, UpdatedBy)
            VALUES (@OrderId, N'Cancelled', @Remarks, @By);", conn, tx))
        {
            hCmd.Parameters.AddWithValue("@OrderId", orderId);
            hCmd.Parameters.AddWithValue("@Remarks", $"Cancelled: {reason}");
            hCmd.Parameters.AddWithValue("@By", (object?)updatedBy ?? DBNull.Value);
            hCmd.ExecuteNonQuery();
        }
        tx.Commit();
        return true;
    }

    public (bool Success, string Message) InitiateOrderRefund(long orderId, decimal? amount, string reason, string? updatedBy)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        long txnId = 0;
        long customerId = 0;
        decimal capturedAmt = 0;
        using (var chk = new SqlCommand(@"
            SELECT TOP 1 pt.TransactionId, o.CustomerId, pt.Amount
            FROM fit.PaymentTransaction pt
            INNER JOIN fit.[Order] o ON pt.OrderId = o.OrderId
            WHERE pt.OrderId = @OrderId AND pt.Status = N'Success'
            ORDER BY pt.TransactionId DESC;", conn))
        {
            chk.Parameters.AddWithValue("@OrderId", orderId);
            using var r = chk.ExecuteReader();
            if (r.Read())
            {
                txnId = r.GetInt64(0);
                customerId = r.GetInt64(1);
                capturedAmt = r.GetDecimal(2);
            }
        }
        if (txnId == 0)
            return (false, "No successful payment transaction found for this order.");

        var refundAmt = amount.HasValue && amount.Value > 0 ? Math.Min(amount.Value, capturedAmt) : capturedAmt;
        var refundRef = $"RF-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        using var cmd = new SqlCommand("fit.uspCreatePaymentRefund", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@TransactionId", txnId);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        cmd.Parameters.AddWithValue("@RefundRef", refundRef);
        cmd.Parameters.AddWithValue("@Amount", refundAmt);
        cmd.Parameters.AddWithValue("@Reason", reason);
        cmd.Parameters.AddWithValue("@TargetStatus", "Success");

        bool ok = false;
        string msg = "Unable to create refund.";
        using (var r = cmd.ExecuteReader())
        {
            if (r.Read())
            {
                ok = r.GetBoolean(0);
                msg = r.GetString(1);
            }
        }
        if (ok)
        {
            using var hCmd = new SqlCommand(@"
                INSERT INTO fit.OrderStatusHistory (OrderId, Status, Remarks, UpdatedBy)
                VALUES (@OrderId, N'Refund Completed', @Remarks, @By);", conn);
            hCmd.Parameters.AddWithValue("@OrderId", orderId);
            hCmd.Parameters.AddWithValue("@Remarks", $"Admin refund {refundRef} processed for INR {refundAmt}: {reason}");
            hCmd.Parameters.AddWithValue("@By", (object?)updatedBy ?? DBNull.Value);
            hCmd.ExecuteNonQuery();
        }
        return (ok, ok ? $"Refund {refundRef} processed for ₹{refundAmt}." : msg);
    }

    public AdminCustomerDetailDto? GetCustomerDetail(long customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        AdminCustomerDetailDto? dto = null;
        using (var cmd = new SqlCommand(@"
            SELECT c.CustomerId, c.FullName, c.Email, c.MobileNumber, c.IsActive, c.SupportNotes, c.CreatedAtUtc,
                   (SELECT COUNT(1) FROM fit.[Order] o WHERE o.CustomerId = c.CustomerId) AS TotalOrders,
                   (SELECT ISNULL(SUM(TotalAmount), 0) FROM fit.[Order] o WHERE o.CustomerId = c.CustomerId AND o.OrderStatus <> N'Cancelled') AS TotalPurchases
            FROM fit.Customer c
            WHERE c.CustomerId = @Cid AND c.IsDeleted = 0;", conn))
        {
            cmd.Parameters.AddWithValue("@Cid", customerId);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                dto = new AdminCustomerDetailDto
                {
                    CustomerId = r.GetInt64(0),
                    FullName = r.GetString(1),
                    Email = r.GetString(2),
                    MobileNumber = r.IsDBNull(3) ? null : r.GetString(3),
                    IsActive = r.GetBoolean(4),
                    SupportNotes = r.IsDBNull(5) ? null : r.GetString(5),
                    CreatedAtUtc = r.GetDateTime(6),
                    TotalOrders = r.GetInt32(7),
                    TotalPurchases = r.GetDecimal(8)
                };
            }
        }
        if (dto == null) return null;

        using (var aCmd = new SqlCommand(@"
            SELECT AddressId, AddressType, ContactName, MobileNumber,
                   ISNULL(CompleteAddress, CONCAT(ISNULL(FlatNumber,''), ' ', ISNULL(BuildingName,''), ' ', ISNULL(Area,''), ', ', City, ', ', State, ' - ', Pincode)),
                   City, State, Pincode, IsDefault
            FROM fit.CustomerAddress
            WHERE CustomerId = @Cid AND IsActive = 1
            ORDER BY IsDefault DESC, AddressId DESC;", conn))
        {
            aCmd.Parameters.AddWithValue("@Cid", customerId);
            using var r = aCmd.ExecuteReader();
            while (r.Read())
            {
                dto.Addresses.Add(new AdminCustomerAddressDto
                {
                    AddressId = r.GetInt64(0),
                    AddressType = r.GetString(1),
                    ContactName = r.GetString(2),
                    MobileNumber = r.GetString(3),
                    CompleteAddress = r.GetString(4),
                    City = r.GetString(5),
                    State = r.GetString(6),
                    Pincode = r.GetString(7),
                    IsDefault = r.GetBoolean(8)
                });
            }
        }

        using (var oCmd = new SqlCommand(@"
            SELECT o.OrderId, o.OrderNumber, o.TotalAmount, o.OrderStatus, o.PaymentStatus,
                   (SELECT COUNT(1) FROM fit.OrderItem oi WHERE oi.OrderId = o.OrderId) AS ItemCount,
                   o.CreatedAtUtc
            FROM fit.[Order] o WHERE o.CustomerId = @Cid ORDER BY o.OrderId DESC;", conn))
        {
            oCmd.Parameters.AddWithValue("@Cid", customerId);
            using var r = oCmd.ExecuteReader();
            while (r.Read())
            {
                dto.Orders.Add(new AdminFitOrderDto
                {
                    OrderId = r.GetInt64(0),
                    OrderNumber = r.GetString(1),
                    CustomerId = customerId,
                    CustomerName = dto.FullName,
                    CustomerEmail = dto.Email,
                    TotalAmount = r.GetDecimal(2),
                    OrderStatus = r.GetString(3),
                    PaymentStatus = r.GetString(4),
                    ItemCount = r.GetInt32(5),
                    CreatedAtUtc = r.GetDateTime(6)
                });
            }
        }

        using (var pCmd = new SqlCommand(@"
            SELECT pt.TransactionId, pt.OrderId, o.OrderNumber, pt.TransactionRef, pt.Amount, pt.PaymentMethod, pt.Status, pt.CreatedAtUtc
            FROM fit.PaymentTransaction pt
            INNER JOIN fit.[Order] o ON pt.OrderId = o.OrderId
            WHERE pt.CustomerId = @Cid ORDER BY pt.TransactionId DESC;", conn))
        {
            pCmd.Parameters.AddWithValue("@Cid", customerId);
            using var r = pCmd.ExecuteReader();
            while (r.Read())
            {
                dto.Payments.Add(new AdminPaymentTransactionDto
                {
                    TransactionId = r.GetInt64(0),
                    OrderId = r.GetInt64(1),
                    OrderNumber = r.GetString(2),
                    CustomerName = dto.FullName,
                    TransactionRef = r.GetString(3),
                    Amount = r.GetDecimal(4),
                    PaymentMethod = r.GetString(5),
                    Status = r.GetString(6),
                    CreatedAtUtc = r.GetDateTime(7)
                });
            }
        }

        using (var rCmd = new SqlCommand(@"
            SELECT pr.ProductReviewId, pr.ProductId, p.ProductName, CAST(pr.Rating AS INT) AS Rating,
                   pr.Title, pr.Comment, CAST(CASE WHEN pr.IsDeleted = 0 THEN 1 ELSE 0 END AS BIT) AS IsApproved, pr.CreatedAtUtc
            FROM fit.ProductReview pr
            INNER JOIN fit.Product p ON pr.ProductId = p.ProductId
            WHERE pr.CustomerId = @Cid ORDER BY pr.ProductReviewId DESC;", conn))
        {
            rCmd.Parameters.AddWithValue("@Cid", customerId);
            using var r = rCmd.ExecuteReader();
            while (r.Read())
            {
                dto.Reviews.Add(new AdminProductReviewDto
                {
                    ReviewId = r.GetInt64(0),
                    ProductId = r.GetInt64(1),
                    ProductName = r.GetString(2),
                    CustomerName = dto.FullName,
                    Rating = r.GetInt32(3),
                    Title = r.IsDBNull(4) ? null : r.GetString(4),
                    Comment = r.IsDBNull(5) ? null : r.GetString(5),
                    IsApproved = r.GetBoolean(6),
                    CreatedAtUtc = r.GetDateTime(7)
                });
            }
        }

        return dto;
    }

    public bool UpdateCustomer(long customerId, AdminUpdateCustomerRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            UPDATE fit.Customer
            SET FullName = @Name, MobileNumber = @Mobile, IsActive = @Active, SupportNotes = @Notes
            WHERE CustomerId = @Cid AND IsDeleted = 0;", conn);
        cmd.Parameters.AddWithValue("@Cid", customerId);
        cmd.Parameters.AddWithValue("@Name", request.FullName.Trim());
        cmd.Parameters.AddWithValue("@Mobile", (object?)request.MobileNumber?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Active", request.IsActive);
        cmd.Parameters.AddWithValue("@Notes", (object?)request.SupportNotes ?? DBNull.Value);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminPromotionDto> GetPromotions()
    {
        var list = new List<AdminPromotionDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT PromotionId, Title, PromoType, DiscountPercent, StartDateUtc, EndDateUtc, IsActive FROM fit.Promotion ORDER BY PromotionId DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminPromotionDto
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
        return list;
    }

    public int UpsertPromotion(AdminPromotionDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.PromotionId > 0)
        {
            using var cmd = new SqlCommand(@"
                UPDATE fit.Promotion SET Title = @Title, PromoType = @Type, DiscountPercent = @Disc, StartDateUtc = @Start, EndDateUtc = @End, IsActive = @Active
                WHERE PromotionId = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", request.PromotionId);
            cmd.Parameters.AddWithValue("@Title", request.Title.Trim());
            cmd.Parameters.AddWithValue("@Type", request.PromoType);
            cmd.Parameters.AddWithValue("@Disc", request.DiscountPercent);
            cmd.Parameters.AddWithValue("@Start", request.StartDateUtc);
            cmd.Parameters.AddWithValue("@End", (object?)request.EndDateUtc ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            cmd.ExecuteNonQuery();
            return request.PromotionId;
        }
        using (var cmd = new SqlCommand(@"
            INSERT INTO fit.Promotion (Title, PromoType, DiscountPercent, StartDateUtc, EndDateUtc, IsActive)
            VALUES (@Title, @Type, @Disc, @Start, @End, @Active);
            SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            cmd.Parameters.AddWithValue("@Title", request.Title.Trim());
            cmd.Parameters.AddWithValue("@Type", request.PromoType);
            cmd.Parameters.AddWithValue("@Disc", request.DiscountPercent);
            cmd.Parameters.AddWithValue("@Start", request.StartDateUtc);
            cmd.Parameters.AddWithValue("@End", (object?)request.EndDateUtc ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Active", request.IsActive);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public bool SetPromotionActive(int promotionId, bool isActive)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.Promotion SET IsActive = @Active WHERE PromotionId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Active", isActive);
        cmd.Parameters.AddWithValue("@Id", promotionId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool SetProductFlags(long productId, AdminProductFlagsRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            UPDATE fit.Product SET IsFeatured = @Feat, IsTrending = @Trend, IsNewArrival = @NewArr, UpdatedAtUtc = SYSUTCDATETIME()
            WHERE ProductId = @Pid;", conn);
        cmd.Parameters.AddWithValue("@Feat", request.IsFeatured);
        cmd.Parameters.AddWithValue("@Trend", request.IsTrending);
        cmd.Parameters.AddWithValue("@NewArr", request.IsNewArrival);
        cmd.Parameters.AddWithValue("@Pid", productId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminCmsSectionDto> GetCmsSections()
    {
        var list = new List<AdminCmsSectionDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT SectionId, SectionKey, Title, Subtitle, SectionType, DisplayOrder, IsEnabled FROM fit.CmsSection ORDER BY DisplayOrder ASC, SectionId ASC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminCmsSectionDto
            {
                SectionId = r.GetInt32(0),
                SectionKey = r.GetString(1),
                Title = r.GetString(2),
                Subtitle = r.IsDBNull(3) ? null : r.GetString(3),
                SectionType = r.GetString(4),
                DisplayOrder = r.GetInt32(5),
                IsEnabled = r.GetBoolean(6)
            });
        }
        return list;
    }

    public int UpsertCmsSection(AdminCmsSectionDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.SectionId > 0)
        {
            using var cmd = new SqlCommand("UPDATE fit.CmsSection SET SectionKey=@Key, Title=@Title, Subtitle=@Sub, SectionType=@Type, DisplayOrder=@Ord, IsEnabled=@En, UpdatedAtUtc=SYSUTCDATETIME() WHERE SectionId=@Id;", conn);
            cmd.Parameters.AddWithValue("@Id", request.SectionId);
            cmd.Parameters.AddWithValue("@Key", request.SectionKey);
            cmd.Parameters.AddWithValue("@Title", request.Title);
            cmd.Parameters.AddWithValue("@Sub", (object?)request.Subtitle ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Type", request.SectionType);
            cmd.Parameters.AddWithValue("@Ord", request.DisplayOrder);
            cmd.Parameters.AddWithValue("@En", request.IsEnabled);
            cmd.ExecuteNonQuery();
            return request.SectionId;
        }
        using (var cmd = new SqlCommand("INSERT INTO fit.CmsSection (SectionKey, Title, Subtitle, SectionType, DisplayOrder, IsEnabled) VALUES (@Key, @Title, @Sub, @Type, @Ord, @En); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            cmd.Parameters.AddWithValue("@Key", string.IsNullOrWhiteSpace(request.SectionKey) ? request.Title.ToLowerInvariant().Replace(' ', '-') : request.SectionKey);
            cmd.Parameters.AddWithValue("@Title", request.Title);
            cmd.Parameters.AddWithValue("@Sub", (object?)request.Subtitle ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Type", request.SectionType);
            cmd.Parameters.AddWithValue("@Ord", request.DisplayOrder);
            cmd.Parameters.AddWithValue("@En", request.IsEnabled);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public bool DeleteCmsSection(int id)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM fit.CmsSection WHERE SectionId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminCmsBannerDto> GetCmsBanners()
    {
        var list = new List<AdminCmsBannerDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT BannerId, Title, Subtitle, DesktopImageUrl, MobileImageUrl, CtaText, TargetUrl, DisplayOrder, IsActive FROM fit.CmsBanner ORDER BY DisplayOrder ASC, BannerId DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminCmsBannerDto
            {
                BannerId = r.GetInt32(0),
                Title = r.GetString(1),
                Subtitle = r.IsDBNull(2) ? null : r.GetString(2),
                DesktopImageUrl = r.GetString(3),
                MobileImageUrl = r.IsDBNull(4) ? null : r.GetString(4),
                CtaText = r.IsDBNull(5) ? null : r.GetString(5),
                TargetUrl = r.IsDBNull(6) ? null : r.GetString(6),
                DisplayOrder = r.GetInt32(7),
                IsActive = r.GetBoolean(8)
            });
        }
        return list;
    }

    public int UpsertCmsBanner(AdminCmsBannerDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.BannerId > 0)
        {
            using var cmd = new SqlCommand("UPDATE fit.CmsBanner SET Title=@Title, Subtitle=@Sub, DesktopImageUrl=@Desk, MobileImageUrl=@Mob, CtaText=@Cta, TargetUrl=@Url, DisplayOrder=@Ord, IsActive=@Act WHERE BannerId=@Id;", conn);
            cmd.Parameters.AddWithValue("@Id", request.BannerId);
            cmd.Parameters.AddWithValue("@Title", request.Title);
            cmd.Parameters.AddWithValue("@Sub", (object?)request.Subtitle ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Desk", request.DesktopImageUrl);
            cmd.Parameters.AddWithValue("@Mob", (object?)request.MobileImageUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Cta", (object?)request.CtaText ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Url", (object?)request.TargetUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ord", request.DisplayOrder);
            cmd.Parameters.AddWithValue("@Act", request.IsActive);
            cmd.ExecuteNonQuery();
            return request.BannerId;
        }
        using (var cmd = new SqlCommand("INSERT INTO fit.CmsBanner (Title, Subtitle, DesktopImageUrl, MobileImageUrl, CtaText, TargetUrl, DisplayOrder, IsActive) VALUES (@Title, @Sub, @Desk, @Mob, @Cta, @Url, @Ord, @Act); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            cmd.Parameters.AddWithValue("@Title", request.Title);
            cmd.Parameters.AddWithValue("@Sub", (object?)request.Subtitle ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Desk", request.DesktopImageUrl);
            cmd.Parameters.AddWithValue("@Mob", (object?)request.MobileImageUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Cta", (object?)request.CtaText ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Url", (object?)request.TargetUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ord", request.DisplayOrder);
            cmd.Parameters.AddWithValue("@Act", request.IsActive);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public bool DeleteCmsBanner(int id)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM fit.CmsBanner WHERE BannerId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminCmsPageDto> GetCmsPages()
    {
        var list = new List<AdminCmsPageDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT PageId, Slug, Title, ContentHtml, SeoTitle, SeoDescription, IsPublished FROM fit.CmsPage ORDER BY PageId ASC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminCmsPageDto
            {
                PageId = r.GetInt32(0),
                Slug = r.GetString(1),
                Title = r.GetString(2),
                ContentHtml = r.GetString(3),
                SeoTitle = r.IsDBNull(4) ? null : r.GetString(4),
                SeoDescription = r.IsDBNull(5) ? null : r.GetString(5),
                IsPublished = r.GetBoolean(6)
            });
        }
        return list;
    }

    public int UpsertCmsPage(AdminCmsPageDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.PageId > 0)
        {
            using var cmd = new SqlCommand("UPDATE fit.CmsPage SET Slug=@Slug, Title=@Title, ContentHtml=@Html, SeoTitle=@SeoT, SeoDescription=@SeoD, IsPublished=@Pub, UpdatedAtUtc=SYSUTCDATETIME() WHERE PageId=@Id;", conn);
            cmd.Parameters.AddWithValue("@Id", request.PageId);
            cmd.Parameters.AddWithValue("@Slug", request.Slug.Trim().ToLowerInvariant());
            cmd.Parameters.AddWithValue("@Title", request.Title);
            cmd.Parameters.AddWithValue("@Html", request.ContentHtml);
            cmd.Parameters.AddWithValue("@SeoT", (object?)request.SeoTitle ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SeoD", (object?)request.SeoDescription ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Pub", request.IsPublished);
            cmd.ExecuteNonQuery();
            return request.PageId;
        }
        using (var cmd = new SqlCommand("INSERT INTO fit.CmsPage (Slug, Title, ContentHtml, SeoTitle, SeoDescription, IsPublished) VALUES (@Slug, @Title, @Html, @SeoT, @SeoD, @Pub); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            cmd.Parameters.AddWithValue("@Slug", request.Slug.Trim().ToLowerInvariant());
            cmd.Parameters.AddWithValue("@Title", request.Title);
            cmd.Parameters.AddWithValue("@Html", request.ContentHtml);
            cmd.Parameters.AddWithValue("@SeoT", (object?)request.SeoTitle ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SeoD", (object?)request.SeoDescription ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Pub", request.IsPublished);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public bool DeleteCmsPage(int id)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.CmsPage SET IsPublished = 0 WHERE PageId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<AdminCmsMenuDto> GetCmsMenus()
    {
        var list = new List<AdminCmsMenuDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT MenuId, Location, Label, Url, DisplayOrder, IsActive FROM fit.CmsMenu ORDER BY Location ASC, DisplayOrder ASC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminCmsMenuDto
            {
                MenuId = r.GetInt32(0),
                Location = r.GetString(1),
                Label = r.GetString(2),
                Url = r.GetString(3),
                DisplayOrder = r.GetInt32(4),
                IsActive = r.GetBoolean(5)
            });
        }
        return list;
    }

    public int UpsertCmsMenu(AdminCmsMenuDto request)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        if (request.MenuId > 0)
        {
            using var cmd = new SqlCommand("UPDATE fit.CmsMenu SET Location=@Loc, Label=@Lbl, Url=@Url, DisplayOrder=@Ord, IsActive=@Act WHERE MenuId=@Id;", conn);
            cmd.Parameters.AddWithValue("@Id", request.MenuId);
            cmd.Parameters.AddWithValue("@Loc", request.Location);
            cmd.Parameters.AddWithValue("@Lbl", request.Label);
            cmd.Parameters.AddWithValue("@Url", request.Url);
            cmd.Parameters.AddWithValue("@Ord", request.DisplayOrder);
            cmd.Parameters.AddWithValue("@Act", request.IsActive);
            cmd.ExecuteNonQuery();
            return request.MenuId;
        }
        using (var cmd = new SqlCommand("INSERT INTO fit.CmsMenu (Location, Label, Url, DisplayOrder, IsActive) VALUES (@Loc, @Lbl, @Url, @Ord, @Act); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            cmd.Parameters.AddWithValue("@Loc", request.Location);
            cmd.Parameters.AddWithValue("@Lbl", request.Label);
            cmd.Parameters.AddWithValue("@Url", request.Url);
            cmd.Parameters.AddWithValue("@Ord", request.DisplayOrder);
            cmd.Parameters.AddWithValue("@Act", request.IsActive);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public bool DeleteCmsMenu(int id)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM fit.CmsMenu WHERE MenuId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}
