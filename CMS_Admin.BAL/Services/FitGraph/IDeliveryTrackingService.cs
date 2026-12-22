using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public interface IDeliveryRealtimeNotifier
{
    Task NotifyOrderStatusAsync(long orderId, string deliveryStatus, string? remarks, bool isDemo);
    Task NotifyLocationUpdateAsync(long orderId, LiveLocationDto location);
    Task NotifyDemoStateAsync(long orderId, DemoSimulationStateDto state);
}

public interface IDeliveryTrackingService
{
    Task<OrderTrackingDetailsDto?> GetOrderTrackingDetailsAsync(long orderId, long? customerId, CancellationToken ct = default);
    List<DeliveryStatusHistoryDto> GetStatusHistory(long orderId);
    LiveLocationDto? GetLiveLocation(long orderId, long? customerId);
    Task<DeliveryRouteDto?> GetOrderRouteAsync(long orderId, long? customerId, CancellationToken ct = default);

    List<DeliveryPartnerDto> GetPartners(bool includeSimulated = false);
    DeliveryPartnerDto? PartnerLoginByMobile(string mobileNumber);
    DeliveryPartnerDto CreatePartner(CreateDeliveryPartnerRequest request);
    List<PartnerAssignedOrderDto> GetAssignedOrders(long partnerId);
    List<AdminDeliveryOrderSummaryDto> GetAdminOrders();

    Task<bool> AssignPartnerAsync(long orderId, long partnerId, bool isSimulated = false);
    Task<bool> UpdateStatusAsync(UpdateDeliveryStatusRequest request, string updatedBy, bool isSimulated = false);
    Task<bool> RecordLocationAsync(UpdateDeliveryLocationRequest request, bool isSimulated = false);
    Task<bool> RejectAssignedOrderAsync(long orderId, long partnerId, string reason);
}
