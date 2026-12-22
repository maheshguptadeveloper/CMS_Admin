using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public interface IDeliveryDal
{
    // Customer Addresses
    List<CustomerAddressDto> GetCustomerAddresses(long customerId);
    CustomerAddressDto? GetAddressById(long addressId, long? customerId = null);
    long SaveCustomerAddress(long customerId, SaveCustomerAddressRequest req);
    bool UpdateCustomerAddress(long addressId, long customerId, SaveCustomerAddressRequest req);
    bool DeleteCustomerAddress(long addressId, long customerId);
    bool SetDefaultAddress(long addressId, long customerId);

    // Stores & Configurations
    List<StoreDto> GetActiveStores();
    StoreDto? GetStoreById(long storeId);
    List<DeliveryConfigurationDto> GetDeliveryConfigurations();
    DeliveryConfigurationDto? GetDeliveryConfigurationByStore(long storeId);
    bool UpdateDeliveryConfiguration(UpdateDeliveryConfigurationRequest req);
    bool IsProductExpressEligible(long productId, long storeId);
    int GetProductStock(long productId);
    List<DeliveryProviderConfigDto> GetProviderConfigurations();

    // Delivery Partners & Assignments
    List<DeliveryPartnerDto> GetDeliveryPartners(bool includeSimulated = false);
    DeliveryPartnerDto? GetPartnerById(long partnerId);
    DeliveryPartnerDto? GetPartnerByMobile(string mobileNumber);
    long CreateDeliveryPartner(CreateDeliveryPartnerRequest req, bool isSimulated = false);
    long EnsureSimulatedPartner(long? storeId);
    bool UpdatePartnerAvailability(long partnerId, string status);
    int CountAvailablePartners(long? storeId);
    bool AssignDeliveryPartner(long orderId, long partnerId, bool isSimulated = false);

    // Order Delivery & Tracking
    void AttachDeliveryToOrder(long orderId, long? addressId, long? storeId, string deliveryType, decimal deliveryCharges, int? estimatedMinutes, bool isDemo = false);
    List<PartnerAssignedOrderDto> GetAssignedOrdersForPartner(long partnerId);
    bool UpdateOrderDeliveryStatus(long orderId, string status, string? remarks, string updatedBy, bool isSimulated = false, long? partnerId = null);
    void RecordDeliveryLocation(long orderId, long partnerId, decimal lat, decimal lng, decimal? speedKmh, decimal? heading, bool isSimulated = false);
    LiveLocationDto? GetLatestLocation(long orderId, bool? isSimulated = null);
    List<DeliveryStatusHistoryDto> GetDeliveryStatusHistory(long orderId);
    OrderTrackingDetailsDto? GetOrderTrackingDetails(long orderId, long? customerId = null);
    List<AdminDeliveryOrderSummaryDto> GetAdminDeliveryOrders();
    int PurgeOldTrackingHistory(int retentionDays = 7);
}
