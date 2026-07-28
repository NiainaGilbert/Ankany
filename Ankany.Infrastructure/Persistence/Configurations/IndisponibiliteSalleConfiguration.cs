// Ankany.Infrastructure/Persistence/Configurations/IndisponibiliteSalleConfiguration.cs
using Ankany.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ankany.Infrastructure.Persistence.Configurations;

public class IndisponibiliteSalleConfiguration : IEntityTypeConfiguration<IndisponibiliteSalle>
{
    public void Configure(EntityTypeBuilder<IndisponibiliteSalle> builder)
    {
        builder.ToTable("IndisponibiliteSalles");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Periode)
            .IsRequired();

        builder.Property(i => i.Motif)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(i => i.Salle)
            .WithMany(s => s.Indisponibilites)
            .HasForeignKey(i => i.SalleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}