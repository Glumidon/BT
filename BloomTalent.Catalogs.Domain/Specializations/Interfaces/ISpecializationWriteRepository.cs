namespace BloomTalent.Catalogs.Domain.Specializations.Interfaces;

/// <summary>
/// Defines the write-side repository contract for the Specialization aggregate.
/// Handles commands that mutate the state of Specialization and its child entities (Technologies).
/// </summary>
public interface ISpecializationWriteRepository
{
    /// <summary>
    /// Adds a new Specialization aggregate to the persistence store.
    /// </summary>
    /// <param name="specialization">The Specialization instance to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(Specialization specialization, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a Specialization aggregate by its unique identifier.
    /// All dependent entities (Technologies) must be loaded to maintain the consistency boundary.
    /// </summary>
    /// <param name="id">The ID of the Specialization.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Specialization aggregate, or null if not found.</returns>
    Task<Specialization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves all changes made in the current Unit of Work (and publishes domain events).
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}