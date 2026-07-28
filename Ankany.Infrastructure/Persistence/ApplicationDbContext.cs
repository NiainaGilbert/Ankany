// Ankany.Infrastructure/Persistence/ApplicationDbContext.cs
using System.Reflection;
using Ankany.Application.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ankany.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Salle> Salles => Set<Salle>();
    public DbSet<Equipement> Equipements => Set<Equipement>();
    public DbSet<SalleEquipement> SalleEquipements => Set<SalleEquipement>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<IndisponibiliteSalle> IndisponibiliteSalles => Set<IndisponibiliteSalle>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // IMPORTANT: garde les mappings Identity (AspNetUsers, AspNetRoles...)

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}