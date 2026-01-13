using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Catalogs.Domain.Specializations;

/// <summary>
/// Represents a specific technical skill or tool (e.g., C#, React, Azure).
/// This is treated as an Aggregate Root in itself to allow for direct referencing across the application, simplifying external module dependencies.
/// </summary>
public sealed class Technology : AggregateRoot
{
    /// <summary>
    /// Gets the name of the technology.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the foreign key referencing the parent <see cref="Specialization"/> aggregate.
    /// </summary>
    public Guid SpecializationId { get; private set; }

    /// <summary>
    /// Private constructor required for EF Core materialization
    /// </summary>
    private Technology() : base() { }

    /// <summary>
    /// Factory method to create a new Technology instance.
    /// </summary>
    /// <param name="name">The name of the technology.</param>
    /// <param name="specializationId">The ID of the parent specialization.</param>
    /// <returns>A new <see cref="Technology"/> instance.</returns>
    public static Technology Create(string name, Guid specializationId)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Technology name cannot be empty.", nameof(name));
        if (specializationId == Guid.Empty) throw new ArgumentException("Specialization ID cannot be empty.", nameof(specializationId));

        return new Technology { Name = name, SpecializationId = specializationId };
    }

    /// <summary>
    /// Method to update the technology's name.
    /// </summary>
    /// <param name="newName">The new name.</param>
    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("New name cannot be empty.", nameof(newName));

        Name = newName;
    }
}