using BloomTalent.Domain.Entities.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloomTalent.Infrastructure.Configurations.Catalogs
{
    /// <summary>
    /// Configuration for the PedagogicalContent entity, modeling the 1-to-1 dependent relationship with Question.
    /// </summary>
    public class PedagogicalContentConfiguration : IEntityTypeConfiguration<PedagogicalContent>
    {
        public void Configure(EntityTypeBuilder<PedagogicalContent> builder)
        {
            builder.ToTable("PedagogicalContents");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.TopicId).IsRequired();
            builder.Property(p => p.CorrectExplanation).IsRequired().HasMaxLength(2000);
            builder.Property(p => p.DetailedIncorrectExplanation).IsRequired().HasMaxLength(4000);
            builder.Property(p => p.ReferenceLinksJson).IsRequired(false).HasMaxLength(4000);
        }
    }
}
