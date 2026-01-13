using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Catalogs
{
    /// <summary>
    /// Represents a specific technology for a technical or functional domain.
    /// </summary>
    public class Technology : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the Specialization.
        /// </summary>
        public Guid SpecializationId { get; private set; }

        /// <summary>
        /// Gets or sets the full name of the technology.
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        protected Technology() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new Technology
        /// </summary>
        /// <param name="specializationId">The foreign key to the related Specialization</param>
        /// <param name="name">The name of the new Technology</param>
        internal static Technology Create(Guid specializationId, string name) => new Technology
        {
            SpecializationId = specializationId,
            Name = name
        };
    }
}
