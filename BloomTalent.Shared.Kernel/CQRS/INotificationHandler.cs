namespace BloomTalent.Shared.Kernel.CQRS;

/// <summary>
/// Defines a handler for processing a specific notification.
/// Multiple handlers can be registered for the same notification type.
/// </summary>
/// <typeparam name="TNotification">The type of the notification to handle, implementing <see cref="INotification"/>.</typeparam>
public interface INotificationHandler<in TNotification> where TNotification : INotification
{
    /// <summary>
    /// Handles the specified notification asynchronously.
    /// </summary>
    /// <param name="notification">The notification instance to be processed.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task HandleAsync(TNotification notification, CancellationToken cancellationToken = default);
}