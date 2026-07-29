// Ankany.Application/Interfaces/ISalleService.cs
using Ankany.Shared.Models.Dtos.Salles;

namespace Ankany.Application.Services.Interfaces;

public interface ISalleService
{
    Task<List<SalleDto>> GetAllAsync(SalleFilterDto? filter = null);
    Task<SalleDto?> GetByIdAsync(int id);
    Task<SalleDto> CreateAsync(SalleCreateDto dto);
    Task<bool> UpdateAsync(int id, SalleUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}