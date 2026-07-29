// Ankany.Infrastructure/Services/SalleService.cs
using Ankany.Application.Entities;
using Ankany.Application.Services.Interfaces;
using Ankany.Infrastructure.Persistence;
using Ankany.Shared.Models.Dtos.Equipements;
using Ankany.Shared.Models.Dtos.Salles;
using Microsoft.EntityFrameworkCore;

namespace Ankany.Infrastructure.Services;

public class SalleService : ISalleService
{
    private readonly ApplicationDbContext _context;

    public SalleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SalleDto>> GetAllAsync(SalleFilterDto? filter = null)
    {
        var query = _context.Salles
            .Include(s => s.SalleEquipements)
                .ThenInclude(se => se.Equipement)
            .AsQueryable();

        if (filter is not null)
        {
            if (filter.CapaciteMin.HasValue)
                query = query.Where(s => s.Capacite >= filter.CapaciteMin.Value);

            if (!string.IsNullOrWhiteSpace(filter.Batiment))
                query = query.Where(s => s.Batiment == filter.Batiment);

            if (filter.DisponibleUniquement == true)
                query = query.Where(s => s.Disponible);

            if (filter.EquipementIds is { Count: > 0 })
            {
                foreach (var equipementId in filter.EquipementIds)
                {
                    query = query.Where(s => s.SalleEquipements.Any(se => se.EquipementId == equipementId));
                }
            }
        }

        var salles = await query.ToListAsync();
        return salles.Select(MapToDto).ToList();
    }

    public async Task<SalleDto?> GetByIdAsync(int id)
    {
        var salle = await _context.Salles
            .Include(s => s.SalleEquipements)
                .ThenInclude(se => se.Equipement)
            .FirstOrDefaultAsync(s => s.Id == id);

        return salle is null ? null : MapToDto(salle);
    }

    public async Task<SalleDto> CreateAsync(SalleCreateDto dto)
    {
        var salle = new Salle
        {
            Nom = dto.Nom,
            Capacite = dto.Capacite,
            Batiment = dto.Batiment,
            Disponible = dto.Disponible
        };

        foreach (var equipementId in dto.EquipementIds)
        {
            salle.SalleEquipements.Add(new SalleEquipement { EquipementId = equipementId });
        }

        _context.Salles.Add(salle);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(salle.Id))!;
    }

    public async Task<bool> UpdateAsync(int id, SalleUpdateDto dto)
    {
        var salle = await _context.Salles
            .Include(s => s.SalleEquipements)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (salle is null) return false;

        salle.Nom = dto.Nom;
        salle.Capacite = dto.Capacite;
        salle.Batiment = dto.Batiment;
        salle.Disponible = dto.Disponible;

        // Remplace les équipements existants par la nouvelle liste
        salle.SalleEquipements.Clear();
        foreach (var equipementId in dto.EquipementIds)
        {
            salle.SalleEquipements.Add(new SalleEquipement { SalleId = id, EquipementId = equipementId });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var salle = await _context.Salles.FindAsync(id);
        if (salle is null) return false;

        _context.Salles.Remove(salle);
        await _context.SaveChangesAsync();
        return true;
    }

    private static SalleDto MapToDto(Salle salle) => new()
    {
        Id = salle.Id,
        Nom = salle.Nom,
        Capacite = salle.Capacite,
        Batiment = salle.Batiment,
        Disponible = salle.Disponible,
        Equipements = salle.SalleEquipements
            .Select(se => new EquipementDto { Id = se.Equipement.Id, Nom = se.Equipement.Nom })
            .ToList()
    };
}