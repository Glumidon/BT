using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Catalogs
{
    /// <summary>
    /// Represents a technical or functional domain (e.g., 'Java Backend', 'UI/UX Design').
    /// </summary>
    public class Specialization : AggregateRoot
    {
        /// <summary>
        /// Gets or sets the full name of the specialization.
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Navigation property to the related Technologies
        /// </summary>
        private readonly List<Technology> _technologies = new();
        public IReadOnlyCollection<Technology> Technologies => _technologies.AsReadOnly();

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        protected Specialization() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create an new Specialization
        /// </summary>
        public static Specialization Create(string name) => new Specialization { Name = name };

        /// <summary>
        /// Method to add a new Technology to the current Specialization
        /// </summary>
        public void AddTechnology(string techName)
        {
            if (_technologies.Any(t => t.Name.Equals(techName, StringComparison.InvariantCultureIgnoreCase)))
                return;

            _technologies.Add(Technology.Create(Id, techName));
        }
    }
}
