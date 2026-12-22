using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph.Providers;

public class OllamaAddressParserProvider : IAddressParserProvider
{
    private readonly HttpClient _http;
    private readonly IDeliveryDal _dal;

    public OllamaAddressParserProvider(HttpClient http, IDeliveryDal dal)
    {
        _http = http;
        _dal = dal;
    }

    public async Task<ParsedAddressDto> ParseAsync(string rawAddress, CancellationToken ct = default)
    {
        var fallback = RuleParse(rawAddress);
        var provider = _dal.GetProviderConfigurations()
            .FirstOrDefault(p => p.Category.Equals("AIParser", StringComparison.OrdinalIgnoreCase) && p.IsEnabled);

        if (provider is null || string.IsNullOrWhiteSpace(provider.BaseUrl))
            return fallback;

        try
        {
            var model = string.IsNullOrWhiteSpace(provider.ModelOrProfile) ? "qwen2.5:0.5b" : provider.ModelOrProfile;
            var prompt =
                "Extract ONLY fields explicitly present in this address as strict JSON with keys " +
                "flatNumber, buildingName, street, area, city, state, country, pincode. " +
                "Never invent missing values or coordinates; use null if absent.\nAddress: " + rawAddress;

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(4));

            var url = $"{provider.BaseUrl.TrimEnd('/')}/api/generate";
            var resp = await _http.PostAsJsonAsync(url, new
            {
                model,
                prompt,
                stream = false,
                format = "json"
            }, cts.Token);

            if (!resp.IsSuccessStatusCode)
                return fallback;

            var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cts.Token);
            if (!json.TryGetProperty("response", out var responseProp))
                return fallback;

            var inner = JsonDocument.Parse(responseProp.GetString() ?? "{}").RootElement;
            return new ParsedAddressDto
            {
                FlatNumber = ReadString(inner, "flatNumber") ?? fallback.FlatNumber,
                BuildingName = ReadString(inner, "buildingName") ?? fallback.BuildingName,
                Street = ReadString(inner, "street") ?? fallback.Street,
                Area = ReadString(inner, "area") ?? fallback.Area,
                City = ReadString(inner, "city") ?? fallback.City,
                State = ReadString(inner, "state") ?? fallback.State,
                Country = ReadString(inner, "country") ?? fallback.Country,
                Pincode = ReadString(inner, "pincode") ?? fallback.Pincode,
                ParserUsed = $"Ollama:{model}"
            };
        }
        catch
        {
            return fallback;
        }
    }

    private static string? ReadString(JsonElement el, string prop)
    {
        if (!el.TryGetProperty(prop, out var val) || val.ValueKind != JsonValueKind.String)
            return null;
        var s = val.GetString()?.Trim();
        return string.IsNullOrWhiteSpace(s) ? null : s;
    }

    private static ParsedAddressDto RuleParse(string raw)
    {
        var dto = new ParsedAddressDto { ParserUsed = "RuleFallback" };
        if (string.IsNullOrWhiteSpace(raw)) return dto;

        var pinMatch = Regex.Match(raw, @"\b\d{5,6}\b");
        if (pinMatch.Success) dto.Pincode = pinMatch.Value;

        var flatMatch = Regex.Match(raw, @"\b(?:Flat|Apt|Apartment|House|H\.No|Plot|Unit)\s*[#:\-]?\s*[A-Za-z0-9\-\/]+", RegexOptions.IgnoreCase);
        if (flatMatch.Success) dto.FlatNumber = flatMatch.Value.Trim();

        var tokens = raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => Regex.Replace(t, @"\b\d{5,6}\b", "").Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .ToList();

        if (tokens.Count >= 1 && string.Equals(tokens[^1], "India", StringComparison.OrdinalIgnoreCase))
        {
            dto.Country = tokens[^1];
            tokens.RemoveAt(tokens.Count - 1);
        }
        if (tokens.Count >= 3)
        {
            dto.State ??= tokens[^1];
            dto.City ??= tokens[^2];
            dto.Area ??= tokens[^3];
            if (tokens.Count >= 4 && dto.BuildingName is null)
                dto.BuildingName = tokens[^4];
        }
        else if (tokens.Count == 2)
        {
            dto.City ??= tokens[^1];
            dto.Area ??= tokens[0];
        }

        return dto;
    }
}
