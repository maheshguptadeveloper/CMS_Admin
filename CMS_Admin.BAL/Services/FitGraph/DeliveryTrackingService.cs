using CMS_Admin.BAL.Services.FitGraph.Providers;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public class DeliveryTrackingService : IDeliveryTrackingService
{
    private static readonly HashSet<string> LiveTrackingStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Picked Up", "Out for Delivery", "Nearing Destination"
    };

    private static readonly HashSet<string> TerminalStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Delivered", "Cancelled", "Delivery Failed", "Returned"
    };

    private readonly IDeliveryDal _dal;
    private readonly IRoutingProvider _routing;
    private readonly IDeliveryRealtimeNotifier _notifier;

    public DeliveryTrackingService(
        IDeliveryDal dal,
        IRoutingProvider routing,
        IDeliveryRealtimeNotifier notifier)
    {
        _dal = dal;
        _routing = routing;
        _notifier = notifier;
    }

    public async Task<OrderTrackingDetailsDto?> GetOrderTrackingDetailsAsync(long orderId, long? customerId, CancellationToken ct = default)
    {
        var details = _dal.GetOrderTrackingDetails(orderId, customerId);
        if (details is null) return null;

        var isLiveStage = LiveTrackingStatuses.Contains(details.DeliveryStatus);
        var isTerminal = TerminalStatuses.Contains(details.DeliveryStatus);

        details.LiveTrackingVisible = isLiveStage;
        if (!isLiveStage)
        {
            // Protect partner identity/location until Picked Up, and stop tracking once Delivered/Cancelled
            if (!isTerminal && details.DeliveryPartner is not null &&
                !details.DeliveryStatus.Equals("Delivery Partner Assigned", StringComparison.OrdinalIgnoreCase))
            {
                details.DeliveryPartner = null;
            }
            details.TrackingNotice = isTerminal
                ? $"Tracking ended ({details.DeliveryStatus})."
                : "Live partner GPS will appear once your order is Picked Up.";
        }
        else
        {
            details.CurrentLocation = _dal.GetLatestLocation(orderId);
            if (details.CurrentLocation is null)
            {
                details.TrackingNotice = "Waiting for delivery partner GPS signal...";
            }
        }

        if (details.Store is not null && details.DeliveryAddress is not null)
        {
            var originLat = details.CurrentLocation?.Latitude ?? details.Store.Latitude;
            var originLng = details.CurrentLocation?.Longitude ?? details.Store.Longitude;
            details.Route = await _routing.CalculateRouteAsync(
                originLat, originLng,
                details.DeliveryAddress.Latitude, details.DeliveryAddress.Longitude, ct);
        }

        return details;
    }

    public List<DeliveryStatusHistoryDto> GetStatusHistory(long orderId) => _dal.GetDeliveryStatusHistory(orderId);

    public LiveLocationDto? GetLiveLocation(long orderId, long? customerId)
    {
        var details = _dal.GetOrderTrackingDetails(orderId, customerId);
        if (details is null || !LiveTrackingStatuses.Contains(details.DeliveryStatus))
            return null;

        return _dal.GetLatestLocation(orderId);
    }

    public async Task<DeliveryRouteDto?> GetOrderRouteAsync(long orderId, long? customerId, CancellationToken ct = default)
    {
        var details = _dal.GetOrderTrackingDetails(orderId, customerId);
        if (details?.Store is null || details.DeliveryAddress is null)
            return null;

        return await _routing.CalculateRouteAsync(
            details.Store.Latitude, details.Store.Longitude,
            details.DeliveryAddress.Latitude, details.DeliveryAddress.Longitude, ct);
    }

    public List<DeliveryPartnerDto> GetPartners(bool includeSimulated = false) => _dal.GetDeliveryPartners(includeSimulated);

    public DeliveryPartnerDto? PartnerLoginByMobile(string mobileNumber)
    {
        if (string.IsNullOrWhiteSpace(mobileNumber)) return null;
        return _dal.GetPartnerByMobile(mobileNumber);
    }

    public DeliveryPartnerDto CreatePartner(CreateDeliveryPartnerRequest request)
    {
        var id = _dal.CreateDeliveryPartner(request, isSimulated: false);
        return _dal.GetPartnerById(id) ?? throw new InvalidOperationException("Failed to create partner.");
    }

    public List<PartnerAssignedOrderDto> GetAssignedOrders(long partnerId)
        => _dal.GetAssignedOrdersForPartner(partnerId);

    public List<AdminDeliveryOrderSummaryDto> GetAdminOrders() => _dal.GetAdminDeliveryOrders();

    public async Task<bool> AssignPartnerAsync(long orderId, long partnerId, bool isSimulated = false)
    {
        var ok = _dal.AssignDeliveryPartner(orderId, partnerId, isSimulated);
        if (ok)
        {
            if (!isSimulated)
                _dal.UpdatePartnerAvailability(partnerId, "Busy");
            await _notifier.NotifyOrderStatusAsync(orderId, "Delivery Partner Assigned", "Partner assigned", isSimulated);
        }
        return ok;
    }

    public async Task<bool> UpdateStatusAsync(UpdateDeliveryStatusRequest request, string updatedBy, bool isSimulated = false)
    {
        var ok = _dal.UpdateOrderDeliveryStatus(request.OrderId, request.DeliveryStatus, request.Remarks, updatedBy, isSimulated, request.PartnerId);
        if (ok)
        {
            if (request.PartnerId.HasValue && TerminalStatuses.Contains(request.DeliveryStatus) && !isSimulated)
            {
                _dal.UpdatePartnerAvailability(request.PartnerId.Value, "Available");
            }
            await _notifier.NotifyOrderStatusAsync(request.OrderId, request.DeliveryStatus, request.Remarks, isSimulated);
        }
        return ok;
    }

    public async Task<bool> RecordLocationAsync(UpdateDeliveryLocationRequest request, bool isSimulated = false)
    {
        if (request.Latitude is < -90 or > 90 || request.Longitude is < -180 or > 180)
            return false;

        _dal.RecordDeliveryLocation(
            request.OrderId,
            request.DeliveryPartnerId,
            request.Latitude,
            request.Longitude,
            request.SpeedKmh,
            request.Heading,
            isSimulated);

        var live = new LiveLocationDto
        {
            OrderId = request.OrderId,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKmh = request.SpeedKmh,
            Heading = request.Heading,
            RecordedDate = DateTime.UtcNow,
            IsSimulated = isSimulated
        };
        await _notifier.NotifyLocationUpdateAsync(request.OrderId, live);
        return true;
    }

    public async Task<bool> RejectAssignedOrderAsync(long orderId, long partnerId, string reason)
    {
        _dal.UpdatePartnerAvailability(partnerId, "Available");
        return await UpdateStatusAsync(new UpdateDeliveryStatusRequest
        {
            OrderId = orderId,
            PartnerId = partnerId,
            DeliveryStatus = "Ready for Pickup",
            Remarks = $"Rejected by partner: {reason}"
        }, $"Partner#{partnerId}");
    }
}
