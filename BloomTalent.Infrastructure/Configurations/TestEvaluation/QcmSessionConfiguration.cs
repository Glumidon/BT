using BloomTalent.Domain.Entities.TestEvaluation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.TestEvaluation
{
    /// <summary>QcmSession
    /// Configures the Entity Framework Core mapping for the <see cref="QcmInstance"/> entity, which is a specific test taken by a candidate.
    /// </summary>
    public class QcmSessionConfiguration : IEntityTypeConfiguration<QcmSession>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="QcmSession"/> entity type.</param>
        public void Configure(EntityTypeBuilder<QcmSession> builder)
        {
            builder.ToTable("QcmSessions");
            builder.HasKey(s => s.Id);
            builder.Property(i => i.AccessToken).IsRequired();
            builder.HasIndex(i => i.AccessToken).IsUnique();

            builder.OwnsMany(s => s.Questions, a =>
            {
                a.ToTable("QcmAssignedQuestions");
                a.WithOwner().HasForeignKey("QcmSessionId");
                a.Property(x => x.QuestionId);
                a.Property(x => x.Order);
            });

            builder.Navigation(s => s.Questions).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
