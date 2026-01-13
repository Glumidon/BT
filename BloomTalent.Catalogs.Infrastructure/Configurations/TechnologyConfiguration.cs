using BloomTalent.Catalogs.Domain.Specializations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Catalogs.Infrastructure.Configurations;

/// <summary>
/// Configures the Entity Framework Core mapping for the <see cref="Technology"/> aggragate root.
/// </summary>
public class TechnologyConfiguration : IEntityTypeConfiguration<Technology>
{
    /// <summary>
    /// Configures the entity using the Fluent API.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="Technology"/> entity type.</param>
    public void Configure(EntityTypeBuilder<Technology> builder)
    {
        builder.ToTable("Technologies");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(150);
        builder.HasIndex(s => s.Name).IsUnique();
    }
}