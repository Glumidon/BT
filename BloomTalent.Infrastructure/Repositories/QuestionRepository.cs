using BloomTalent.Application.Testing.Interfaces;
using BloomTalent.Domain.Core.Entities;
using BloomTalent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Repositories
{
    /// <summary>
    /// Concrete repository for the Question bank, providing filtered and detailed retrieval operations.
    /// </summary>
    public class QuestionRepository : Repository<Question>, IQuestionRepository
    {
        public QuestionRepository(BloomTalentContext dbContext) : base(dbContext) { }

        /// <summary>
        /// Retrieves questions filtered by technology and difficulty level.
        /// </summary>
        /// <param name="specializationId">The technology ID.</param>
        /// <param name="difficultyLevel">The difficulty level string.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of matching questions.</returns>
        public async Task<IEnumerable<Question>> GetFilteredQuestionsAsync(Guid specializationId, string difficultyLevel, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(q => q.SpecializationId == specializationId && q.DifficultyLevel == difficultyLevel)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Retrieves a question including its response options and pedagogical content.
        /// </summary>
        /// <param name="questionId">The question's unique identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The detailed Question entity or null.</returns>
        public async Task<Question?> GetQuestionDetailsAsync(Guid questionId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(q => q.Id == questionId)
                .Include(q => q.Options)
                .Include(q => q.PedagogicalContent)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
