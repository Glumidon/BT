using BloomTalent.Application.Candidacy.Interfaces;
using BloomTalent.Domain.Core.Entities;
using BloomTalent.Domain.Core.Enums;
using BloomTalent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Repositories
{
    /// <summary>
    /// Concrete implementation of the repository for the Candidacy entity, handling specific queries.
    /// </summary>
    public class CandidacyRepository : Repository<Candidacy>, ICandidacyRepository
    {
        public CandidacyRepository(BloomTalentContext dbContext) : base(dbContext) { }

        /// <summary>
        /// Retrieves a candidacy with the full graph of its dependencies: 
        /// Technologies, Tests, Recruiter, and Candidate.
        /// </summary>
        /// <param name="id">The unique identifier of the candidacy.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The detailed Candidacy entity or null.</returns>
        public async Task<Candidacy?> GetFullCandidacyDetailsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(c => c.Id == id)
                .Include(c => c.Technologies).ThenInclude(ct => ct.Specialization)
                .Include(c => c.Tests)
                .Include(c => c.Recruiter)
                .Include(c => c.Candidate)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>
        /// Retrieves all candidacies assigned to a specific recruiter, with optional filtering by status.
        /// </summary>
        /// <param name="recruiterId">The recruiter's unique identifier.</param>
        /// <param name="status">Optional status to filter candidacies.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of detailed Candidacy entities.</returns>
        public async Task<IEnumerable<Candidacy>> GetCandidaciesByRecruiterAsync(
            Guid recruiterId,
            ECandidacyStatus? status = null,
            CancellationToken cancellationToken = default
        )
        {
            var query = _dbSet.Where(c => c.RecruiterId == recruiterId);

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            // Include minimal related entities necessary for list display
            query = query
                .Include(c => c.Candidate)
                .Include(c => c.Technologies);

            return await query.ToListAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default)
        {
            // Appelle la méthode de sauvegarde du DbContext d'Entity Framework Core
            // Le casting en booléen gère le nombre de lignes écrites
            return await _dbContext.SaveChangesAsync(cancellationToken) > 0;

            // NOTE : Si vous n'utilisez pas EF Core, remplacez cette ligne par la logique de sauvegarde
            // de votre ORM ou de votre framework d'accès aux données.
        }
    }
}
