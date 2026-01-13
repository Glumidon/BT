using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Domain.Core.Entities;

namespace BloomTalent.Application.Testing.Interfaces
{
    /// <summary>
    /// Interface for managing reusable QCM templates (or models).
    /// This repository extends the generic persistence contract (<see cref="IRepository{T}"/>) with domain-specific operations for retrieving QCM templates and their content.
    /// </summary>
    public interface IQcmModelRepository : IRepository<QcmModel>
    {
        /// <summary>
        /// Retrieves a QCM model including its full list of associated questions asynchronously.
        /// This method is typically used when the complete structure of the QCM model is required (e.g., for duplication or editing).
        /// </summary>
        /// <param name="modelId">The unique identifier of the QCM model to retrieve.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{QcmModel}"/> representing the asynchronous operation, containing the <see cref="QcmModel"/> entity with loaded questions if found; otherwise, null.</returns>
        Task<QcmModel?> GetModelWithQuestionsAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
