using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Catalogs.Domain.Specializations;

/// <summary>
/// Represents a broad domain of expertise (e.g., Backend, Mobile, Data).
/// This is an Aggregate Root, acting as the consistency boundary for technologies within it.
/// </summary>
public sealed class Specialization : AggregateRoot
{
    /// <summary>
    /// Gets the name of the specialization.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Internal backing field for EF Core collection navigation
    /// </summary>
    private readonly List<Technology> _technologies = [];

    /// <summary>
    /// Gets the technologies associated with this specialization (read-only view).
    /// </summary>
    public IReadOnlyCollection<Technology> Technologies => _technologies.AsReadOnly();

    /// <summary>
    /// Private constructor required for EF Core materialization
    /// </summary>
    private Specialization() : base() { }

    /// <summary>
    /// Factory method to create a new Specialization.
    /// </summary>
    /// <param name="name">The name of the specialization.</param>
    /// <returns>A new <see cref="Specialization"/> instance.</returns>
    public static Specialization Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Specialization name cannot be empty.", nameof(name));

        return new Specialization { Name = name };
    }

    /// <summary>
    /// Adds a new Technology to this specialization.
    /// </summary>
    /// <param name="technology">The Technology aggregate to add.</param>
    public void AddTechnology(Technology technology)
    {
        if (technology is null) throw new ArgumentNullException(nameof(technology));

        // Domain Rule: Ensure the technology is not already tracked by this specialization
        if (_technologies.Any(t => t.Name.Equals(technology.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Technology '{technology.Name}' already exists in this specialization.");

        _technologies.Add(technology);
    }
}