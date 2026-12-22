using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public interface IExpressDeliveryService
{
    Task<DeliveryOptionsResponse> GetAvailableDeliveryOptionsAsync(long customerId, ExpressEligibilityRequest request, CancellationToken ct = default);
    Task<StoreDto?> GetNearestEligibleStoreAsync(decimal latitude, decimal longitude, CancellationToken ct = default);
    List<DeliveryConfigurationDto> GetConfigurations();
    bool UpdateConfiguration(UpdateDeliveryConfigurationRequest request);
    List<StoreDto> GetStores();
}
