using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Identity
{
    /// <summary>
    /// Link between an User and their technical expertise.
    /// </summary>
    public sealed class UserTechnology : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the User.
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Gets or sets the foreign key to the Technology.
        /// </summary>
        public Guid TechnologyId { get; private set; }

        /// <summary>
        /// Gets or sets the technology's level of expertise.
        /// </summary>
        public EExpertiseLevel ExpertiseLevel { get; private set; }

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private UserTechnology() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new UserTechnology relationship.
        /// </summary>
        internal static UserTechnology Create(Guid userId, Guid technologyId, EExpertiseLevel level)
        {
            return new UserTechnology
            {
                UserId = userId,
                TechnologyId = technologyId,
                ExpertiseLevel = level
            };
        }

        /// <summary>
        /// Method to update the expertise level.
        /// </summary>
        internal void UpdateExpertise(EExpertiseLevel newLevel) => ExpertiseLevel = newLevel;
    }
}
