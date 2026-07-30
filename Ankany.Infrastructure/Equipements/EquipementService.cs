// Ankany.Infrastructure/Services/EquipementService.cs
using Ankany.Application.Entities;
using Ankany.Application.Services.Interfaces;
using Ankany.Infrastructure.Persistence;
using Ankany.Shared.Models.Dtos.Equipements;
using Microsoft.EntityFrameworkCore;

namespace Ankany.Infrastructure.Equipements;

public class EquipementService : IEquipementService
{
    private readonly ApplicationDbContext _context;

    public EquipementService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EquipementDto>> GetAllAsync()
    {
        return await _context.Equipements
            .Select(e => new EquipementDto { Id = e.Id, Nom = e.Nom })
            .ToListAsync();
    }

    public async Task<EquipementDto> CreateAsync(EquipementCreateDto dto)
    {
        var equipement = new Equipement { Nom = dto.Nom };
        _context.Equipements.Add(equipement);
        await _context.SaveChangesAsync();

        return new EquipementDto { Id = equipement.Id, Nom = equipement.Nom };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var equipement = await _context.Equipements.FindAsync(id);
        if (equipement is null) return false;

        _context.Equipements.Remove(equipement);
        await _context.SaveChangesAsync();
        return true;
    }
}