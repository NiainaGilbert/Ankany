using System.Net.Http.Json;
using Ankany.Application.Common;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Reservations;

namespace Ankany.Client.Services;

public class ClientReservationService : IReservationService
{
    private readonly HttpClient _httpClient;

    public ClientReservationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ServiceResult<ReservationDto>> CreateAsync(Guid demandeurId, ReservationCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/reservations", dto);
        if (!response.IsSuccessStatusCode)
        {
            return ServiceResult<ReservationDto>.Failure("Unable to create reservation.");
        }

        var data = await response.Content.ReadFromJsonAsync<ReservationDto>();
        return data is null
            ? ServiceResult<ReservationDto>.Failure("Server returned invalid reservation data.")
            : ServiceResult<ReservationDto>.Success(data);
    }

    public Task<ServiceResult<ReservationDto>> GetAsync(int id)
    {
        throw new NotImplementedException("Get by id is not supported by the current API routes.");
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetMineAsync(Guid demandeurId)
    {
        var result = await _httpClient.GetFromJsonAsync<List<ReservationDto>>("api/reservations/mine");
        return result is null
            ? ServiceResult<List<ReservationDto>>.Failure("Unable to retrieve reservations.")
            : ServiceResult<List<ReservationDto>>.Success(result);
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetPendingAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<ReservationDto>>("api/reservations/pending");
        return result is null
            ? ServiceResult<List<ReservationDto>>.Failure("Unable to retrieve pending reservations.")
            : ServiceResult<List<ReservationDto>>.Success(result);
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetByStatutAsync(string statut)
    {
        var response = await _httpClient.GetAsync($"api/reservations?statut={Uri.EscapeDataString(statut)}");
        if (!response.IsSuccessStatusCode)
        {
            return ServiceResult<List<ReservationDto>>.Failure("Unable to retrieve reservations by statut.");
        }

        var result = await response.Content.ReadFromJsonAsync<List<ReservationDto>>();
        return result is null
            ? ServiceResult<List<ReservationDto>>.Failure("Unable to deserialize reservations.")
            : ServiceResult<List<ReservationDto>>.Success(result);
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetPlanningAsync(PlanningRequestDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/reservations/planning", dto);
        if (!response.IsSuccessStatusCode)
        {
            return ServiceResult<List<ReservationDto>>.Failure("Unable to retrieve planning.");
        }

        var result = await response.Content.ReadFromJsonAsync<List<ReservationDto>>();
        return result is null
            ? ServiceResult<List<ReservationDto>>.Failure("Unable to deserialize planning results.")
            : ServiceResult<List<ReservationDto>>.Success(result);
    }

    public async Task<bool> ApproveAsync(int reservationId, Guid traitantId)
    {
        var response = await _httpClient.PatchAsync($"api/reservations/{reservationId}/approve", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RejectAsync(int reservationId, Guid traitantId, string motifRefus)
    {
        var response = await _httpClient.PatchAsJsonAsync($"api/reservations/{reservationId}/reject", new { MotifRefus = motifRefus });
        return response.IsSuccessStatusCode;
    }
}
