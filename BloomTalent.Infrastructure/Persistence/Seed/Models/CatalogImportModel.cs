namespace BloomTalent.Infrastructure.Persistence.Seed.Models
{
    internal class CatalogImportModel
    {
        IEnumerable<SpecializationImportModel> Specializations { get; set; }
    }

    internal class SpecializationImportModel
    {
        public string Name { get; set; } = string.Empty;
        public IEnumerable<TechnologyImportModel> Technologies { get; set; } = Enumerable.Empty<TechnologyImportModel>();
    }

    internal class TechnologyImportModel
    {
        public string Name { get; set; } = string.Empty;
        public IEnumerable<TopicImportModel> Topics { get; set; } = Enumerable.Empty<TopicImportModel>();
    }

    internal class TopicImportModel
    {
        public string Name { get; set; }
        public IEnumerable<PedagogicalContentImportModel> PedagogicalContents { get; set; } = Enumerable.Empty<PedagogicalContentImportModel>();
        public IEnumerable<QuestionImportModel> Questions { get; set; } = Enumerable.Empty<QuestionImportModel>();
    }

    internal class QuestionImportModel
    {
    }

    internal class PedagogicalContentImportModel
    {
        public string Name { get; set; } = string.Empty;
    }
}
