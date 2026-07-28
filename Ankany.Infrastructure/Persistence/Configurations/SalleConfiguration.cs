// Ankany.Infrastructure/Persistence/Configurations/SalleConfiguration.cs
using Ankany.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ankany.Infrastructure.Persistence.Configurations;

public class SalleConfiguration : IEntityTypeConfiguration<Salle>
{
    public void Configure(EntityTypeBuilder<Salle> builder)
    {
        builder.ToTable("Salles");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Nom)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Batiment)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Capacite)
            .IsRequired();

        builder.Property(s => s.Disponible)
            .HasDefaultValue(true);

        builder.HasIndex(s => new { s.Nom, s.Batiment })
            .IsUnique(); // pas deux salles identiques dans le même bâtiment
    }
}