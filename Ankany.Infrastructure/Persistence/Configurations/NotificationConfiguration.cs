// Ankany.Infrastructure/Persistence/Configurations/NotificationConfiguration.cs
using Ankany.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ankany.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Contenu)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(n => n.DateEnvoi)
            .IsRequired();

        builder.Property(n => n.EnvoyeAvecSucces)
            .HasDefaultValue(false);

        builder.HasOne(n => n.Reservation)
            .WithMany(r => r.Notifications)
            .HasForeignKey(n => n.ReservationId)
            .OnDelete(DeleteBehavior.Cascade); // pas de notif orpheline si la réservation est supprimée
    }
}