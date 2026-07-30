// Ankany.Application/Services/Interfaces/IIndisponibiliteService.cs
using Ankany.Shared.Models.Dtos.Indisponibilites;

namespace Ankany.Application.Services.Interfaces;

public interface IIndisponibiliteService
{
    Task<List<IndisponibiliteDto>> GetBySalleAsync(int salleId);
    Task<IndisponibiliteDto> CreateAsync(Guid declareId, IndisponibiliteCreateDto dto);
    Task<bool> DeleteAsync(int id);
}