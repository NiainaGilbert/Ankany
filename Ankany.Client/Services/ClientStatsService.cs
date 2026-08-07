using System.Linq;
using System.Net.Http.Json;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Stats;

namespace Ankany.Client.Services;

public class ClientStatsService : IStatsService
{
    private readonly HttpClient _httpClient;

    public ClientStatsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<StatsOverviewDto> GetOverviewAsync(StatsFilterDto filter)
    {
        var queryParameters = new Dictionary<string, string?>
        {
            ["Mois"] = filter.Mois?.ToString(),
            ["Annee"] = filter.Annee?.ToString()
        }
        .Where(pair => !string.IsNullOrEmpty(pair.Value))
        .ToDictionary(pair => pair.Key, pair => pair.Value!);

        var uri = "api/stats/overview";
        if (queryParameters.Count > 0)
        {
            var queryString = string.Join("&", queryParameters.Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
            uri += "?" + queryString;
        }

        var result = await _httpClient.GetFromJsonAsync<StatsOverviewDto>(uri);
        return result ?? new StatsOverviewDto();
    }
}
