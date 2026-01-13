using BloomTalent.Domain.Entities.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Catalogs
{
    /// <summary>
    /// Configures the Entity Framework Core mapping for the <see cref="QcmTemplate"/> entity, which represents an item in the central question bank.
    /// </summary>
    public class QcmTemplateConfiguration : IEntityTypeConfiguration<QcmTemplate>
    {
        /// <summary>
        /// Configures the entity using the Fluent API.
        /// </summary>
        /// <param name="builder">The builder to be used to configure the <see cref="QcmTemplate"/> entity type.</param>
        public void Configure(EntityTypeBuilder<QcmTemplate> builder)
        {
            builder.ToTable("QcmTemplates");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(150);
            builder.Property(t => t.TimeAllocatedMinutes).IsRequired();
            builder.Property(t => t.TotalQuestions).IsRequired();
            builder.Property(t => t.EasyCount).IsRequired();
            builder.Property(t => t.MediumCount).IsRequired();
            builder.Property(t => t.HardCount).IsRequired();
            builder.Property(t => t.IsActive).IsRequired();
            builder.Property(t => t.CreatorId).IsRequired();

            builder.HasOne<Technology>()
                   .WithMany()
                   .HasForeignKey(t => t.TechnologyId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(q => q.Topics)
                   .WithOne()
                   .HasForeignKey(o => o.Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(q => q.Topics).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
