using BloomTalent.Catalogs.Domain.Specializations;
using BloomTalent.Catalogs.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Catalogs.Infrastructure.Persistence;

/// <summary>
/// The Write DbContext for the Catalogs Bounded Context.
/// It is focused on managing the Specialization aggregate root and maintaining its transactional consistency.
/// </summary>
public class CatalogsWriteContext : DbContext
{
    public DbSet<Specialization> Specializations { get; set; } = null!;
    public DbSet<Technology> Technologies { get; set; } = null!;

    public CatalogsWriteContext(DbContextOptions<CatalogsWriteContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogsWriteContext).Assembly);

        // Seed Initial Data (Crucial for the first pass)
        SeedData(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var backendId = Guid.NewGuid();
        var frontendId = Guid.NewGuid();

        modelBuilder.Entity<Specialization>().HasData(
            new { Id = backendId, Name = "Backend Development" },
            new { Id = frontendId, Name = "Frontend Development" }
        );

        modelBuilder.Entity<Technology>().HasData(
            // Backend Technologies
            new { Id = Guid.NewGuid(), Name = "C#/.NET", SpecializationId = backendId },
            new { Id = Guid.NewGuid(), Name = "Java/Spring", SpecializationId = backendId },
            new { Id = Guid.NewGuid(), Name = "PHP/Sympony", SpecializationId = backendId },
            // Frontend Technologies
            new { Id = Guid.NewGuid(), Name = "React", SpecializationId = frontendId },
            new { Id = Guid.NewGuid(), Name = "Angular", SpecializationId = frontendId },
            new { Id = Guid.NewGuid(), Name = "Vue.js", SpecializationId = frontendId }
        );
    }
}