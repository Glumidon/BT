using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Domain.Core.Entities;

namespace BloomTalent.Application.Testing.Interfaces
{
    /// <summary>
    /// Interface for managing the central Question bank.
    /// This contract extends the generic repository pattern (<see cref="IRepository{T}"/>) with domain-specific queries related to question retrieval and filtering.
    /// </summary>
    public interface IQuestionRepository : IRepository<Question>
    {
        /// <summary>
        /// Retrieves questions filtered by specialization/technology and difficulty level asynchronously.
        /// This method is typically used to build quizzes or exams based on specific criteria.
        /// </summary>
        /// <param name="specializationId">The unique identifier of the specialization (technology) to filter by.</param>
        /// <param name="difficultyLevel">The difficulty level (e.g., "Easy", "Medium", "Hard") to filter by.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{IEnumerable{Question}}"/> representing the asynchronous operation, containing a collection of filtered <see cref="Question"/> entities.</returns>
        Task<IEnumerable<Question>> GetFilteredQuestionsAsync(Guid specializationId, string difficultyLevel, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a question along with its options and pedagogical content (used primarily for examiner editing or detailed viewing).
        /// </summary>
        /// <param name="questionId">The unique identifier of the question to retrieve.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Question}"/> representing the asynchronous operation, containing the detailed <see cref="Question"/> entity if found; otherwise, null.</returns>
        Task<Question?> GetQuestionDetailsAsync(Guid questionId, CancellationToken cancellationToken = default);
    }
}
