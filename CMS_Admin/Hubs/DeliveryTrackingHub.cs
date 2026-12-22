using Microsoft.AspNetCore.SignalR;

namespace CMS_Admin.Hubs;

public class DeliveryTrackingHub : Hub
{
    public async Task JoinOrderTracking(long orderId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"order-{orderId}");
    }

    public async Task LeaveOrderTracking(long orderId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"order-{orderId}");
    }

    public async Task JoinPartnerChannel(long partnerId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"partner-{partnerId}");
    }

    public async Task JoinAdminMonitor()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "admin-delivery-monitor");
    }
}
