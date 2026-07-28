// Ankany.Infrastructure/Persistence/Configurations/ReservationConfiguration.cs
using Ankany.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ankany.Infrastructure.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Periode)
            .IsRequired();

        builder.Property(r => r.Statut)
            .IsRequired()
            .HasConversion<string>()   // enum stocké en texte lisible en BDD
            .HasMaxLength(20);

        builder.Property(r => r.Motif)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(r => r.MotifRefus)
            .HasMaxLength(500);

        builder.Property(r => r.DateCreation)
            .IsRequired();

        builder.HasOne(r => r.Salle)
            .WithMany(s => s.Reservations)
            .HasForeignKey(r => r.SalleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Demandeur et TraitePar sont déjà configurés côté ApplicationUserConfiguration
        // (HasForeignKey suffit ici, la relation inverse est définie là-bas)

        builder.HasIndex(r => new { r.SalleId, r.Periode });
    }
}