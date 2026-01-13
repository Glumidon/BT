using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Domain.Core.Entities;

namespace BloomTalent.Application.Testing.Interfaces
{
    /// <summary>
    /// Interface for managing the specific QCM instance taken by a candidate.
    /// This repository extends the generic persistence contract (<see cref="IRepository{T}"/>) with domain-specific operations related to the candidate's test session and results.
    /// </summary>
    public interface IQcmInstanceRepository : IRepository<QcmInstance>
    {
        /// <summary>
        /// Retrieves a QCM instance based on the secure, auto-authenticating access token asynchronously.
        /// This method is critical for candidate authentication and initiating the test session.
        /// </summary>
        /// <param name="accessToken">The unique, short-lived access token assigned to the QCM instance.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{QcmInstance}"/> representing the asynchronous operation, containing the <see cref="QcmInstance"/> entity if the token is valid; otherwise, null.</returns>
        Task<QcmInstance?> GetByAccessTokenAsync(Guid accessToken, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the submitted responses for a specific QCM instance asynchronously.
        /// This method is typically used during scoring or result analysis.
        /// </summary>
        /// <param name="instanceId">The unique identifier of the QCM instance.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{IEnumerable{CandidateResponseQcm}}"/> representing the asynchronous operation, containing a collection of the candidate's responses for the QCM instance.</returns>
        Task<IEnumerable<CandidateResponseQcm>> GetResponsesByInstanceIdAsync(Guid instanceId, CancellationToken cancellationToken = default);
    }
}
