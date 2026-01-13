using Microsoft.EntityFrameworkCore;
using BloomTalent.Catalogs.Domain.Specializations;

namespace BloomTalent.Catalogs.Infrastructure.Persistence;

/// <summary>
/// The Read DbContext for the Catalogs Bounded Context.
/// Primarily used by Query Handlers for fast, read-only data access (No Tracking is default).
/// </summary>
public class CatalogsReadContext : DbContext
{
    public DbSet<Specialization> Specializations { get; set; } = null!;
    public DbSet<Technology> Technologies { get; set; } = null!;

    public CatalogsReadContext(DbContextOptions<CatalogsReadContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply the same basic schema configuration as WriteContext to ensure compatibility
        // Read Context often uses 'HasNoKey' for DTOs/Views, but for simple reference data, 
        // using standard entities with default NoTracking is acceptable.

        modelBuilder.Entity<Specialization>(builder =>
        {
            builder.ToTable("Specializations").HasKey(s => s.Id);
        });

        modelBuilder.Entity<Technology>(builder =>
        {
            builder.ToTable("Technologies").HasKey(t => t.Id);
            // Relationship setup is less critical here as queries often use simple joins/projections
        });

        base.OnModelCreating(modelBuilder);
    }
}