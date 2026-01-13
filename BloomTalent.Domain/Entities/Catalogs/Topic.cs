using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Catalogs
{
    /// <summary>
    /// Represents a specific technology's topic.
    /// </summary>
    public class Topic : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the Tecnology.
        /// </summary>
        public Guid TechnologyId { get; private set; }

        /// <summary>
        /// Gets or sets the full name of the topic.
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        protected Topic() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new Technology
        /// </summary>
        internal static Topic Create(Guid technologyId, string name) => new Topic
        {
            TechnologyId = technologyId,
            Name = name
        };
    }
}
