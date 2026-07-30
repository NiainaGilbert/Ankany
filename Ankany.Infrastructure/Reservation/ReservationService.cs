// Ankany.Infrastructure/Services/ReservationService.cs
using Ankany.Application.Common;
using Ankany.Application.Entities;
using Ankany.Application.Services.Interfaces;
using Ankany.Infrastructure.Persistence;
using Ankany.Shared.Models.Dtos.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Ankany.Infrastructure.Reservations;

public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailSenderService _emailSender;

    public ReservationService(ApplicationDbContext context, IEmailSenderService emailSender)
    {
        _context = context;
        _emailSender = emailSender;
    }

    public async Task<ServiceResult<ReservationDto>> CreateAsync(Guid demandeurId, ReservationCreateDto dto)
    {
        var salle = await _context.Salles.FindAsync(dto.SalleId);
        if (salle is null)
            return ServiceResult<ReservationDto>.Failure("Salle introuvable.");

        if (!salle.Disponible)
            return ServiceResult<ReservationDto>.Failure("Cette salle n'est pas disponible actuellement.");

        // Vérifie les indisponibilités déclarées sur cette période
        var indisponible = await _context.IndisponibiliteSalles
            .AnyAsync(i => i.SalleId == dto.SalleId && i.Periode == dto.Periode);

        if (indisponible)
            return ServiceResult<ReservationDto>.Failure("La salle est indisponible sur cette période.");

        // Vérifie les conflits avec une réservation déjà acceptée
        var conflit = await _context.Reservations
            .AnyAsync(r => r.SalleId == dto.SalleId
                        && r.Periode == dto.Periode
                        && r.Statut == StatutReservation.Acceptee);

        if (conflit)
            return ServiceResult<ReservationDto>.Failure("Ce créneau est déjà réservé.");

        var reservation = new Reservation
        {
            SalleId = dto.SalleId,
            DemandeurId = demandeurId,
            Periode = dto.Periode,
            Motif = dto.Motif,
            Statut = StatutReservation.EnAttente,
            DateCreation = DateTime.UtcNow
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        var result = await GetByIdInternalAsync(reservation.Id);
        return ServiceResult<ReservationDto>.Success(result!);
    }

    public async Task<ServiceResult<ReservationDto>> GetAsync(int id)
    {
        var dto = await GetByIdInternalAsync(id);
        if (dto is null)
            return ServiceResult<ReservationDto>.Failure("Réservation introuvable.");

        return ServiceResult<ReservationDto>.Success(dto);
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetMineAsync(Guid demandeurId)
    {
        var list = await _context.Reservations
            .Include(r => r.Salle)
            .Include(r => r.Demandeur)
            .Where(r => r.DemandeurId == demandeurId)
            .OrderByDescending(r => r.DateCreation)
            .Select(r => MapToDto(r))
            .ToListAsync();

        return ServiceResult<List<ReservationDto>>.Success(list);
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetPendingAsync()
    {
        return await GetByStatutAsync(StatutReservation.EnAttente.ToString());
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetByStatutAsync(string statut)
    {
        if (!Enum.TryParse<StatutReservation>(statut, true, out var statutEnum))
            return ServiceResult<List<ReservationDto>>.Failure($"Statut '{statut}' invalide.");

        var list = await _context.Reservations
            .Include(r => r.Salle)
            .Include(r => r.Demandeur)
            .Where(r => r.Statut == statutEnum)
            .OrderByDescending(r => r.DateCreation)
            .Select(r => MapToDto(r))
            .ToListAsync();

        return ServiceResult<List<ReservationDto>>.Success(list);
    }

    public async Task<ServiceResult<List<ReservationDto>>> GetPlanningAsync(PlanningRequestDto dto)
    {
        var query = _context.Reservations
            .Include(r => r.Salle)
            .Include(r => r.Demandeur)
            .Where(r => r.Periode >= dto.DateDebut
                     && r.Periode <= dto.DateFin
                     && r.Statut == StatutReservation.Acceptee)
            .AsQueryable();

        if (dto.SalleId.HasValue)
            query = query.Where(r => r.SalleId == dto.SalleId.Value);

        var list = await query
            .OrderBy(r => r.Periode)
            .Select(r => MapToDto(r))
            .ToListAsync();

        return ServiceResult<List<ReservationDto>>.Success(list);
    }

    public async Task<bool> ApproveAsync(int reservationId, Guid traitantId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Salle)
            .Include(r => r.Demandeur)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation is null) return false;

        reservation.Statut = StatutReservation.Acceptee;
        reservation.TraiteParId = traitantId;
        reservation.DateDecision = DateTime.UtcNow;

        await CreateNotificationAsync(reservation, "Votre réservation a été acceptée.");

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectAsync(int reservationId, Guid traitantId, string motifRefus)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Salle)
            .Include(r => r.Demandeur)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation is null) return false;

        reservation.Statut = StatutReservation.Refusee;
        reservation.TraiteParId = traitantId;
        reservation.MotifRefus = motifRefus;
        reservation.DateDecision = DateTime.UtcNow;

        await CreateNotificationAsync(reservation, $"Votre réservation a été refusée. Motif : {motifRefus}");

        await _context.SaveChangesAsync();
        return true;
    }

    private async Task CreateNotificationAsync(Reservation reservation, string contenu)
    {
        var notification = new Notification
        {
            ReservationId = reservation.Id,
            DestinataireId = reservation.DemandeurId,
            Contenu = contenu,
            DateEnvoi = DateTime.UtcNow
        };

        try
        {
            await _emailSender.SendEmailAsync(
                reservation.Demandeur.Email!,
                "Ankany - Mise à jour de votre réservation",
                $"<p>{contenu}</p><p>Salle : {reservation.Salle.Nom}</p>");

            notification.EnvoyeAvecSucces = true;
        }
        catch
        {
            notification.EnvoyeAvecSucces = false;
        }

        _context.Notifications.Add(notification);
    }

    private async Task<ReservationDto?> GetByIdInternalAsync(int id)
    {
        return await _context.Reservations
            .Include(r => r.Salle)
            .Include(r => r.Demandeur)
            .Where(r => r.Id == id)
            .Select(r => MapToDto(r))
            .FirstOrDefaultAsync();
    }

    private static ReservationDto MapToDto(Reservation r) => new()
    {
        Id = r.Id,
        SalleId = r.SalleId,
        SalleNom = r.Salle.Nom,
        DemandeurId = r.DemandeurId.ToString(),
        DemandeurEmail = r.Demandeur.Email ?? string.Empty,
        Periode = r.Periode,
        Statut = r.Statut.ToString(),
        Motif = r.Motif,
        MotifRefus = r.MotifRefus,
        DateCreation = r.DateCreation,
        DateDecision = r.DateDecision
    };
}