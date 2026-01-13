using BloomTalent.Domain.Entities.TestEvaluation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.TestEvaluation
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="TechnicalInterview"/> entity.
    /// This entity represents the details specific to a technical interview, linked to a <see cref="TestRequest"/>.
    /// </summary>
    public class TechnicalInterviewConfiguration : IEntityTypeConfiguration<TechnicalInterview>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="TechnicalInterview"/> entity type.</param>
        public void Configure(EntityTypeBuilder<TechnicalInterview> builder)
        {
            builder.ToTable("TechnicalInterviews");
            builder.HasKey(ti => ti.Id);
            builder.Property(ti => ti.TestRequestId).IsRequired();
            builder.Property(ti => ti.ExaminerId).IsRequired();
            builder.Property(ti => ti.ScheduledAt).IsRequired();
            builder.Property(ti => ti.Score).HasPrecision(5, 2);

            builder.OwnsMany(ti => ti.Questions, a =>
            {
                a.ToTable("InterviewAssignedQuestions");
                a.WithOwner().HasForeignKey("TechnicalInterviewId");
            }).Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(ti => ti.Answers)
                   .WithOne()
                   .HasForeignKey(a => a.TechnicalInterviewId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(ti => ti.Answers).Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
