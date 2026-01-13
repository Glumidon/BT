using BloomTalent.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Identity
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="UserTechnology"/> entity.
    /// This configuration defines the primary key, indexing, property constraints, and relationships.
    /// </summary>
    public class UserTechnologyConfiguration : IEntityTypeConfiguration<UserTechnology>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="UserTechnology"/> entity type.</param>
        public void Configure(EntityTypeBuilder<UserTechnology> builder)
        {
            builder.ToTable("UserTechnologies");
            builder.HasKey(ut => ut.Id);
        }
    }
}
