using System.Net.Http.Json;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Salles;

namespace Ankany.Client.Services;

public class ClientSalleService : ISalleService
{
    private readonly HttpClient _httpClient;

    public ClientSalleService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SalleDto>> GetAllAsync(SalleFilterDto? filter = null)
    {
        var result = await _httpClient.GetFromJsonAsync<List<SalleDto>>("api/salles");
        return result ?? new List<SalleDto>();
    }

    public async Task<SalleDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<SalleDto>($"api/salles/{id}");
    }

    public async Task<SalleDto> CreateAsync(SalleCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/salles", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SalleDto>() ?? throw new InvalidOperationException("Failed to deserialize created salle.");
    }

    public async Task<bool> UpdateAsync(int id, SalleUpdateDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/salles/{id}", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/salles/{id}");
        return response.IsSuccessStatusCode;
    }
}
