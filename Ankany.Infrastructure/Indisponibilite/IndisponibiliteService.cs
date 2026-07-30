// Ankany.Infrastructure/Services/IndisponibiliteService.cs
using Ankany.Application.Entities;
using Ankany.Application.Services.Interfaces;
using Ankany.Infrastructure.Persistence;
using Ankany.Shared.Models.Dtos.Indisponibilites;
using Microsoft.EntityFrameworkCore;

namespace Ankany.Infrastructure.Indisponibilite;

public class IndisponibiliteService : IIndisponibiliteService
{
    private readonly ApplicationDbContext _context;

    public IndisponibiliteService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<IndisponibiliteDto>> GetBySalleAsync(int salleId)
    {
        return await _context.IndisponibiliteSalles
            .Include(i => i.Salle)
            .Include(i => i.Declare)
            .Where(i => i.SalleId == salleId)
            .OrderBy(i => i.Periode)
            .Select(i => MapToDto(i))
            .ToListAsync();
    }

    public async Task<IndisponibiliteDto> CreateAsync(Guid declareId, IndisponibiliteCreateDto dto)
    {
        var indisponibilite = new IndisponibiliteSalle
        {
            SalleId = dto.SalleId,
            DeclareId = declareId,
            Periode = dto.Periode,
            Motif = dto.Motif
        };

        _context.IndisponibiliteSalles.Add(indisponibilite);
        await _context.SaveChangesAsync();

        var created = await _context.IndisponibiliteSalles
            .Include(i => i.Salle)
            .Include(i => i.Declare)
            .FirstAsync(i => i.Id == indisponibilite.Id);

        return MapToDto(created);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var indisponibilite = await _context.IndisponibiliteSalles.FindAsync(id);
        if (indisponibilite is null) return false;

        _context.IndisponibiliteSalles.Remove(indisponibilite);
        await _context.SaveChangesAsync();
        return true;
    }

    private static IndisponibiliteDto MapToDto(IndisponibiliteSalle i) => new()
    {
        Id = i.Id,
        SalleId = i.SalleId,
        SalleNom = i.Salle.Nom,
        DeclareParEmail = i.Declare.Email ?? string.Empty,
        Periode = i.Periode,
        Motif = i.Motif
    };
}