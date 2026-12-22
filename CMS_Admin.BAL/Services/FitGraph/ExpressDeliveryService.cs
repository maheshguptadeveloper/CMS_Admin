using CMS_Admin.BAL.Services.FitGraph.Providers;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public class ExpressDeliveryService : IExpressDeliveryService
{
    private readonly IDeliveryDal _dal;
    private readonly IRoutingProvider _routing;
    private readonly IGeocodingProvider _geocoder;

    public ExpressDeliveryService(IDeliveryDal dal, IRoutingProvider routing, IGeocodingProvider geocoder)
    {
        _dal = dal;
        _routing = routing;
        _geocoder = geocoder;
    }

    public List<DeliveryConfigurationDto> GetConfigurations() => _dal.GetDeliveryConfigurations();
    public bool UpdateConfiguration(UpdateDeliveryConfigurationRequest request) => _dal.UpdateDeliveryConfiguration(request);
    public List<StoreDto> GetStores() => _dal.GetActiveStores();

    public Task<StoreDto?> GetNearestEligibleStoreAsync(decimal latitude, decimal longitude, CancellationToken ct = default)
    {
        var stores = _dal.GetActiveStores();
        if (stores.Count == 0) return Task.FromResult<StoreDto?>(null);

        var nearest = stores
            .OrderBy(s => OsrmRoutingProvider.HaversineKm((double)latitude, (double)longitude, (double)s.Latitude, (double)s.Longitude))
            .FirstOrDefault();
        return Task.FromResult(nearest);
    }

    public async Task<DeliveryOptionsResponse> GetAvailableDeliveryOptionsAsync(
        long customerId,
        ExpressEligibilityRequest request,
        CancellationToken ct = default)
    {
        decimal lat;
        decimal lng;
        string? customerPincode = null;

        if (request.AddressId.HasValue)
        {
            var addr = _dal.GetAddressById(request.AddressId.Value, customerId)
                ?? throw new ArgumentException("Selected delivery address not found.");
            lat = addr.Latitude;
            lng = addr.Longitude;
            customerPincode = addr.Pincode;
        }
        else if (request.Latitude.HasValue && request.Longitude.HasValue)
        {
            lat = request.Latitude.Value;
            lng = request.Longitude.Value;
        }
        else
        {
            var def = _dal.GetCustomerAddresses(customerId).FirstOrDefault();
            if (def is null)
            {
                return new DeliveryOptionsResponse
                {
                    ExpressEligible = false,
                    ExpressMessage = "Select or add a delivery address to check 10-minute delivery availability.",
                    Options = new List<DeliveryOptionDto>
                    {
                        new()
                        {
                            DeliveryType = "Standard",
                            Title = "Standard Delivery",
                            Subtitle = "Reliable doorstep delivery",
                            IsAvailable = true,
                            DeliveryCharges = 49m,
                            EstimatedMinutes = 24 * 60,
                            ExpectedDeliveryUtc = DateTime.UtcNow.AddHours(24)
                        }
                    }
                };
            }
            lat = def.Latitude;
            lng = def.Longitude;
        }

        var stores = _dal.GetActiveStores();
        if (stores.Count == 0)
        {
            return new DeliveryOptionsResponse
            {
                ExpressEligible = false,
                ExpressMessage = "10-minute delivery is currently unavailable at your location."
            };
        }

        var nearestStore = stores
            .OrderBy(s => OsrmRoutingProvider.HaversineKm((double)lat, (double)lng, (double)s.Latitude, (double)s.Longitude))
            .First();

        // Guard against stale default store coordinates when customer pincode differs from store pincode
        if (!string.IsNullOrWhiteSpace(customerPincode) &&
            !string.Equals(customerPincode.Trim(), nearestStore.Pincode.Trim(), StringComparison.OrdinalIgnoreCase) &&
            Math.Abs(lat - nearestStore.Latitude) < 0.0005m &&
            Math.Abs(lng - nearestStore.Longitude) < 0.0005m)
        {
            var geo = (await _geocoder.SearchAsync($"{customerPincode.Trim()}, India", 1, ct)).FirstOrDefault();
            if (geo is not null)
            {
                lat = geo.Latitude;
                lng = geo.Longitude;
            }
        }

        var cfg = _dal.GetDeliveryConfigurationByStore(nearestStore.StoreId) ?? new DeliveryConfigurationDto
        {
            StoreId = nearestStore.StoreId,
            StoreName = nearestStore.StoreName,
            IsExpressDeliveryEnabled = false,
            MaximumDeliveryTimeMinutes = 10,
            DeliveryRadiusKm = 5m,
            StandardDeliveryCharges = 49m,
            ExpressDeliveryCharges = 29m,
            MinimumOrderValue = 199m,
            PreparationTimeMinutes = 2,
            PickingPackingTimeMinutes = 2,
            RequireAvailablePartner = true,
            StandardEstimatedHours = 24
        };

        var route = await _routing.CalculateRouteAsync(nearestStore.Latitude, nearestStore.Longitude, lat, lng, ct);
        var stdMinutes = Math.Max(60, cfg.StandardEstimatedHours * 60);

        var standardOption = new DeliveryOptionDto
        {
            DeliveryType = "Standard",
            Title = "Standard Delivery",
            Subtitle = $"Fulfilled by {nearestStore.StoreName}",
            IsAvailable = true,
            DeliveryCharges = cfg.StandardDeliveryCharges,
            EstimatedMinutes = stdMinutes,
            ExpectedDeliveryUtc = DateTime.UtcNow.AddMinutes(stdMinutes),
            StoreId = nearestStore.StoreId,
            StoreName = nearestStore.StoreName,
            DistanceKm = route.DistanceKm
        };

        string? unavailableReason = EvaluateExpressEligibility(nearestStore, cfg, route, request);
        var totalExpressMinutes = cfg.PreparationTimeMinutes + cfg.PickingPackingTimeMinutes + route.DurationMinutes;

        var expressOption = new DeliveryOptionDto
        {
            DeliveryType = "Express",
            Title = $"{cfg.MaximumDeliveryTimeMinutes}-Minute Express Delivery",
            Subtitle = unavailableReason is null
                ? $"Dispatched from {nearestStore.StoreName} ({route.DistanceKm} km away)"
                : "10-minute delivery is currently unavailable at your location.",
            IsAvailable = unavailableReason is null,
            UnavailableReason = unavailableReason,
            DeliveryCharges = cfg.ExpressDeliveryCharges,
            EstimatedMinutes = totalExpressMinutes,
            ExpectedDeliveryUtc = DateTime.UtcNow.AddMinutes(totalExpressMinutes),
            StoreId = nearestStore.StoreId,
            StoreName = nearestStore.StoreName,
            DistanceKm = route.DistanceKm
        };

        return new DeliveryOptionsResponse
        {
            ExpressEligible = unavailableReason is null,
            ExpressMessage = unavailableReason ?? $"Eligible for {totalExpressMinutes}-minute express delivery from {nearestStore.StoreName}.",
            NearestStore = nearestStore,
            Options = new List<DeliveryOptionDto> { expressOption, standardOption }
        };
    }

    private string? EvaluateExpressEligibility(
        StoreDto store,
        DeliveryConfigurationDto cfg,
        DeliveryRouteDto route,
        ExpressEligibilityRequest req)
    {
        if (!cfg.IsExpressDeliveryEnabled || !store.IsExpressEnabled)
            return "10-minute delivery is currently unavailable at your location.";

        // Check store operating hours (local time)
        if (TimeSpan.TryParse(store.OpeningTime, out var openTs) && TimeSpan.TryParse(store.ClosingTime, out var closeTs))
        {
            var nowTime = DateTime.Now.TimeOfDay;
            if (nowTime < openTs || nowTime > closeTs)
                return $"Store is closed (open {store.OpeningTime} - {store.ClosingTime}). 10-minute delivery is currently unavailable.";
        }

        if (route.DistanceKm > cfg.DeliveryRadiusKm)
            return $"Location is {route.DistanceKm} km away (outside {cfg.DeliveryRadiusKm} km express radius).";

        if (req.OrderSubtotal < cfg.MinimumOrderValue)
            return $"Minimum order value of ₹{cfg.MinimumOrderValue:0} required for express delivery.";

        foreach (var item in req.Items)
        {
            var stock = _dal.GetProductStock(item.ProductId);
            if (stock < item.Quantity)
                return "One or more items are out of stock for express dispatch.";

            if (!_dal.IsProductExpressEligible(item.ProductId, store.StoreId))
                return "One or more items in your bag are not eligible for 10-minute express delivery.";
        }

        if (cfg.RequireAvailablePartner && _dal.CountAvailablePartners(store.StoreId) <= 0)
            return "No delivery partners currently available nearby. 10-minute delivery is currently unavailable at your location.";

        var totalMinutes = cfg.PreparationTimeMinutes + cfg.PickingPackingTimeMinutes + route.DurationMinutes;
        if (totalMinutes > cfg.MaximumDeliveryTimeMinutes)
            return $"Estimated travel & prep time ({totalMinutes} mins) exceeds {cfg.MaximumDeliveryTimeMinutes}-minute promise.";

        return null;
    }
}
