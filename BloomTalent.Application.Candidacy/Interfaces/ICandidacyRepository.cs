using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Domain.Core.Enums;
using BTEntities = BloomTalent.Domain.Core.Entities;

namespace BloomTalent.Application.Candidacy.Interfaces
{
    /// <summary>
    /// Interface for managing Candidacy entities and flow-related queries.
    /// This contract extends the generic repository pattern (<see cref="IRepository{T}"/>) with domain-specific operations essential for tracking the candidate's journey.
    /// </summary>
    public interface ICandidacyRepository : IRepository<BTEntities.Candidacy>, IPersistableRepository
    {
        /// <summary>
        /// Retrieves a candidacy along with all associated technologies and tests asynchronously.
        /// This method is typically used when the complete status and history of the candidacy is required.
        /// </summary>
        /// <param name="id">The unique identifier of the candidacy to retrieve.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation, containing the detailed <see cref="BTEntities.Candidacy"/> entity if found; otherwise, null.</returns>
        Task<BTEntities.Candidacy?> GetFullCandidacyDetailsAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves candidacies assigned to a specific recruiter, optionally filtered by status, asynchronously.
        /// </summary>
        /// <param name="recruiterId">The unique identifier of the recruiter.</param>
        /// <param name="status">The optional status of the candidacy to filter by (e.g., InProgress, Hired). If null, all candidacies are retrieved.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation, containing a collection of <see cref="BTEntities.Candidacy"/> entities assigned to the recruiter.</returns>
        Task<IEnumerable<BTEntities.Candidacy>> GetCandidaciesByRecruiterAsync(Guid recruiterId, ECandidacyStatus? status = null, CancellationToken cancellationToken = default);
    }
}
