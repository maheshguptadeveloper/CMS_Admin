using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.SignalR;

namespace CMS_Admin.Hubs;

public class DeliveryRealtimeNotifier : IDeliveryRealtimeNotifier
{
    private readonly IHubContext<DeliveryTrackingHub> _hub;

    public DeliveryRealtimeNotifier(IHubContext<DeliveryTrackingHub> hub)
    {
        _hub = hub;
    }

    public async Task NotifyOrderStatusAsync(long orderId, string deliveryStatus, string? remarks, bool isDemo)
    {
        var payload = new { orderId, deliveryStatus, remarks, isDemo, timestampUtc = DateTime.UtcNow };
        await _hub.Clients.Group($"order-{orderId}").SendAsync("OrderStatusUpdated", payload);
        await _hub.Clients.Group("admin-delivery-monitor").SendAsync("OrderStatusUpdated", payload);
    }

    public async Task NotifyLocationUpdateAsync(long orderId, LiveLocationDto location)
    {
        await _hub.Clients.Group($"order-{orderId}").SendAsync("LocationUpdated", location);
        await _hub.Clients.Group("admin-delivery-monitor").SendAsync("LocationUpdated", location);
    }

    public async Task NotifyDemoStateAsync(long orderId, DemoSimulationStateDto state)
    {
        await _hub.Clients.Group($"order-{orderId}").SendAsync("DemoSimulationUpdated", state);
        await _hub.Clients.Group("admin-delivery-monitor").SendAsync("DemoSimulationUpdated", state);
    }
}
