using System.Collections.Concurrent;
using CMS_Admin.BAL.Services.FitGraph.Providers;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CMS_Admin.BAL.Services.FitGraph;

public class DemoTrackingSimulatorService : IDemoTrackingSimulatorService
{
    private sealed class SimulationRun
    {
        public long OrderId { get; init; }
        public string OrderNumber { get; init; } = string.Empty;
        public long PartnerId { get; init; }
        public List<RoutePointDto> Points { get; init; } = new();
        public int StepIndex { get; set; }
        public string State { get; set; } = "Running";
        public string CurrentStatus { get; set; } = "Delivery Partner Assigned";
        public CancellationTokenSource Cts { get; } = new();
    }

    private static readonly ConcurrentDictionary<long, SimulationRun> ActiveRuns = new();

    private readonly IHostEnvironment _env;
    private readonly IServiceScopeFactory _scopeFactory;

    public DemoTrackingSimulatorService(IHostEnvironment env, IServiceScopeFactory scopeFactory)
    {
        _env = env;
        _scopeFactory = scopeFactory;
    }

    public bool IsDemoAllowed() => _env.IsDevelopment() || _env.IsEnvironment("Testing");

    public DemoSimulationStateDto GetState(long orderId)
    {
        if (!ActiveRuns.TryGetValue(orderId, out var run))
        {
            return new DemoSimulationStateDto
            {
                OrderId = orderId,
                State = "Idle",
                IsDemo = true
            };
        }

        return ToDto(run);
    }

    public async Task<DemoSimulationStateDto> StartAsync(long orderId, CancellationToken ct = default)
    {
        if (!IsDemoAllowed())
            throw new InvalidOperationException("Demo delivery simulation is strictly disabled in Production.");

        Stop(orderId);

        using var scope = _scopeFactory.CreateScope();
        var dal = scope.ServiceProvider.GetRequiredService<IDeliveryDal>();
        var routing = scope.ServiceProvider.GetRequiredService<IRoutingProvider>();
        var tracking = scope.ServiceProvider.GetRequiredService<IDeliveryTrackingService>();

        var order = dal.GetOrderTrackingDetails(orderId)
            ?? throw new ArgumentException("Order not found.");

        // Do not overwrite already-delivered real orders
        if (order.DeliveryStatus.Equals("Delivered", StringComparison.OrdinalIgnoreCase) && !order.IsDemoDelivery)
            throw new InvalidOperationException("Cannot run demo simulation on a real order that is already Delivered.");

        var store = order.Store ?? dal.GetActiveStores().FirstOrDefault()
            ?? new StoreDto { StoreId = 1, Latitude = 17.448294m, Longitude = 78.391487m };

        var destLat = order.DeliveryAddress?.Latitude ?? (store.Latitude + 0.015m);
        var destLng = order.DeliveryAddress?.Longitude ?? (store.Longitude + 0.018m);

        var route = await routing.CalculateRouteAsync(store.Latitude, store.Longitude, destLat, destLng, ct);
        var points = SamplePoints(route.Coordinates, 14);
        if (points.Count < 4)
        {
            points = InterpolateTestRoute(store.Latitude, store.Longitude, destLat, destLng, 12);
        }

        var simPartnerId = dal.EnsureSimulatedPartner(store.StoreId);
        await tracking.AssignPartnerAsync(orderId, simPartnerId, isSimulated: true);

        var run = new SimulationRun
        {
            OrderId = orderId,
            OrderNumber = order.OrderNumber,
            PartnerId = simPartnerId,
            Points = points,
            StepIndex = 0,
            State = "Running",
            CurrentStatus = "Delivery Partner Assigned"
        };

        ActiveRuns[orderId] = run;
        _ = Task.Run(() => RunSimulationLoopAsync(run));

        return ToDto(run);
    }

    public DemoSimulationStateDto Pause(long orderId)
    {
        if (ActiveRuns.TryGetValue(orderId, out var run) && run.State == "Running")
            run.State = "Paused";
        return GetState(orderId);
    }

    public DemoSimulationStateDto Resume(long orderId)
    {
        if (ActiveRuns.TryGetValue(orderId, out var run) && run.State == "Paused")
            run.State = "Running";
        return GetState(orderId);
    }

    public DemoSimulationStateDto Stop(long orderId)
    {
        if (ActiveRuns.TryRemove(orderId, out var run))
        {
            run.State = "Stopped";
            run.Cts.Cancel();
        }
        return new DemoSimulationStateDto { OrderId = orderId, State = "Stopped", IsDemo = true };
    }

    private async Task RunSimulationLoopAsync(SimulationRun run)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var tracking = scope.ServiceProvider.GetRequiredService<IDeliveryTrackingService>();
            var notifier = scope.ServiceProvider.GetRequiredService<IDeliveryRealtimeNotifier>();

            await TransitionAsync(tracking, run, "Picked Up", "DEMO: Picked up from store");
            await Task.Delay(1500, run.Cts.Token);
            await TransitionAsync(tracking, run, "Out for Delivery", "DEMO: En route to customer");

            for (int i = 0; i < run.Points.Count; i++)
            {
                while (run.State == "Paused" && !run.Cts.IsCancellationRequested)
                {
                    await Task.Delay(500, run.Cts.Token);
                }
                if (run.Cts.IsCancellationRequested) return;

                run.StepIndex = i;
                var pt = run.Points[i];

                if (i >= run.Points.Count - 3 && run.CurrentStatus != "Nearing Destination")
                {
                    await TransitionAsync(tracking, run, "Nearing Destination", "DEMO: Nearing your destination");
                }

                await tracking.RecordLocationAsync(new UpdateDeliveryLocationRequest
                {
                    OrderId = run.OrderId,
                    DeliveryPartnerId = run.PartnerId,
                    Latitude = pt.Latitude,
                    Longitude = pt.Longitude,
                    SpeedKmh = 28m
                }, isSimulated: true);

                await notifier.NotifyDemoStateAsync(run.OrderId, ToDto(run));
                await Task.Delay(1800, run.Cts.Token);
            }

            await TransitionAsync(tracking, run, "Delivered", "DEMO: Simulated delivery completed");
            run.State = "Completed";
            await notifier.NotifyDemoStateAsync(run.OrderId, ToDto(run));
        }
        catch (OperationCanceledException)
        {
            // Stopped cleanly
        }
    }

    private static async Task TransitionAsync(IDeliveryTrackingService tracking, SimulationRun run, string status, string remarks)
    {
        run.CurrentStatus = status;
        await tracking.UpdateStatusAsync(new UpdateDeliveryStatusRequest
        {
            OrderId = run.OrderId,
            PartnerId = run.PartnerId,
            DeliveryStatus = status,
            Remarks = remarks
        }, "DemoSimulator", isSimulated: true);
    }

    private static List<RoutePointDto> SamplePoints(List<RoutePointDto> coords, int targetCount)
    {
        if (coords.Count <= targetCount) return coords;
        var result = new List<RoutePointDto>(targetCount);
        for (int i = 0; i < targetCount; i++)
        {
            var idx = (int)Math.Round((double)i / (targetCount - 1) * (coords.Count - 1));
            result.Add(coords[idx]);
        }
        return result;
    }

    private static List<RoutePointDto> InterpolateTestRoute(decimal lat1, decimal lng1, decimal lat2, decimal lng2, int steps)
    {
        var list = new List<RoutePointDto>(steps + 1);
        for (int i = 0; i <= steps; i++)
        {
            var t = (decimal)i / steps;
            list.Add(new RoutePointDto
            {
                Latitude = Math.Round(lat1 + (lat2 - lat1) * t, 6),
                Longitude = Math.Round(lng1 + (lng2 - lng1) * t, 6)
            });
        }
        return list;
    }

    private static DemoSimulationStateDto ToDto(SimulationRun run)
    {
        var pt = run.Points.ElementAtOrDefault(run.StepIndex);
        var remainingSteps = Math.Max(0, run.Points.Count - 1 - run.StepIndex);
        return new DemoSimulationStateDto
        {
            OrderId = run.OrderId,
            OrderNumber = run.OrderNumber,
            State = run.State,
            CurrentStatus = run.CurrentStatus,
            StepIndex = run.StepIndex,
            TotalSteps = run.Points.Count,
            CurrentLatitude = pt?.Latitude,
            CurrentLongitude = pt?.Longitude,
            RemainingMinutes = Math.Max(1, remainingSteps / 2),
            IsDemo = true
        };
    }
}
