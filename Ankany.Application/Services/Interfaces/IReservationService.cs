// Ankany.Application/Interfaces/IReservationService.cs
using Ankany.Shared.Models.Dtos.Reservations;
using Ankany.Application.Common;

namespace Ankany.Application.Services.Interfaces;
public interface IReservationService
{
    Task<ServiceResult<ReservationDto>> CreateAsync(Guid demandeurId, ReservationCreateDto dto);
    Task<ServiceResult<ReservationDto>> GetAsync(int id);
    Task<ServiceResult<List<ReservationDto>>> GetMineAsync(Guid demandeurId);
    Task<ServiceResult<List<ReservationDto>>> GetPendingAsync();
    Task<ServiceResult<List<ReservationDto>>> GetByStatutAsync(string statut);
    Task<ServiceResult<List<ReservationDto>>> GetPlanningAsync(PlanningRequestDto dto);
    Task<bool> ApproveAsync(int reservationId, Guid traitantId);
    Task<bool> RejectAsync(int reservationId, Guid traitantId, string motifRefus);
}