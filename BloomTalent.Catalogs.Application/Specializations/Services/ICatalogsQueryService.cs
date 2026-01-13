using BloomTalent.Catalogs.Application.Specializations.Queries;

namespace BloomTalent.Catalogs.Application.Specializations.Services;

/// <summary>
/// Defines the contract for read-only data access specific to the Catalogs module.
/// This abstraction is defined in the Application layer and implemented in the Infrastructure layer,
/// adhering to the Dependency Inversion Principle.
/// </summary>
public interface ICatalogsQueryService
{
    /// <summary>
    /// Retrieves a list of all specializations and their technologies.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of Specialization DTOs.</returns>
    Task<IReadOnlyList<SpecializationDto>> GetAllSpecializationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific technology by its ID.
    /// </summary>
    /// <param name="technologyId">The ID of the technology.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Technology DTO, or null if not found.</returns>
    Task<TechnologyDto?> GetTechnologyByIdAsync(Guid technologyId, CancellationToken cancellationToken = default);
}