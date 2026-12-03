using Microsoft.EntityFrameworkCore;
using prueba_tecnica.Models;

namespace prueba_tecnica.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Tables
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Lease> Leases => Set<Lease>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
    public DbSet<Visit> Visits => Set<Visit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Property - Unit (1:N)
        modelBuilder.Entity<Property>()
            .HasMany(p => p.Units)
            .WithOne(u => u.Property)
            .HasForeignKey(u => u.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique unit number within a property
        modelBuilder.Entity<Unit>()
            .HasIndex(u => new { u.PropertyId, u.Number })
            .IsUnique();

        // Tenant - Lease (1:N)
        modelBuilder.Entity<Tenant>()
            .HasMany(t => t.Leases)
            .WithOne(l => l.Tenant)
            .HasForeignKey(l => l.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unit - Lease (1:N)
        modelBuilder.Entity<Unit>()
            .HasMany(u => u.Leases)
            .WithOne(l => l.Unit)
            .HasForeignKey(l => l.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique tenant email
        modelBuilder.Entity<Tenant>()
            .HasIndex(t => t.Email)
            .IsUnique();

        // Lease configuration
        modelBuilder.Entity<Lease>(entity =>
        {
            entity.Property(l => l.MonthlyRent)
                .HasPrecision(18, 2);

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_Leases_MonthlyRent_NonNegative",
                    "[MonthlyRent] >= 0"));
        });

        // Technician - MaintenanceRequest (1:N)
        modelBuilder.Entity<Technician>()
            .HasMany(t => t.AssignedRequests)
            .WithOne(r => r.AssignedTechnician)
            .HasForeignKey(r => r.AssignedTechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        // Tenant - MaintenanceRequest (1:N)
        modelBuilder.Entity<Tenant>()
            .HasMany(t => t.MaintenanceRequests)
            .WithOne(r => r.ReportedByTenant)
            .HasForeignKey(r => r.ReportedByTenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unit - MaintenanceRequest (1:N)
        modelBuilder.Entity<Unit>()
            .HasMany(u => u.MaintenanceRequests)
            .WithOne(r => r.Unit)
            .HasForeignKey(r => r.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        // MaintenanceRequest - Visit (1:N)
        modelBuilder.Entity<MaintenanceRequest>()
            .HasMany(r => r.Visits)
            .WithOne(v => v.MaintenanceRequest)
            .HasForeignKey(v => v.MaintenanceRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        // Technician - Visit (1:N)
        modelBuilder.Entity<Technician>()
            .HasMany(t => t.Visits)
            .WithOne(v => v.Technician)
            .HasForeignKey(v => v.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        // Visit configuration
        modelBuilder.Entity<Visit>(entity =>
        {
            entity.Property(v => v.Cost)
                .HasPrecision(18, 2);

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_Visits_Cost_NonNegative",
                    "[Cost] >= 0"));
        });
    }
}
