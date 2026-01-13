using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Domain.Core.Entities;

namespace BloomTalent.Application.Notifications.Interfaces
{
    /// <summary>
    /// Interface for managing the persistence of internal Notification records.
    /// This contract extends the generic repository pattern (<see cref="IRepository{T}"/>) with domain-specific queries related to user notifications.
    /// </summary>
    public interface INotificationRepository : IRepository<Notification>
    {
        /// <summary>
        /// Retrieves all unread notifications for a specific user asynchronously.
        /// </summary>
        /// <param name="userId">The unique identifier of the user whose unread notifications are to be retrieved.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{IEnumerable{Notification}}"/> representing the asynchronous operation, containing a collection of <see cref="Notification"/> entities that have not yet been marked as read.</returns>
        Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
