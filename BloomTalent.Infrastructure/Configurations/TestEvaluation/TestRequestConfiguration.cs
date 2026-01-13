using BloomTalent.Domain.Entities.TestEvaluation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.TestEvaluation
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="TestRequest"/> entity.
    /// </summary>
    public class TestRequestConfiguration : IEntityTypeConfiguration<TestRequest>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="TestRequest"/> entity type.</param>
        public void Configure(EntityTypeBuilder<TestRequest> builder)
        {
            builder.ToTable("TestRequests");
            builder.HasKey(tr => tr.Id);
            builder.Property(tr => tr.CandidateId).IsRequired();
            builder.Property(tr => tr.RecruiterNotes).IsRequired();
            builder.Property(tr => tr.TechnologyId).IsRequired();
            builder.Property(tr => tr.CreatedAt).IsRequired();
            builder.Property(tr => tr.RecruiterNotes).HasMaxLength(2000);
            builder.Property(tr => tr.FinalConclusion).HasMaxLength(4000);

            // Relations 1-1 avec les phases du test
            builder.HasOne(tr => tr.QcmSession)
                   .WithOne()
                   .HasForeignKey<QcmSession>(s => s.TestRequestId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(tr => tr.TechnicalInterview)
                   .WithOne()
                   .HasForeignKey<TechnicalInterview>(i => i.TestRequestId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
