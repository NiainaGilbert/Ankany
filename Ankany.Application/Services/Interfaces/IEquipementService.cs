// Ankany.Application/Interfaces/IEquipementService.cs
using Ankany.Shared.Models.Dtos.Equipements;

namespace Ankany.Application.Services.Interfaces;

public interface IEquipementService
{
    Task<List<EquipementDto>> GetAllAsync();
    Task<EquipementDto> CreateAsync(EquipementCreateDto dto);
    Task<bool> DeleteAsync(int id);
}