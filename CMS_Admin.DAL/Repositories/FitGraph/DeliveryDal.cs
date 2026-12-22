using System.Data;
using CMS_Admin.Models.FitGraph;
using Microsoft.Data.SqlClient;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public class DeliveryDal : IDeliveryDal
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DeliveryDal(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<CustomerAddressDto> GetCustomerAddresses(long customerId)
    {
        var list = new List<CustomerAddressDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT AddressId, CustomerId, AddressType, Country, State, City, Area, Street, BuildingName,
                   FlatNumber, Landmark, Pincode, Latitude, Longitude, ContactName, MobileNumber,
                   AlternateMobileNumber, CompleteAddress, IsDefault, IsActive
            FROM fit.CustomerAddress
            WHERE CustomerId = @CustomerId AND IsActive = 1
            ORDER BY IsDefault DESC, UpdatedAtUtc DESC, AddressId DESC;", conn);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapAddress(r));
        return list;
    }

    public CustomerAddressDto? GetAddressById(long addressId, long? customerId = null)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT AddressId, CustomerId, AddressType, Country, State, City, Area, Street, BuildingName,
                   FlatNumber, Landmark, Pincode, Latitude, Longitude, ContactName, MobileNumber,
                   AlternateMobileNumber, CompleteAddress, IsDefault, IsActive
            FROM fit.CustomerAddress
            WHERE AddressId = @AddressId AND IsActive = 1
              AND (@CustomerId IS NULL OR CustomerId = @CustomerId);", conn);
        cmd.Parameters.AddWithValue("@AddressId", addressId);
        cmd.Parameters.AddWithValue("@CustomerId", (object?)customerId ?? DBNull.Value);
        conn.Open();
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapAddress(r) : null;
    }

    public long SaveCustomerAddress(long customerId, SaveCustomerAddressRequest req)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            if (req.IsDefault)
            {
                using var clearCmd = new SqlCommand("UPDATE fit.CustomerAddress SET IsDefault = 0 WHERE CustomerId = @CustomerId;", conn, tx);
                clearCmd.Parameters.AddWithValue("@CustomerId", customerId);
                clearCmd.ExecuteNonQuery();
            }

            var complete = string.IsNullOrWhiteSpace(req.CompleteAddress)
                ? BuildCompleteAddress(req)
                : req.CompleteAddress.Trim();

            using var cmd = new SqlCommand(@"
                INSERT INTO fit.CustomerAddress
                (CustomerId, AddressType, Country, State, City, Area, Street, BuildingName, FlatNumber, Landmark,
                 Pincode, Latitude, Longitude, ContactName, MobileNumber, AlternateMobileNumber, CompleteAddress, IsDefault, IsActive)
                VALUES
                (@CustomerId, @AddressType, @Country, @State, @City, @Area, @Street, @BuildingName, @FlatNumber, @Landmark,
                 @Pincode, @Latitude, @Longitude, @ContactName, @MobileNumber, @AlternateMobileNumber, @CompleteAddress, @IsDefault, 1);
                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", conn, tx);

            BindAddressParams(cmd, req, complete);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);
            var id = Convert.ToInt64(cmd.ExecuteScalar());
            tx.Commit();
            return id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public bool UpdateCustomerAddress(long addressId, long customerId, SaveCustomerAddressRequest req)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            if (req.IsDefault)
            {
                using var clearCmd = new SqlCommand("UPDATE fit.CustomerAddress SET IsDefault = 0 WHERE CustomerId = @CustomerId;", conn, tx);
                clearCmd.Parameters.AddWithValue("@CustomerId", customerId);
                clearCmd.ExecuteNonQuery();
            }

            var complete = string.IsNullOrWhiteSpace(req.CompleteAddress)
                ? BuildCompleteAddress(req)
                : req.CompleteAddress.Trim();

            using var cmd = new SqlCommand(@"
                UPDATE fit.CustomerAddress
                SET AddressType = @AddressType, Country = @Country, State = @State, City = @City, Area = @Area,
                    Street = @Street, BuildingName = @BuildingName, FlatNumber = @FlatNumber, Landmark = @Landmark,
                    Pincode = @Pincode, Latitude = @Latitude, Longitude = @Longitude, ContactName = @ContactName,
                    MobileNumber = @MobileNumber, AlternateMobileNumber = @AlternateMobileNumber,
                    CompleteAddress = @CompleteAddress, IsDefault = @IsDefault, UpdatedAtUtc = SYSUTCDATETIME()
                WHERE AddressId = @AddressId AND CustomerId = @CustomerId AND IsActive = 1;", conn, tx);

            cmd.Parameters.AddWithValue("@AddressId", addressId);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);
            BindAddressParams(cmd, req, complete);
            var rows = cmd.ExecuteNonQuery();
            tx.Commit();
            return rows > 0;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public bool DeleteCustomerAddress(long addressId, long customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.CustomerAddress SET IsActive = 0, IsDefault = 0, UpdatedAtUtc = SYSUTCDATETIME() WHERE AddressId = @AddressId AND CustomerId = @CustomerId;", conn);
        cmd.Parameters.AddWithValue("@AddressId", addressId);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool SetDefaultAddress(long addressId, long customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using var clearCmd = new SqlCommand("UPDATE fit.CustomerAddress SET IsDefault = 0 WHERE CustomerId = @CustomerId;", conn, tx);
            clearCmd.Parameters.AddWithValue("@CustomerId", customerId);
            clearCmd.ExecuteNonQuery();

            using var setCmd = new SqlCommand("UPDATE fit.CustomerAddress SET IsDefault = 1, UpdatedAtUtc = SYSUTCDATETIME() WHERE AddressId = @AddressId AND CustomerId = @CustomerId AND IsActive = 1;", conn, tx);
            setCmd.Parameters.AddWithValue("@AddressId", addressId);
            setCmd.Parameters.AddWithValue("@CustomerId", customerId);
            var rows = setCmd.ExecuteNonQuery();
            tx.Commit();
            return rows > 0;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<StoreDto> GetActiveStores()
    {
        var list = new List<StoreDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT StoreId, StoreCode, StoreName, AddressLine, City, State, Country, Pincode,
                   Latitude, Longitude, CONVERT(VARCHAR(5), OpeningTime, 108) AS OpeningTime,
                   CONVERT(VARCHAR(5), ClosingTime, 108) AS ClosingTime, IsExpressEnabled, IsActive
            FROM fit.Store
            WHERE IsActive = 1
            ORDER BY StoreId;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapStore(r));
        return list;
    }

    public StoreDto? GetStoreById(long storeId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT StoreId, StoreCode, StoreName, AddressLine, City, State, Country, Pincode,
                   Latitude, Longitude, CONVERT(VARCHAR(5), OpeningTime, 108) AS OpeningTime,
                   CONVERT(VARCHAR(5), ClosingTime, 108) AS ClosingTime, IsExpressEnabled, IsActive
            FROM fit.Store WHERE StoreId = @StoreId;", conn);
        cmd.Parameters.AddWithValue("@StoreId", storeId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapStore(r) : null;
    }

    public List<DeliveryConfigurationDto> GetDeliveryConfigurations()
    {
        var list = new List<DeliveryConfigurationDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT dc.ConfigurationId, dc.StoreId, s.StoreName, dc.IsExpressDeliveryEnabled,
                   dc.MaximumDeliveryTimeMinutes, dc.DeliveryRadiusKm, dc.StandardDeliveryCharges,
                   dc.ExpressDeliveryCharges, dc.MinimumOrderValue, dc.PreparationTimeMinutes,
                   dc.PickingPackingTimeMinutes, dc.RequireAvailablePartner, dc.StandardEstimatedHours, dc.IsActive
            FROM fit.DeliveryConfiguration dc
            INNER JOIN fit.Store s ON dc.StoreId = s.StoreId
            WHERE dc.IsActive = 1;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapConfig(r));
        return list;
    }

    public DeliveryConfigurationDto? GetDeliveryConfigurationByStore(long storeId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 1 dc.ConfigurationId, dc.StoreId, s.StoreName, dc.IsExpressDeliveryEnabled,
                   dc.MaximumDeliveryTimeMinutes, dc.DeliveryRadiusKm, dc.StandardDeliveryCharges,
                   dc.ExpressDeliveryCharges, dc.MinimumOrderValue, dc.PreparationTimeMinutes,
                   dc.PickingPackingTimeMinutes, dc.RequireAvailablePartner, dc.StandardEstimatedHours, dc.IsActive
            FROM fit.DeliveryConfiguration dc
            INNER JOIN fit.Store s ON dc.StoreId = s.StoreId
            WHERE dc.StoreId = @StoreId AND dc.IsActive = 1;", conn);
        cmd.Parameters.AddWithValue("@StoreId", storeId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapConfig(r) : null;
    }

    public bool UpdateDeliveryConfiguration(UpdateDeliveryConfigurationRequest req)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using var storeCmd = new SqlCommand(@"
                UPDATE fit.Store
                SET IsExpressEnabled = @StoreExpressEnabled,
                    OpeningTime = TRY_CAST(@OpeningTime AS TIME(0)),
                    ClosingTime = TRY_CAST(@ClosingTime AS TIME(0)),
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHERE StoreId = @StoreId;", conn, tx);
            storeCmd.Parameters.AddWithValue("@StoreId", req.StoreId);
            storeCmd.Parameters.AddWithValue("@StoreExpressEnabled", req.StoreExpressEnabled);
            storeCmd.Parameters.AddWithValue("@OpeningTime", req.OpeningTime);
            storeCmd.Parameters.AddWithValue("@ClosingTime", req.ClosingTime);
            storeCmd.ExecuteNonQuery();

            using var cfgCmd = new SqlCommand(@"
                UPDATE fit.DeliveryConfiguration
                SET IsExpressDeliveryEnabled = @IsExpressDeliveryEnabled,
                    MaximumDeliveryTimeMinutes = @MaximumDeliveryTimeMinutes,
                    DeliveryRadiusKm = @DeliveryRadiusKm,
                    StandardDeliveryCharges = @StandardDeliveryCharges,
                    ExpressDeliveryCharges = @ExpressDeliveryCharges,
                    MinimumOrderValue = @MinimumOrderValue,
                    PreparationTimeMinutes = @PreparationTimeMinutes,
                    PickingPackingTimeMinutes = @PickingPackingTimeMinutes,
                    RequireAvailablePartner = @RequireAvailablePartner,
                    StandardEstimatedHours = @StandardEstimatedHours,
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHERE StoreId = @StoreId AND IsActive = 1;", conn, tx);

            cfgCmd.Parameters.AddWithValue("@StoreId", req.StoreId);
            cfgCmd.Parameters.AddWithValue("@IsExpressDeliveryEnabled", req.IsExpressDeliveryEnabled);
            cfgCmd.Parameters.AddWithValue("@MaximumDeliveryTimeMinutes", req.MaximumDeliveryTimeMinutes);
            cfgCmd.Parameters.AddWithValue("@DeliveryRadiusKm", req.DeliveryRadiusKm);
            cfgCmd.Parameters.AddWithValue("@StandardDeliveryCharges", req.StandardDeliveryCharges);
            cfgCmd.Parameters.AddWithValue("@ExpressDeliveryCharges", req.ExpressDeliveryCharges);
            cfgCmd.Parameters.AddWithValue("@MinimumOrderValue", req.MinimumOrderValue);
            cfgCmd.Parameters.AddWithValue("@PreparationTimeMinutes", req.PreparationTimeMinutes);
            cfgCmd.Parameters.AddWithValue("@PickingPackingTimeMinutes", req.PickingPackingTimeMinutes);
            cfgCmd.Parameters.AddWithValue("@RequireAvailablePartner", req.RequireAvailablePartner);
            cfgCmd.Parameters.AddWithValue("@StandardEstimatedHours", req.StandardEstimatedHours);
            var rows = cfgCmd.ExecuteNonQuery();
            tx.Commit();
            return rows > 0;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public bool IsProductExpressEligible(long productId, long storeId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 1 IsExpressEligible
            FROM fit.ProductExpressEligibility
            WHERE ProductId = @ProductId AND (StoreId = @StoreId OR StoreId IS NULL)
            ORDER BY CASE WHEN StoreId = @StoreId THEN 0 ELSE 1 END;", conn);
        cmd.Parameters.AddWithValue("@ProductId", productId);
        cmd.Parameters.AddWithValue("@StoreId", storeId);
        conn.Open();
        var obj = cmd.ExecuteScalar();
        return obj == null || obj == DBNull.Value || Convert.ToBoolean(obj);
    }

    public int GetProductStock(long productId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT ISNULL(StockQuantity, 0) FROM fit.Product WHERE ProductId = @ProductId AND IsActive = 1;", conn);
        cmd.Parameters.AddWithValue("@ProductId", productId);
        conn.Open();
        var obj = cmd.ExecuteScalar();
        return obj == null || obj == DBNull.Value ? 0 : Convert.ToInt32(obj);
    }

    public List<DeliveryProviderConfigDto> GetProviderConfigurations()
    {
        var list = new List<DeliveryProviderConfigDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("SELECT ProviderConfigId, Category, ProviderName, BaseUrl, ModelOrProfile, IsEnabled FROM fit.DeliveryProviderConfiguration WHERE IsEnabled = 1;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new DeliveryProviderConfigDto
            {
                ProviderConfigId = r.GetInt32(0),
                Category = r.GetString(1),
                ProviderName = r.GetString(2),
                BaseUrl = r.GetString(3),
                ModelOrProfile = r.IsDBNull(4) ? null : r.GetString(4),
                IsEnabled = r.GetBoolean(5)
            });
        }
        return list;
    }

    public List<DeliveryPartnerDto> GetDeliveryPartners(bool includeSimulated = false)
    {
        var list = new List<DeliveryPartnerDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT DeliveryPartnerId, StoreId, Name, MobileNumber, VehicleType, VehicleNumber,
                   AvailabilityStatus, CurrentLatitude, CurrentLongitude, LastLocationUtc, IsSimulated, IsActive
            FROM fit.DeliveryPartner
            WHERE IsActive = 1 AND (@IncludeSim = 1 OR IsSimulated = 0)
            ORDER BY IsSimulated, DeliveryPartnerId;", conn);
        cmd.Parameters.AddWithValue("@IncludeSim", includeSimulated ? 1 : 0);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapPartner(r));
        return list;
    }

    public DeliveryPartnerDto? GetPartnerById(long partnerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT DeliveryPartnerId, StoreId, Name, MobileNumber, VehicleType, VehicleNumber,
                   AvailabilityStatus, CurrentLatitude, CurrentLongitude, LastLocationUtc, IsSimulated, IsActive
            FROM fit.DeliveryPartner WHERE DeliveryPartnerId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", partnerId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapPartner(r) : null;
    }

    public DeliveryPartnerDto? GetPartnerByMobile(string mobileNumber)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 1 DeliveryPartnerId, StoreId, Name, MobileNumber, VehicleType, VehicleNumber,
                   AvailabilityStatus, CurrentLatitude, CurrentLongitude, LastLocationUtc, IsSimulated, IsActive
            FROM fit.DeliveryPartner WHERE MobileNumber = @Mobile AND IsActive = 1;", conn);
        cmd.Parameters.AddWithValue("@Mobile", mobileNumber.Trim());
        conn.Open();
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapPartner(r) : null;
    }

    public long CreateDeliveryPartner(CreateDeliveryPartnerRequest req, bool isSimulated = false)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            INSERT INTO fit.DeliveryPartner (StoreId, Name, MobileNumber, VehicleType, VehicleNumber, AvailabilityStatus, IsSimulated, IsActive)
            VALUES (@StoreId, @Name, @MobileNumber, @VehicleType, @VehicleNumber, 'Available', @IsSimulated, 1);
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", conn);
        cmd.Parameters.AddWithValue("@StoreId", (object?)req.StoreId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Name", req.Name.Trim());
        cmd.Parameters.AddWithValue("@MobileNumber", req.MobileNumber.Trim());
        cmd.Parameters.AddWithValue("@VehicleType", req.VehicleType.Trim());
        cmd.Parameters.AddWithValue("@VehicleNumber", (object?)req.VehicleNumber?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@IsSimulated", isSimulated);
        conn.Open();
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public long EnsureSimulatedPartner(long? storeId)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var check = new SqlCommand("SELECT TOP 1 DeliveryPartnerId FROM fit.DeliveryPartner WHERE IsSimulated = 1 AND IsActive = 1;", conn);
        var existing = check.ExecuteScalar();
        if (existing != null && existing != DBNull.Value) return Convert.ToInt64(existing);

        using var insert = new SqlCommand(@"
            INSERT INTO fit.DeliveryPartner (StoreId, Name, MobileNumber, VehicleType, VehicleNumber, AvailabilityStatus, IsSimulated, IsActive)
            VALUES (@StoreId, 'DEMO Partner (Sim-01)', '9000000000', 'EV Scooter (Demo)', 'DEMO-01', 'Available', 1, 1);
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", conn);
        insert.Parameters.AddWithValue("@StoreId", (object?)storeId ?? DBNull.Value);
        return Convert.ToInt64(insert.ExecuteScalar());
    }

    public bool UpdatePartnerAvailability(long partnerId, string status)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("UPDATE fit.DeliveryPartner SET AvailabilityStatus = @Status WHERE DeliveryPartnerId = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", partnerId);
        cmd.Parameters.AddWithValue("@Status", status);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public int CountAvailablePartners(long? storeId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT COUNT(1) FROM fit.DeliveryPartner
            WHERE IsActive = 1 AND IsSimulated = 0 AND AvailabilityStatus = 'Available'
              AND (@StoreId IS NULL OR StoreId IS NULL OR StoreId = @StoreId);", conn);
        cmd.Parameters.AddWithValue("@StoreId", (object?)storeId ?? DBNull.Value);
        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public bool AssignDeliveryPartner(long orderId, long partnerId, bool isSimulated = false)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using var assignCmd = new SqlCommand(@"
                INSERT INTO fit.DeliveryAssignment (OrderId, DeliveryPartnerId, DeliveryStatus, IsSimulated)
                VALUES (@OrderId, @PartnerId, 'Delivery Partner Assigned', @IsSimulated);", conn, tx);
            assignCmd.Parameters.AddWithValue("@OrderId", orderId);
            assignCmd.Parameters.AddWithValue("@PartnerId", partnerId);
            assignCmd.Parameters.AddWithValue("@IsSimulated", isSimulated);
            assignCmd.ExecuteNonQuery();

            using var orderCmd = new SqlCommand(@"
                UPDATE fit.[Order]
                SET DeliveryPartnerId = @PartnerId,
                    DeliveryStatus = 'Delivery Partner Assigned',
                    IsDemoDelivery = CASE WHEN @IsSimulated = 1 THEN 1 ELSE IsDemoDelivery END,
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHERE OrderId = @OrderId;", conn, tx);
            orderCmd.Parameters.AddWithValue("@OrderId", orderId);
            orderCmd.Parameters.AddWithValue("@PartnerId", partnerId);
            orderCmd.Parameters.AddWithValue("@IsSimulated", isSimulated);
            orderCmd.ExecuteNonQuery();

            using var histCmd = new SqlCommand(@"
                INSERT INTO fit.DeliveryStatusHistory (OrderId, DeliveryStatus, Remarks, UpdatedBy, IsSimulated)
                VALUES (@OrderId, 'Delivery Partner Assigned', @Remarks, @UpdatedBy, @IsSimulated);", conn, tx);
            histCmd.Parameters.AddWithValue("@OrderId", orderId);
            histCmd.Parameters.AddWithValue("@Remarks", isSimulated ? "Simulated partner assigned (DEMO)" : "Delivery partner assigned");
            histCmd.Parameters.AddWithValue("@UpdatedBy", isSimulated ? "DemoSimulator" : "Admin");
            histCmd.Parameters.AddWithValue("@IsSimulated", isSimulated);
            histCmd.ExecuteNonQuery();

            tx.Commit();
            return true;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void AttachDeliveryToOrder(long orderId, long? addressId, long? storeId, string deliveryType, decimal deliveryCharges, int? estimatedMinutes, bool isDemo = false)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        var arrival = estimatedMinutes.HasValue ? DateTime.UtcNow.AddMinutes(estimatedMinutes.Value) : (DateTime?)null;
        using var cmd = new SqlCommand(@"
            UPDATE fit.[Order]
            SET AddressId = @AddressId,
                StoreId = @StoreId,
                DeliveryType = @DeliveryType,
                DeliveryCharges = @DeliveryCharges,
                EstimatedDeliveryMinutes = @EstimatedMinutes,
                EstimatedArrivalUtc = @EstimatedArrivalUtc,
                DeliveryStatus = 'Order Placed',
                IsDemoDelivery = @IsDemo,
                UpdatedAtUtc = SYSUTCDATETIME()
            WHERE OrderId = @OrderId;", conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        cmd.Parameters.AddWithValue("@AddressId", (object?)addressId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@StoreId", (object?)storeId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DeliveryType", deliveryType);
        cmd.Parameters.AddWithValue("@DeliveryCharges", deliveryCharges);
        cmd.Parameters.AddWithValue("@EstimatedMinutes", (object?)estimatedMinutes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@EstimatedArrivalUtc", (object?)arrival ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@IsDemo", isDemo);
        cmd.ExecuteNonQuery();

        using var hist = new SqlCommand(@"
            INSERT INTO fit.DeliveryStatusHistory (OrderId, DeliveryStatus, Remarks, UpdatedBy, IsSimulated)
            VALUES (@OrderId, 'Order Placed', 'Order placed for ' + @DeliveryType + ' delivery', 'Customer', @IsDemo);", conn);
        hist.Parameters.AddWithValue("@OrderId", orderId);
        hist.Parameters.AddWithValue("@DeliveryType", deliveryType);
        hist.Parameters.AddWithValue("@IsDemo", isDemo);
        hist.ExecuteNonQuery();
    }

    public List<PartnerAssignedOrderDto> GetAssignedOrdersForPartner(long partnerId)
    {
        var list = new List<PartnerAssignedOrderDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT da.AssignmentId, o.OrderId, o.OrderNumber, o.DeliveryType, o.DeliveryStatus, o.TotalAmount,
                   c.FullName, ISNULL(ca.MobileNumber, ISNULL(c.MobileNumber, '')),
                   ISNULL(ca.CompleteAddress, ISNULL(o.ShippingAddressJson, '')),
                   ISNULL(ca.Latitude, 17.4483), ISNULL(ca.Longitude, 78.3915),
                   ISNULL(s.Latitude, 17.4483), ISNULL(s.Longitude, 78.3915),
                   ISNULL(s.StoreName, 'FitGraph Hub'), da.AssignedDate
            FROM fit.DeliveryAssignment da
            INNER JOIN fit.[Order] o ON da.OrderId = o.OrderId
            INNER JOIN fit.Customer c ON o.CustomerId = c.CustomerId
            LEFT JOIN fit.CustomerAddress ca ON o.AddressId = ca.AddressId
            LEFT JOIN fit.Store s ON o.StoreId = s.StoreId
            WHERE da.DeliveryPartnerId = @PartnerId
              AND o.DeliveryStatus NOT IN ('Delivered', 'Cancelled', 'Returned')
            ORDER BY da.AssignedDate DESC;", conn);
        cmd.Parameters.AddWithValue("@PartnerId", partnerId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new PartnerAssignedOrderDto
            {
                AssignmentId = r.GetInt64(0),
                OrderId = r.GetInt64(1),
                OrderNumber = r.GetString(2),
                DeliveryType = r.GetString(3),
                DeliveryStatus = r.GetString(4),
                TotalAmount = r.GetDecimal(5),
                CustomerName = r.GetString(6),
                CustomerMobile = r.GetString(7),
                DeliveryAddressText = r.GetString(8),
                CustomerLat = r.GetDecimal(9),
                CustomerLng = r.GetDecimal(10),
                StoreLat = r.GetDecimal(11),
                StoreLng = r.GetDecimal(12),
                StoreName = r.GetString(13),
                AssignedDate = r.GetDateTime(14)
            });
        }
        return list;
    }

    public bool UpdateOrderDeliveryStatus(long orderId, string status, string? remarks, string updatedBy, bool isSimulated = false, long? partnerId = null)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using var orderCmd = new SqlCommand(@"
                UPDATE fit.[Order]
                SET DeliveryStatus = @Status,
                    OrderStatus = CASE WHEN @Status = 'Delivered' THEN 'Completed'
                                       WHEN @Status = 'Cancelled' THEN 'Cancelled'
                                       ELSE OrderStatus END,
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHERE OrderId = @OrderId;", conn, tx);
            orderCmd.Parameters.AddWithValue("@OrderId", orderId);
            orderCmd.Parameters.AddWithValue("@Status", status);
            var rows = orderCmd.ExecuteNonQuery();
            if (rows == 0) { tx.Rollback(); return false; }

            if (partnerId.HasValue)
            {
                using var assignCmd = new SqlCommand(@"
                    UPDATE fit.DeliveryAssignment
                    SET DeliveryStatus = @Status,
                        AcceptedDate = CASE WHEN @Status = 'Order Accepted' AND AcceptedDate IS NULL THEN SYSUTCDATETIME() ELSE AcceptedDate END,
                        PickupDate = CASE WHEN @Status = 'Picked Up' AND PickupDate IS NULL THEN SYSUTCDATETIME() ELSE PickupDate END,
                        DeliveryDate = CASE WHEN @Status = 'Delivered' THEN SYSUTCDATETIME() ELSE DeliveryDate END
                    WHERE OrderId = @OrderId AND DeliveryPartnerId = @PartnerId;", conn, tx);
                assignCmd.Parameters.AddWithValue("@OrderId", orderId);
                assignCmd.Parameters.AddWithValue("@PartnerId", partnerId.Value);
                assignCmd.Parameters.AddWithValue("@Status", status);
                assignCmd.ExecuteNonQuery();
            }

            using var histCmd = new SqlCommand(@"
                INSERT INTO fit.DeliveryStatusHistory (OrderId, DeliveryStatus, Remarks, UpdatedBy, IsSimulated)
                VALUES (@OrderId, @Status, @Remarks, @UpdatedBy, @IsSimulated);", conn, tx);
            histCmd.Parameters.AddWithValue("@OrderId", orderId);
            histCmd.Parameters.AddWithValue("@Status", status);
            histCmd.Parameters.AddWithValue("@Remarks", (object?)remarks ?? DBNull.Value);
            histCmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);
            histCmd.Parameters.AddWithValue("@IsSimulated", isSimulated);
            histCmd.ExecuteNonQuery();

            tx.Commit();
            return true;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void RecordDeliveryLocation(long orderId, long partnerId, decimal lat, decimal lng, decimal? speedKmh, decimal? heading, bool isSimulated = false)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand(@"
            INSERT INTO fit.DeliveryTracking (OrderId, DeliveryPartnerId, Latitude, Longitude, SpeedKmh, Heading, IsSimulated)
            VALUES (@OrderId, @PartnerId, @Lat, @Lng, @Speed, @Heading, @IsSimulated);
            UPDATE fit.DeliveryPartner
            SET CurrentLatitude = @Lat, CurrentLongitude = @Lng, LastLocationUtc = SYSUTCDATETIME()
            WHERE DeliveryPartnerId = @PartnerId;", conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        cmd.Parameters.AddWithValue("@PartnerId", partnerId);
        cmd.Parameters.AddWithValue("@Lat", lat);
        cmd.Parameters.AddWithValue("@Lng", lng);
        cmd.Parameters.AddWithValue("@Speed", (object?)speedKmh ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Heading", (object?)heading ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@IsSimulated", isSimulated);
        cmd.ExecuteNonQuery();
    }

    public LiveLocationDto? GetLatestLocation(long orderId, bool? isSimulated = null)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 1 OrderId, Latitude, Longitude, SpeedKmh, Heading, RecordedDate, IsSimulated
            FROM fit.DeliveryTracking
            WHERE OrderId = @OrderId AND (@IsSim IS NULL OR IsSimulated = @IsSim)
            ORDER BY RecordedDate DESC, TrackingId DESC;", conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        cmd.Parameters.AddWithValue("@IsSim", (object?)isSimulated ?? DBNull.Value);
        conn.Open();
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new LiveLocationDto
        {
            OrderId = r.GetInt64(0),
            Latitude = r.GetDecimal(1),
            Longitude = r.GetDecimal(2),
            SpeedKmh = r.IsDBNull(3) ? null : r.GetDecimal(3),
            Heading = r.IsDBNull(4) ? null : r.GetDecimal(4),
            RecordedDate = r.GetDateTime(5),
            IsSimulated = r.GetBoolean(6)
        };
    }

    public List<DeliveryStatusHistoryDto> GetDeliveryStatusHistory(long orderId)
    {
        var list = new List<DeliveryStatusHistoryDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT HistoryId, OrderId, DeliveryStatus, Remarks, UpdatedBy, IsSimulated, CreatedDate
            FROM fit.DeliveryStatusHistory
            WHERE OrderId = @OrderId
            ORDER BY CreatedDate ASC, HistoryId ASC;", conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new DeliveryStatusHistoryDto
            {
                HistoryId = r.GetInt64(0),
                OrderId = r.GetInt64(1),
                DeliveryStatus = r.GetString(2),
                Remarks = r.IsDBNull(3) ? null : r.GetString(3),
                UpdatedBy = r.GetString(4),
                IsSimulated = r.GetBoolean(5),
                CreatedDate = r.GetDateTime(6)
            });
        }
        return list;
    }

    public OrderTrackingDetailsDto? GetOrderTrackingDetails(long orderId, long? customerId = null)
    {
        OrderTrackingDetailsDto? dto = null;
        long? addressId = null;
        long? storeId = null;
        long? partnerId = null;

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        using (var cmd = new SqlCommand(@"
            SELECT o.OrderId, o.OrderNumber, o.CreatedAtUtc, o.PaymentStatus, o.OrderStatus,
                   o.DeliveryType, o.DeliveryStatus, o.DeliveryCharges, o.TotalAmount, o.CurrencyCode,
                   o.EstimatedDeliveryMinutes, o.EstimatedArrivalUtc, o.IsDemoDelivery,
                   o.AddressId, o.StoreId, o.DeliveryPartnerId
            FROM fit.[Order] o
            WHERE o.OrderId = @OrderId AND (@CustomerId IS NULL OR o.CustomerId = @CustomerId);", conn))
        {
            cmd.Parameters.AddWithValue("@OrderId", orderId);
            cmd.Parameters.AddWithValue("@CustomerId", (object?)customerId ?? DBNull.Value);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            dto = new OrderTrackingDetailsDto
            {
                OrderId = r.GetInt64(0),
                OrderNumber = r.GetString(1),
                OrderDateUtc = r.GetDateTime(2),
                PaymentStatus = r.GetString(3),
                OrderStatus = r.GetString(4),
                DeliveryType = r.GetString(5),
                DeliveryStatus = r.GetString(6),
                DeliveryCharges = r.GetDecimal(7),
                TotalAmount = r.GetDecimal(8),
                CurrencyCode = r.GetString(9),
                EstimatedDeliveryMinutes = r.IsDBNull(10) ? null : r.GetInt32(10),
                EstimatedArrivalUtc = r.IsDBNull(11) ? null : r.GetDateTime(11),
                IsDemoDelivery = r.GetBoolean(12)
            };
            addressId = r.IsDBNull(13) ? null : r.GetInt64(13);
            storeId = r.IsDBNull(14) ? null : r.GetInt64(14);
            partnerId = r.IsDBNull(15) ? null : r.GetInt64(15);
        }

        using (var itemsCmd = new SqlCommand("SELECT OrderItemId, ProductId, ProductName, SKU, UnitPrice, Quantity, LineTotal FROM fit.OrderItem WHERE OrderId = @OrderId;", conn))
        {
            itemsCmd.Parameters.AddWithValue("@OrderId", orderId);
            using var ir = itemsCmd.ExecuteReader();
            while (ir.Read())
            {
                dto.Items.Add(new OrderItemDto
                {
                    OrderItemId = ir.GetInt64(0),
                    ProductId = ir.GetInt64(1),
                    ProductName = ir.GetString(2),
                    SKU = ir.GetString(3),
                    UnitPrice = ir.GetDecimal(4),
                    Quantity = ir.GetInt32(5),
                    LineTotal = ir.GetDecimal(6)
                });
            }
        }

        if (addressId.HasValue) dto.DeliveryAddress = GetAddressById(addressId.Value);
        if (storeId.HasValue) dto.Store = GetStoreById(storeId.Value);
        else dto.Store = GetActiveStores().FirstOrDefault();

        if (partnerId.HasValue) dto.DeliveryPartner = GetPartnerById(partnerId.Value);
        dto.Timeline = GetDeliveryStatusHistory(orderId);
        return dto;
    }

    public List<AdminDeliveryOrderSummaryDto> GetAdminDeliveryOrders()
    {
        var list = new List<AdminDeliveryOrderSummaryDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT TOP 50 o.OrderId, o.OrderNumber, c.FullName, o.DeliveryType, o.DeliveryStatus,
                   o.PaymentStatus, o.TotalAmount, o.StoreId, o.DeliveryPartnerId, dp.Name,
                   o.IsDemoDelivery, o.CreatedAtUtc
            FROM fit.[Order] o
            INNER JOIN fit.Customer c ON o.CustomerId = c.CustomerId
            LEFT JOIN fit.DeliveryPartner dp ON o.DeliveryPartnerId = dp.DeliveryPartnerId
            ORDER BY o.CreatedAtUtc DESC;", conn);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AdminDeliveryOrderSummaryDto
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
        return list;
    }

    public int PurgeOldTrackingHistory(int retentionDays = 7)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM fit.DeliveryTracking WHERE RecordedDate < DATEADD(DAY, -@Days, SYSUTCDATETIME());", conn);
        cmd.Parameters.AddWithValue("@Days", retentionDays);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    private static string BuildCompleteAddress(SaveCustomerAddressRequest req)
    {
        var parts = new[] { req.FlatNumber, req.BuildingName, req.Street, req.Area, req.Landmark, req.City, req.State, req.Pincode, req.Country }
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s!.Trim());
        return string.Join(", ", parts);
    }

    private static void BindAddressParams(SqlCommand cmd, SaveCustomerAddressRequest req, string completeAddress)
    {
        cmd.Parameters.AddWithValue("@AddressType", req.AddressType.Trim());
        cmd.Parameters.AddWithValue("@Country", req.Country.Trim());
        cmd.Parameters.AddWithValue("@State", req.State.Trim());
        cmd.Parameters.AddWithValue("@City", req.City.Trim());
        cmd.Parameters.AddWithValue("@Area", req.Area.Trim());
        cmd.Parameters.AddWithValue("@Street", (object?)req.Street?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@BuildingName", (object?)req.BuildingName?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@FlatNumber", (object?)req.FlatNumber?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Landmark", (object?)req.Landmark?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Pincode", req.Pincode.Trim());
        cmd.Parameters.AddWithValue("@Latitude", req.Latitude);
        cmd.Parameters.AddWithValue("@Longitude", req.Longitude);
        cmd.Parameters.AddWithValue("@ContactName", req.ContactName.Trim());
        cmd.Parameters.AddWithValue("@MobileNumber", req.MobileNumber.Trim());
        cmd.Parameters.AddWithValue("@AlternateMobileNumber", (object?)req.AlternateMobileNumber?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CompleteAddress", completeAddress);
        cmd.Parameters.AddWithValue("@IsDefault", req.IsDefault);
    }

    private static CustomerAddressDto MapAddress(SqlDataReader r) => new()
    {
        AddressId = r.GetInt64(0),
        CustomerId = r.GetInt64(1),
        AddressType = r.GetString(2),
        Country = r.GetString(3),
        State = r.GetString(4),
        City = r.GetString(5),
        Area = r.GetString(6),
        Street = r.IsDBNull(7) ? null : r.GetString(7),
        BuildingName = r.IsDBNull(8) ? null : r.GetString(8),
        FlatNumber = r.IsDBNull(9) ? null : r.GetString(9),
        Landmark = r.IsDBNull(10) ? null : r.GetString(10),
        Pincode = r.GetString(11),
        Latitude = r.GetDecimal(12),
        Longitude = r.GetDecimal(13),
        ContactName = r.GetString(14),
        MobileNumber = r.GetString(15),
        AlternateMobileNumber = r.IsDBNull(16) ? null : r.GetString(16),
        CompleteAddress = r.GetString(17),
        IsDefault = r.GetBoolean(18),
        IsActive = r.GetBoolean(19)
    };

    private static StoreDto MapStore(SqlDataReader r) => new()
    {
        StoreId = r.GetInt64(0),
        StoreCode = r.GetString(1),
        StoreName = r.GetString(2),
        AddressLine = r.GetString(3),
        City = r.GetString(4),
        State = r.GetString(5),
        Country = r.GetString(6),
        Pincode = r.GetString(7),
        Latitude = r.GetDecimal(8),
        Longitude = r.GetDecimal(9),
        OpeningTime = r.GetString(10),
        ClosingTime = r.GetString(11),
        IsExpressEnabled = r.GetBoolean(12),
        IsActive = r.GetBoolean(13)
    };

    private static DeliveryConfigurationDto MapConfig(SqlDataReader r) => new()
    {
        ConfigurationId = r.GetInt64(0),
        StoreId = r.GetInt64(1),
        StoreName = r.GetString(2),
        IsExpressDeliveryEnabled = r.GetBoolean(3),
        MaximumDeliveryTimeMinutes = r.GetInt32(4),
        DeliveryRadiusKm = r.GetDecimal(5),
        StandardDeliveryCharges = r.GetDecimal(6),
        ExpressDeliveryCharges = r.GetDecimal(7),
        MinimumOrderValue = r.GetDecimal(8),
        PreparationTimeMinutes = r.GetInt32(9),
        PickingPackingTimeMinutes = r.GetInt32(10),
        RequireAvailablePartner = r.GetBoolean(11),
        StandardEstimatedHours = r.GetInt32(12),
        IsActive = r.GetBoolean(13)
    };

    private static DeliveryPartnerDto MapPartner(SqlDataReader r) => new()
    {
        DeliveryPartnerId = r.GetInt64(0),
        StoreId = r.IsDBNull(1) ? null : r.GetInt64(1),
        Name = r.GetString(2),
        MobileNumber = r.GetString(3),
        VehicleType = r.GetString(4),
        VehicleNumber = r.IsDBNull(5) ? null : r.GetString(5),
        AvailabilityStatus = r.GetString(6),
        CurrentLatitude = r.IsDBNull(7) ? null : r.GetDecimal(7),
        CurrentLongitude = r.IsDBNull(8) ? null : r.GetDecimal(8),
        LastLocationUtc = r.IsDBNull(9) ? null : r.GetDateTime(9),
        IsSimulated = r.GetBoolean(10),
        IsActive = r.GetBoolean(11)
    };
}
