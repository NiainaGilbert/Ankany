// Ankany.Infrastructure/Services/StatsService.cs
using Ankany.Application.Entities;
using Ankany.Application.Services.Interfaces;
using Ankany.Infrastructure.Persistence;
using Ankany.Shared.Models.Dtos.Stats;
using Microsoft.EntityFrameworkCore;

namespace Ankany.Infrastructure.Stats;

public class StatsService : IStatsService
{
    private const int HeuresOuverture = 8;   // hypothèse : 8h-18h
    private const int HeuresFermeture = 18;
    private const int CreneauxParJour = HeuresFermeture - HeuresOuverture; // 10 créneaux/jour, 1h chacun

    private readonly ApplicationDbContext _context;

    public StatsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StatsOverviewDto> GetOverviewAsync(StatsFilterDto filter)
    {
        var (debut, fin) = GetPeriode(filter);

        var reservations = await _context.Reservations
            .Include(r => r.Salle)
            .Where(r => r.Statut == StatutReservation.Acceptee
                     && r.Periode >= debut
                     && r.Periode < fin)
            .ToListAsync();

        var totalSalles = await _context.Salles.CountAsync();
        var joursOuvres = CompterJoursOuvres(debut, fin);
        var creneauxDisponibles = totalSalles * joursOuvres * CreneauxParJour;

        var tauxOccupation = creneauxDisponibles > 0
            ? (int)Math.Round(reservations.Count * 100.0 / creneauxDisponibles)
            : 0;

        var creneauPointe = CalculerCreneauPointe(reservations);

        var occupationParSalle = reservations
            .GroupBy(r => r.Salle.Nom)
            .Select(g => new RoomOccupancyDto
            {
                SalleNom = g.Key,
                Percent = joursOuvres * CreneauxParJour > 0
                    ? Math.Min(100, (int)Math.Round(g.Count() * 100.0 / (joursOuvres * CreneauxParJour)))
                    : 0
            })
            .OrderByDescending(r => r.Percent)
            .ToList();

        return new StatsOverviewDto
        {
            TauxOccupationPercent = tauxOccupation,
            TotalReservations = reservations.Count,
            CreneauPointe = creneauPointe,
            OccupationParSalle = occupationParSalle
        };
    }

    private static (DateTime debut, DateTime fin) GetPeriode(StatsFilterDto filter)
    {
        if (filter.Mois.HasValue && filter.Annee.HasValue)
        {
            var debut = new DateTime(filter.Annee.Value, filter.Mois.Value, 1);
            return (debut, debut.AddMonths(1));
        }

        // Pas de filtre = toute la période disponible
        return (DateTime.MinValue, DateTime.MaxValue);
    }

    private static int CompterJoursOuvres(DateTime debut, DateTime fin)
    {
        if (debut == DateTime.MinValue || fin == DateTime.MaxValue)
            return 30; // valeur par défaut raisonnable si pas de filtre de mois précis

        var jours = 0;
        for (var date = debut; date < fin; date = date.AddDays(1))
        {
            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                jours++;
        }
        return jours;
    }

    private static string CalculerCreneauPointe(List<Reservation> reservations)
    {
        if (reservations.Count == 0) return "N/A";

        var heurePic = reservations
            .GroupBy(r => r.Periode.Hour)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;

        return $"{heurePic:00}:00 - {(heurePic + 2):00}:00";
    }
}