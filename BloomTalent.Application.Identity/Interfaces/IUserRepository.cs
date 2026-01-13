using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Domain.Core.Entities;

namespace BloomTalent.Application.Identity.Interfaces
{
    /// <summary>
    /// Interface for managing User entities and specific identity-related queries.
    /// This interface extends the generic repository pattern with domain-specific user retrieval methods.
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Retrieves a user entity by their unique email address.
        /// </summary>
        /// <param name="email">The unique email address of the user to retrieve.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{User}"/> representing the asynchronous operation, containing the <see cref="User"/> entity if found; otherwise, null.</returns>
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves an examiner along with their associated specializations for evaluation.
        /// </summary>
        /// <param name="userId">The unique identifier of the examiner (User) to retrieve.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{User}"/> representing the asynchronous operation, containing the <see cref="User"/> entity with specializations if found; otherwise, null.</returns>
        Task<User?> GetExaminerWithSpecializationsAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all examiners who are experts in a specific specialization.
        /// </summary>
        /// <param name="specializationId">The unique identifier of the specialization.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{IEnumerable{User}}"/> representing the asynchronous operation, containing a collection of <see cref="User"/> entities.</returns>
        Task<IEnumerable<User>> GetExaminersBySpecializationAsync(Guid specializationId, CancellationToken cancellationToken = default);
    }    
}