using BloomTalent.Domain.Entities.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Catalogs
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="Question"/> entity, which represents an item in the central question bank.
    /// </summary>
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="Question"/> entity type.</param>
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.ToTable("Questions");
            builder.HasKey(q => q.Id);

            builder.HasOne<PedagogicalContent>()
                   .WithMany()
                   .HasForeignKey(q => q.PedagogicalContentId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(q => q.Options)
                   .WithOne()
                   .HasForeignKey(o => o.QuestionId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(q => q.Options).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
