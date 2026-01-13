using BloomTalent.Catalogs.Domain.Specializations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Catalogs.Infrastructure.Configurations;

/// <summary>
/// Configures the Entity Framework Core mapping for the <see cref="Specialization"/> aggragate root.
/// </summary>
public class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
{
    /// <summary>
    /// Configures the entity using the Fluent API.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="Specialization"/> entity type.</param>
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        builder.ToTable("Specializations");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(100).IsRequired();

        // 2. Configure the Technology Entity (Composition of the Aggregate)
        builder.HasMany(s => s.Technologies)
               .WithOne() // Owned by Specialization (or simple FK)
               .HasForeignKey(t => t.SpecializationId)
               .OnDelete(DeleteBehavior.Cascade); // Deleting Specialization deletes Technologies
    }
}
