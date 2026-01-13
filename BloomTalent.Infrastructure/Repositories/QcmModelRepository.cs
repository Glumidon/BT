using BloomTalent.Application.Testing.Interfaces;
using BloomTalent.Domain.Core.Entities;
using BloomTalent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Repositories
{
    /// <summary>
    /// Concrete repository for managing reusable QCM templates (models).
    /// </summary>
    public class QcmModelRepository : Repository<QcmModel>, IQcmModelRepository
    {
        public QcmModelRepository(BloomTalentContext dbContext) : base(dbContext) { }

        /// <summary>
        /// Retrieves a QCM model including its full list of associated questions via the junction table.
        /// </summary>
        /// <param name="modelId">The QCM model's unique identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The detailed QcmModel entity or null.</returns>
        public async Task<QcmModel?> GetModelWithQuestionsAsync(Guid modelId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(m => m.Id == modelId)
                .Include(m => m.Questions).ThenInclude(mq => mq.Question)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
