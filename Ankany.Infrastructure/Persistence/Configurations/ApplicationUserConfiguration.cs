// Ankany.Infrastructure/Persistence/Configurations/ApplicationUserConfiguration.cs
using Ankany.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ankany.Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.DateCreation)
            .IsRequired();

        builder.Property(u => u.CompteActif)
            .HasDefaultValue(true);

        // Une réservation demandée par cet utilisateur
        builder.HasMany(u => u.ReservationsDemandees)
            .WithOne(r => r.Demandeur)
            .HasForeignKey(r => r.DemandeurId)
            .OnDelete(DeleteBehavior.Restrict);

        // Réservations traitées (validées/refusées) par cet utilisateur (ex: admin)
        builder.HasMany(u => u.ReservationsTraitees)
            .WithOne(r => r.TraitePar)
            .HasForeignKey(r => r.TraiteParId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Notifications)
            .WithOne(n => n.Destinataire)
            .HasForeignKey(n => n.DestinataireId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.IndisponibilitesDeclarees)
            .WithOne(i => i.Declare)
            .HasForeignKey(i => i.DeclareId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}