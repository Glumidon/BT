using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Catalogs
{
    /// <summary>
    /// Stores feedback, explanation, and reference links for a topic.
    /// </summary>
    public class PedagogicalContent : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to a Topic.
        /// </summary>
        public Guid TopicId { get; private set; }

        /// <summary>
        /// Gets or sets the succinct explanation for the correct answer.
        /// </summary>
        public string CorrectExplanation { get; private set; } = string.Empty;

        /// <summary>
        /// Gets or sets the detailed explanation provided when a candidate answers incorrectly.
        /// </summary>
        public string DetailedIncorrectExplanation { get; private set; } = string.Empty;        

        /// <summary>
        /// Gets or sets the reference links (URLs) provided for further study, stored as a serialized string (e.g., JSON).
        /// </summary>
        public string? ReferenceLinksJson { get; private set; }

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        protected PedagogicalContent() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new PedagogicalContent
        /// </summary>
        internal static PedagogicalContent Create(
            Guid topicId, 
            string correctExplanation,
            string detailsIncorrectExplanation,
            string? referenceLinks = null
        ) => new PedagogicalContent
        {
            TopicId = topicId,
            CorrectExplanation = correctExplanation,
            DetailedIncorrectExplanation = detailsIncorrectExplanation,
            ReferenceLinksJson = referenceLinks
        };

        /// <summary>
        /// Method to update a PedagogicalContent
        /// </summary>
        public void Update(
            Guid topicId,
            string correctExplanation,
            string detailsIncorrectExplanation,
            string? referenceLinks
        ) 
        {
            TopicId = topicId;
            CorrectExplanation = correctExplanation;
            DetailedIncorrectExplanation = detailsIncorrectExplanation;
            ReferenceLinksJson = referenceLinks;
        }
    }
}
