using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;
using Microsoft.Extensions.Caching.Memory;

namespace CMS_Admin.BAL.Services.FitGraph.Providers;

public class NominatimGeocodingProvider : IGeocodingProvider
{
    private readonly HttpClient _http;
    private readonly IDeliveryDal _dal;
    private readonly IMemoryCache _cache;

    public NominatimGeocodingProvider(HttpClient http, IDeliveryDal dal, IMemoryCache cache)
    {
        _http = http;
        _dal = dal;
        _cache = cache;
    }

    public async Task<List<AddressSuggestionDto>> SearchAsync(string query, int limit = 5, CancellationToken ct = default)
    {
        var cacheKey = $"geo:search:{query.Trim().ToLowerInvariant()}:{limit}";
        if (_cache.TryGetValue(cacheKey, out List<AddressSuggestionDto>? cached) && cached is not null)
            return cached;

        var baseUrl = GetBaseUrl();
        var url = $"{baseUrl}/search?q={Uri.EscapeDataString(query)}&format=json&addressdetails=1&limit={limit}";

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd("FitGraphCommerce/1.0 (local-dev)");

        using var resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
            return new List<AddressSuggestionDto>();

        var items = await resp.Content.ReadFromJsonAsync<List<JsonElement>>(ct) ?? new List<JsonElement>();
        var results = new List<AddressSuggestionDto>();

        foreach (var item in items)
        {
            var latStr = item.TryGetProperty("lat", out var lp) ? lp.GetString() : null;
            var lonStr = item.TryGetProperty("lon", out var lnp) ? lnp.GetString() : null;
            if (!decimal.TryParse(latStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var lat) ||
                !decimal.TryParse(lonStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var lon))
                continue;

            var addr = item.TryGetProperty("address", out var ap) ? ap : default;
            results.Add(MapNominatimAddress(
                item.TryGetProperty("display_name", out var dn) ? dn.GetString() ?? query : query,
                addr,
                lat,
                lon));
        }

        _cache.Set(cacheKey, results, TimeSpan.FromMinutes(15));
        return results;
    }

    public async Task<AddressSuggestionDto?> ReverseGeocodeAsync(decimal latitude, decimal longitude, CancellationToken ct = default)
    {
        var latRound = Math.Round(latitude, 5);
        var lonRound = Math.Round(longitude, 5);
        var cacheKey = $"geo:rev:{latRound}:{lonRound}";
        if (_cache.TryGetValue(cacheKey, out AddressSuggestionDto? cached))
            return cached;

        var baseUrl = GetBaseUrl();
        var url = $"{baseUrl}/reverse?lat={latitude.ToString(CultureInfo.InvariantCulture)}&lon={longitude.ToString(CultureInfo.InvariantCulture)}&format=json&addressdetails=1";

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd("FitGraphCommerce/1.0 (local-dev)");

        using var resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
            return null;

        var item = await resp.Content.ReadFromJsonAsync<JsonElement>(ct);
        var addr = item.TryGetProperty("address", out var ap) ? ap : default;
        var displayName = item.TryGetProperty("display_name", out var dn) ? dn.GetString() ?? "" : "";

        var result = MapNominatimAddress(displayName, addr, latitude, longitude);
        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(15));
        return result;
    }

    private string GetBaseUrl()
    {
        var cfg = _dal.GetProviderConfigurations()
            .FirstOrDefault(p => p.Category.Equals("Geocoding", StringComparison.OrdinalIgnoreCase) && p.IsEnabled);
        return (cfg?.BaseUrl ?? "https://nominatim.openstreetmap.org").TrimEnd('/');
    }

    private static AddressSuggestionDto MapNominatimAddress(string displayName, JsonElement addr, decimal lat, decimal lon)
    {
        string Get(params string[] keys)
        {
            if (addr.ValueKind != JsonValueKind.Object) return string.Empty;
            foreach (var k in keys)
            {
                if (addr.TryGetProperty(k, out var val) && val.ValueKind == JsonValueKind.String)
                {
                    var s = val.GetString()?.Trim();
                    if (!string.IsNullOrEmpty(s)) return s;
                }
            }
            return string.Empty;
        }

        return new AddressSuggestionDto
        {
            DisplayName = displayName,
            Country = Get("country"),
            State = Get("state", "region"),
            City = Get("city", "town", "village", "state_district", "county"),
            Area = Get("suburb", "neighbourhood", "quarter", "city_district", "locality"),
            Street = Get("road", "pedestrian", "street"),
            BuildingName = Get("building", "amenity", "shop"),
            FlatNumber = Get("house_number"),
            Pincode = Get("postcode"),
            Latitude = lat,
            Longitude = lon,
            Provider = "Nominatim"
        };
    }
}
