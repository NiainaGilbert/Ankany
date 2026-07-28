// Ankany.Infrastructure/Persistence/Configurations/EquipementConfiguration.cs
using Ankany.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ankany.Infrastructure.Persistence.Configurations;

public class EquipementConfiguration : IEntityTypeConfiguration<Equipement>
{
    public void Configure(EntityTypeBuilder<Equipement> builder)
    {
        builder.ToTable("Equipements");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nom)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(e => e.Nom)
            .IsUnique();
    }
}