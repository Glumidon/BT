using BloomTalent.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Identity
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="UserAccount"/> entity.
    /// This configuration defines the primary key, indexing, property constraints, and relationships.
    /// </summary>
    public class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="UserAccount"/> entity type.</param>
        public void Configure(EntityTypeBuilder<UserAccount> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(255);
            builder.HasIndex(u => u.Email).IsUnique();

            builder.HasMany(u => u.Technologies)
                   .WithOne()
                   .HasForeignKey(ut => ut.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(u => u.Technologies).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
