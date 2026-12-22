using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;
using Microsoft.Extensions.Caching.Memory;

namespace CMS_Admin.BAL.Services.FitGraph.Providers;

public class OsrmRoutingProvider : IRoutingProvider
{
    private readonly HttpClient _http;
    private readonly IDeliveryDal _dal;
    private readonly IMemoryCache _cache;

    public OsrmRoutingProvider(HttpClient http, IDeliveryDal dal, IMemoryCache cache)
    {
        _http = http;
        _dal = dal;
        _cache = cache;
    }

    public async Task<DeliveryRouteDto> CalculateRouteAsync(
        decimal originLat,
        decimal originLng,
        decimal destLat,
        decimal destLng,
        CancellationToken ct = default)
    {
        var key = $"route:{Math.Round(originLat, 4)},{Math.Round(originLng, 4)}->{Math.Round(destLat, 4)},{Math.Round(destLng, 4)}";
        if (_cache.TryGetValue(key, out DeliveryRouteDto? cached) && cached is not null)
            return cached;

        var cfg = _dal.GetProviderConfigurations()
            .FirstOrDefault(p => p.Category.Equals("Routing", StringComparison.OrdinalIgnoreCase) && p.IsEnabled);
        var baseUrl = (cfg?.BaseUrl ?? "https://router.project-osrm.org").TrimEnd('/');
        var profile = string.IsNullOrWhiteSpace(cfg?.ModelOrProfile) ? "driving" : cfg.ModelOrProfile;

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(5));

            var url = $"{baseUrl}/route/v1/{profile}/" +
                      $"{originLng.ToString(CultureInfo.InvariantCulture)},{originLat.ToString(CultureInfo.InvariantCulture)};" +
                      $"{destLng.ToString(CultureInfo.InvariantCulture)},{destLat.ToString(CultureInfo.InvariantCulture)}" +
                      "?overview=full&geometries=geojson";

            using var resp = await _http.GetAsync(url, cts.Token);
            if (resp.IsSuccessStatusCode)
            {
                var doc = await resp.Content.ReadFromJsonAsync<JsonElement>(cts.Token);
                if (doc.TryGetProperty("routes", out var routes) && routes.GetArrayLength() > 0)
                {
                    var route0 = routes[0];
                    var distMeters = route0.GetProperty("distance").GetDouble();
                    var durSeconds = route0.GetProperty("duration").GetDouble();
                    var coords = new List<RoutePointDto>();

                    if (route0.TryGetProperty("geometry", out var geom) &&
                        geom.TryGetProperty("coordinates", out var coordArr))
                    {
                        foreach (var pt in coordArr.EnumerateArray())
                        {
                            if (pt.GetArrayLength() >= 2)
                            {
                                coords.Add(new RoutePointDto
                                {
                                    Longitude = pt[0].GetDecimal(),
                                    Latitude = pt[1].GetDecimal()
                                });
                            }
                        }
                    }

                    var dto = new DeliveryRouteDto
                    {
                        DistanceKm = Math.Round((decimal)(distMeters / 1000.0), 2),
                        DurationMinutes = Math.Max(1, (int)Math.Ceiling(durSeconds / 60.0)),
                        Provider = "OSRM",
                        Coordinates = coords
                    };
                    _cache.Set(key, dto, TimeSpan.FromMinutes(10));
                    return dto;
                }
            }
        }
        catch
        {
            // Fall through to Haversine fallback
        }

        var haversineKm = HaversineKm((double)originLat, (double)originLng, (double)destLat, (double)destLng);
        var roadKm = Math.Round((decimal)(haversineKm * 1.25), 2);
        var estMin = Math.Max(1, (int)Math.Ceiling((double)roadKm / 24.0 * 60.0));

        var fallback = new DeliveryRouteDto
        {
            DistanceKm = roadKm,
            DurationMinutes = estMin,
            Provider = "HaversineFallback",
            Coordinates = InterpolateLinear(originLat, originLng, destLat, destLng, 12)
        };
        _cache.Set(key, fallback, TimeSpan.FromMinutes(5));
        return fallback;
    }

    private static List<RoutePointDto> InterpolateLinear(decimal lat1, decimal lng1, decimal lat2, decimal lng2, int steps)
    {
        var pts = new List<RoutePointDto>(steps + 1);
        for (int i = 0; i <= steps; i++)
        {
            var t = (decimal)i / steps;
            pts.Add(new RoutePointDto
            {
                Latitude = Math.Round(lat1 + (lat2 - lat1) * t, 6),
                Longitude = Math.Round(lng1 + (lng2 - lng1) * t, 6)
            });
        }
        return pts;
    }

    public static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        var dLat = (lat2 - lat1) * Math.PI / 180.0;
        var dLon = (lon2 - lon1) * Math.PI / 180.0;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }
}
