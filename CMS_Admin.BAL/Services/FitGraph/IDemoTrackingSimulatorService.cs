using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public interface IDemoTrackingSimulatorService
{
    bool IsDemoAllowed();
    DemoSimulationStateDto GetState(long orderId);
    Task<DemoSimulationStateDto> StartAsync(long orderId, CancellationToken ct = default);
    DemoSimulationStateDto Pause(long orderId);
    DemoSimulationStateDto Resume(long orderId);
    DemoSimulationStateDto Stop(long orderId);
}
