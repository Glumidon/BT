using BloomTalent.Domain.Entities.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Catalogs
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="Technology"/> entity (e.g., technology, domain).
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
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(t => t.Name).IsUnique();

            builder.HasOne<Specialization>()
               .WithMany()
               .HasForeignKey(t => t.SpecializationId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
