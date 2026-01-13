using BloomTalent.Application.Identity.Interfaces;
using BloomTalent.Domain.Core.Entities;
using BloomTalent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Repositories
{
    /// <summary>
    /// Concrete implementation of the repository for the User entity, handling identity and role queries.
    /// </summary>
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(BloomTalentContext dbContext) : base(dbContext) { }

        /// <summary>
        /// Retrieves a user entity by their unique email address.
        /// </summary>
        /// <param name="email">The user's unique email address.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The User entity or null.</returns>
        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        /// <summary>
        /// Retrieves an examiner along with their associated specializations for evaluation.
        /// </summary>
        /// <param name="userId">The examiner's unique identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The detailed User entity (Examiner) or null.</returns>
        public async Task<User?> GetExaminerWithSpecializationsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(u => u.Id == userId)
                .Include(u => u.Roles)
                .Include(u => u.Specializations).ThenInclude(es => es.Specialization)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>
        /// Retrieves all users who possess expertise in a given specialization.
        /// </summary>
        /// <param name="specializationId">The unique identifier of the technical specialization.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of User entities (Examiners).</returns>
        public async Task<IEnumerable<User>> GetExaminersBySpecializationAsync(Guid specializationId, CancellationToken cancellationToken = default)
        {
            // Filter users who have any ExaminerSpecialization matching the ID
            return await _dbSet
                .Where(u => u.Specializations.Any(es => es.SpecializationId == specializationId))
                .ToListAsync(cancellationToken);
        }
    }
}
