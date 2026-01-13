using BloomTalent.Domain.Entities.TestEvaluation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.TestEvaluation
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="InterviewRating"/> entity.
    /// This entity stores individual rating scores based on specific criteria for an interview.
    /// </summary>
    public class InterviewRatingConfiguration : IEntityTypeConfiguration<InterviewRating>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="InterviewRating"/> entity type.</param>
        public void Configure(EntityTypeBuilder<InterviewRating> builder)
        {
            builder.ToTable("InterviewRatings");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.TechnicalInterviewId).IsRequired();
            builder.Property(r => r.QuestionId).IsRequired();
            builder.Property(r => r.Level).IsRequired();
        }
    }
}
