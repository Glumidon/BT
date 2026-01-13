using BloomTalent.Domain.Entities.Identity;
using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Catalogs
{
    /// <summary>
    /// Represents a template for QCMs, defined by examiners.
    /// </summary>
    public sealed class QcmTemplate : AggregateRoot
    {
        /// <summary>
        /// Gets or sets the foreign key to the Technology.
        /// </summary>
        public Guid TechnologyId { get; private set; }

        /// <summary>
        /// Gets or sets the name of the model (e.g., "Java Backend - Senior").
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Gets or sets the expertise level of the candidate (e.g., 'Senior', 'Lead').
        /// </summary>
        public EExpertiseLevel TargetLevel { get; private set; }

        /// <summary>
        /// Gets or sets the standard time allocated for this model in minutes.
        /// </summary>
        public int TimeAllocatedMinutes { get; private set; }

        /// <summary>
        /// Gets or sets the total number of question.
        /// </summary>
        public int TotalQuestions { get; private set; }

        /// <summary>
        /// Gets or sets the number of easy question.
        /// </summary>
        public int EasyCount { get; private set; }

        /// <summary>
        /// Gets or sets the number of medium question.
        /// </summary>
        public int MediumCount { get; private set; }

        /// <summary>
        /// Gets or sets the of hard question.
        /// </summary>
        public int HardCount { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the template is active and can be used.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Gets or sets the foreign key to the User who created or last validated the template.
        /// </summary>
        public Guid CreatorId { get; private set; }

        /// <summary>
        /// Navigation property to specific Topics.
        /// </summary>
        private readonly List<Topic> _specificTopics = new();
        public IReadOnlyCollection<Topic> Topics => _specificTopics.AsReadOnly();

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private QcmTemplate() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new QcmTemplate.
        /// </summary>
        public static QcmTemplate Create(Guid techId, string name, EExpertiseLevel level, int allocatedTime, int easy, int med, int hard, Guid userId)
        {
            return new QcmTemplate
            {
                TechnologyId = techId,
                Name = name,
                TargetLevel = level,
                TimeAllocatedMinutes = allocatedTime,
                EasyCount = easy,
                MediumCount = med,
                HardCount = hard,
                TotalQuestions = easy + med + hard,
                IsActive = false,
                CreatorId = userId
            };
        }

        /// <summary>
        /// Method to add a specific Topic to focus on.
        /// </summary>
        public void AddTopic(Topic topic) => _specificTopics.Add(topic);

        /// <summary>
        /// Method to switch the active status on the template.
        /// </summary>
        /// <param name="isActive"></param>
        public void SetActive(bool isActive) => IsActive = isActive;
    }
}
