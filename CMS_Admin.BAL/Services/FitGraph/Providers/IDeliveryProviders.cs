using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph.Providers;

public interface IAddressParserProvider
{
    Task<ParsedAddressDto> ParseAsync(string rawAddress, CancellationToken ct = default);
}

public interface IGeocodingProvider
{
    Task<List<AddressSuggestionDto>> SearchAsync(string query, int limit = 5, CancellationToken ct = default);
    Task<AddressSuggestionDto?> ReverseGeocodeAsync(decimal latitude, decimal longitude, CancellationToken ct = default);
}

public interface IRoutingProvider
{
    Task<DeliveryRouteDto> CalculateRouteAsync(
        decimal originLat,
        decimal originLng,
        decimal destLat,
        decimal destLng,
        CancellationToken ct = default);
}
