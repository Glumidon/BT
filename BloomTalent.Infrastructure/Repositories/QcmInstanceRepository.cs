using BloomTalent.Application.Testing.Interfaces;
using BloomTalent.Domain.Core.Entities;
using BloomTalent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Repositories
{
    /// <summary>
    /// Concrete repository for managing specific QCM instances taken by a candidate.
    /// </summary>
    public class QcmInstanceRepository : Repository<QcmInstance>, IQcmInstanceRepository
    {
        public QcmInstanceRepository(BloomTalentContext dbContext) : base(dbContext) { }

        /// <summary>
        /// Retrieves a QCM instance using the secure, auto-authenticating candidate access token.
        /// </summary>
        /// <param name="accessToken">The unique access token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The QcmInstance entity or null.</returns>
        public async Task<QcmInstance?> GetByAccessTokenAsync(Guid accessToken, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(i => i.Test) // Parent TestTechnique
                .Include(i => i.Questions).ThenInclude(iq => iq.Question) // Questions for this instance
                .FirstOrDefaultAsync(i => i.AccessToken == accessToken, cancellationToken);
        }

        /// <summary>
        /// Retrieves all submitted responses for a given QCM instance ID.
        /// </summary>
        /// <param name="instanceId">The QCM Instance ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of CandidateResponseQCM entities.</returns>
        public async Task<IEnumerable<CandidateResponseQcm>> GetResponsesByInstanceIdAsync(Guid instanceId, CancellationToken cancellationToken = default)
        {
            // Accessing the DbSet for the CandidateResponseQCM entity
            return await _dbContext.Set<CandidateResponseQcm>()
                .Where(r => r.InstanceId == instanceId)
                .ToListAsync(cancellationToken);
        }
    }
}
