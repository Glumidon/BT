using BloomTalent.Application.Notifications.Interfaces;
using BloomTalent.Domain.Core.Entities;
using BloomTalent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Repositories
{
    /// <summary>
    /// Concrete implementation of the repository for internal Notification records.
    /// </summary>
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(BloomTalentContext dbContext) : base(dbContext) { }

        /// <summary>
        /// Retrieves all unread notifications for a specific user, ordered by creation date.
        /// </summary>
        /// <param name="userId">The recipient user's unique identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of unread notifications.</returns>
        public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(n => n.UserId == userId && n.IsRead == false)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
