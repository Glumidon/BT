using BloomTalent.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Identity
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="CandidateAuthToken"/> entity.
    /// This configuration defines the primary key, indexing, property constraints, and relationships.
    /// </summary>
    public class CandidateAuthTokenConfiguration : IEntityTypeConfiguration<CandidateAuthToken>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="CandidateAuthToken"/> entity type.</param>
        public void Configure(EntityTypeBuilder<CandidateAuthToken> builder)
        {
            builder.ToTable("CandidateAuthTokens");
            builder.HasKey(t => t.Id);
            builder.HasIndex(t => t.TokenValue).IsUnique();
        }
    }
}
