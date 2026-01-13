using BloomTalent.Domain.Entities.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Catalogs
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="Specialization"/> entity (e.g., technology, domain).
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
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(s => s.Name).IsUnique();
        }
    }
}
