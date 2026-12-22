using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using CMS_Admin.BAL.Services.FitGraph.Providers;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;
using Microsoft.Extensions.Caching.Memory;

namespace CMS_Admin.BAL.Services.FitGraph;

public class AddressService : IAddressService
{
    private static readonly Regex MobileRegex = new(@"^(\+91[\-\s]?)?[6-9]\d{9}$", RegexOptions.Compiled);
    private static readonly Regex PincodeRegex = new(@"^[1-9]\d{5}$", RegexOptions.Compiled);

    private readonly IDeliveryDal _dal;
    private readonly IAddressParserProvider _aiParser;
    private readonly IGeocodingProvider _geocoder;
    private readonly IMemoryCache _cache;
    private readonly HttpClient _http;

    public AddressService(
        IDeliveryDal dal,
        IAddressParserProvider aiParser,
        IGeocodingProvider geocoder,
        IMemoryCache cache,
        HttpClient http)
    {
        _dal = dal;
        _aiParser = aiParser;
        _geocoder = geocoder;
        _cache = cache;
        _http = http;
    }

    public List<CustomerAddressDto> GetCustomerAddresses(long customerId)
        => _dal.GetCustomerAddresses(customerId);

    public CustomerAddressDto? GetAddressById(long addressId, long customerId)
        => _dal.GetAddressById(addressId, customerId);

    public CustomerAddressDto SaveAddress(long customerId, SaveCustomerAddressRequest request)
    {
        ValidateFields(request);
        var id = _dal.SaveCustomerAddress(customerId, request);
        return _dal.GetAddressById(id, customerId) ?? throw new InvalidOperationException("Failed to load saved address.");
    }

    public CustomerAddressDto? UpdateAddress(long addressId, long customerId, SaveCustomerAddressRequest request)
    {
        ValidateFields(request);
        var ok = _dal.UpdateCustomerAddress(addressId, customerId, request);
        return ok ? _dal.GetAddressById(addressId, customerId) : null;
    }

    public bool DeleteAddress(long addressId, long customerId)
        => _dal.DeleteCustomerAddress(addressId, customerId);

    public bool SetDefaultAddress(long addressId, long customerId)
        => _dal.SetDefaultAddress(addressId, customerId);

    public async Task<AddressSearchResponse> SearchSuggestionsAsync(AddressSearchRequest request, CancellationToken ct = default)
    {
        ParsedAddressDto? parsed = null;
        var searchQuery = request.Query.Trim();

        if (request.UseAiParser)
        {
            parsed = await _aiParser.ParseAsync(searchQuery, ct);
            var cleanParts = new[] { parsed.Area, parsed.City, parsed.State, parsed.Pincode, parsed.Country }
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();
            if (cleanParts.Count >= 2)
            {
                searchQuery = string.Join(", ", cleanParts);
            }
        }

        var suggestions = await _geocoder.SearchAsync(searchQuery, 5, ct);
        if (suggestions.Count == 0 && searchQuery != request.Query.Trim())
        {
            suggestions = await _geocoder.SearchAsync(request.Query.Trim(), 5, ct);
        }

        if (parsed is not null)
        {
            foreach (var s in suggestions)
            {
                if (string.IsNullOrWhiteSpace(s.FlatNumber)) s.FlatNumber = parsed.FlatNumber;
                if (string.IsNullOrWhiteSpace(s.BuildingName)) s.BuildingName = parsed.BuildingName;
                if (string.IsNullOrWhiteSpace(s.Street)) s.Street = parsed.Street;
                if (string.IsNullOrWhiteSpace(s.Pincode) && !string.IsNullOrWhiteSpace(parsed.Pincode))
                    s.Pincode = parsed.Pincode;
            }
        }

        return new AddressSearchResponse
        {
            ParsedInput = parsed,
            Suggestions = suggestions
        };
    }

    public Task<AddressSuggestionDto?> ReverseGeocodeAsync(decimal latitude, decimal longitude, CancellationToken ct = default)
        => _geocoder.ReverseGeocodeAsync(latitude, longitude, ct);

    public async Task<AddressSuggestionDto?> LookupPincodeAsync(string pincode, CancellationToken ct = default)
    {
        var cleanPin = (pincode ?? string.Empty).Trim();
        if (!PincodeRegex.IsMatch(cleanPin))
            throw new ArgumentException("Pincode must be a valid 6-digit Indian PIN code (starting with 1-9).");

        var cacheKey = $"pin:{cleanPin}";
        if (_cache.TryGetValue(cacheKey, out AddressSuggestionDto? cached) && cached is not null)
            return cached;

        string city = string.Empty;
        string state = string.Empty;
        string area = string.Empty;
        string country = "India";

        // 1. Query India Post API for authoritative City/District & State
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(4));
            var arr = await _http.GetFromJsonAsync<List<JsonElement>>($"https://api.postalpincode.in/pincode/{cleanPin}", cts.Token);
            if (arr is { Count: > 0 } &&
                arr[0].TryGetProperty("Status", out var st) &&
                string.Equals(st.GetString(), "Success", StringComparison.OrdinalIgnoreCase) &&
                arr[0].TryGetProperty("PostOffice", out var poArr) &&
                poArr.GetArrayLength() > 0)
            {
                var po0 = poArr[0];
                state = po0.TryGetProperty("State", out var sProp) ? sProp.GetString() ?? "" : "";
                city = po0.TryGetProperty("District", out var dProp) ? dProp.GetString() ?? "" : "";
                area = po0.TryGetProperty("Block", out var bProp) && bProp.GetString() != "NA"
                    ? bProp.GetString() ?? ""
                    : (po0.TryGetProperty("Name", out var nProp) ? nProp.GetString() ?? "" : "");
                country = po0.TryGetProperty("Country", out var cProp) ? cProp.GetString() ?? "India" : "India";
            }
        }
        catch
        {
            // Fall back to Nominatim below
        }

        // 2. Query Nominatim for coordinates (and fallback city/state if India Post was unreachable)
        var geoQuery = !string.IsNullOrWhiteSpace(city) ? $"{cleanPin}, {city}, {state}, {country}" : $"{cleanPin}, India";
        var geoList = await _geocoder.SearchAsync(geoQuery, 1, ct);
        if (geoList.Count == 0 && !string.IsNullOrWhiteSpace(city))
        {
            geoList = await _geocoder.SearchAsync($"{city}, {state}, {country}", 1, ct);
        }

        var geo = geoList.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(city) && geo is null)
            return null;

        var result = new AddressSuggestionDto
        {
            DisplayName = geo?.DisplayName ?? $"{area}, {city}, {state}, {cleanPin}, {country}",
            Country = !string.IsNullOrWhiteSpace(country) ? country : (geo?.Country ?? "India"),
            State = !string.IsNullOrWhiteSpace(state) ? state : (geo?.State ?? ""),
            City = !string.IsNullOrWhiteSpace(city) ? city : (geo?.City ?? ""),
            Area = !string.IsNullOrWhiteSpace(area) ? area : (geo?.Area ?? ""),
            Pincode = cleanPin,
            Latitude = geo?.Latitude ?? 0,
            Longitude = geo?.Longitude ?? 0,
            Provider = !string.IsNullOrWhiteSpace(state) ? "IndiaPost+Nominatim" : "Nominatim"
        };

        _cache.Set(cacheKey, result, TimeSpan.FromHours(6));
        return result;
    }

    public async Task<(bool IsValid, string Message, AddressSuggestionDto? VerifiedLocation)> ValidateAddressAsync(
        SaveCustomerAddressRequest request,
        CancellationToken ct = default)
    {
        try
        {
            ValidateFields(request);
        }
        catch (ArgumentException ex)
        {
            return (false, ex.Message, null);
        }

        if (request.Latitude == 0 && request.Longitude == 0)
        {
            var q = $"{request.Area}, {request.City}, {request.State}, {request.Pincode}, {request.Country}";
            var matches = await _geocoder.SearchAsync(q, 1, ct);
            if (matches.Count == 0)
                return (false, "Unable to verify coordinates for this address. Please pin your location on the map.", null);

            return (true, "Address verified with geocoding provider.", matches[0]);
        }

        var rev = await _geocoder.ReverseGeocodeAsync(request.Latitude, request.Longitude, ct);
        return (true, "Coordinates verified.", rev);
    }

    private static void ValidateFields(SaveCustomerAddressRequest req)
    {
        if (!MobileRegex.IsMatch(req.MobileNumber.Trim()))
            throw new ArgumentException("Invalid mobile number format.");

        if (!string.IsNullOrWhiteSpace(req.AlternateMobileNumber) && !MobileRegex.IsMatch(req.AlternateMobileNumber.Trim()))
            throw new ArgumentException("Invalid alternate mobile number format.");

        if (!PincodeRegex.IsMatch(req.Pincode.Trim()))
            throw new ArgumentException("Invalid pincode / ZIP code.");

        if (req.Latitude is < -90 or > 90 || req.Longitude is < -180 or > 180)
            throw new ArgumentException("Coordinates are out of valid geographic bounds.");
    }
}
