// Ankany.Infrastructure/Persistence/Configurations/SalleEquipementConfiguration.cs
using Ankany.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ankany.Infrastructure.Persistence.Configurations;

public class SalleEquipementConfiguration : IEntityTypeConfiguration<SalleEquipement>
{
    public void Configure(EntityTypeBuilder<SalleEquipement> builder)
    {
        builder.ToTable("Salle_Equipement");

        builder.HasKey(se => new { se.SalleId, se.EquipementId }); // clé composite

        builder.HasOne(se => se.Salle)
            .WithMany(s => s.SalleEquipements)
            .HasForeignKey(se => se.SalleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(se => se.Equipement)
            .WithMany(e => e.SalleEquipements)
            .HasForeignKey(se => se.EquipementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}