using BloomTalent.Shared.Kernel.Results;

namespace BloomTalent.Shared.Kernel.CQRS;

/// <summary>
/// Defines the central communication interface (Mediator pattern).
/// It decouples senders (API/UI) from receivers (Handlers) within the application layer.
/// </summary>
public interface IDispatcher
{
    /// <summary>
    /// Sends a command to its corresponding handler, expecting only a <see cref="Result"/> with success/failure status.
    /// </summary>
    /// <typeparam name="TCommand">The type of the command to send.</typeparam>
    /// <param name="command">The command instance.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    Task<Result> SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand;

    /// <summary>
    /// Sends a command to its corresponding handler, expecting a <see cref="Result"/> value on success, or an error on failure.
    /// </summary>
    /// <typeparam name="TResult">The expected result type.</typeparam>
    /// <param name="command">The command instance.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>A task containing the result of the command execution.</returns>
    Task<Result<TResult>> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a query to its corresponding handler, expecting a <see cref="Result"/> value on success, or an error on failure.
    /// </summary>
    /// <typeparam name="TResult">The expected result type (DTO).</typeparam>
    /// <param name="query">The query instance.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>A task containing the data retrieved by the query.</returns>
    Task<Result<TResult>> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Publishes a notification to all registered handlers (Observer Pattern).
    /// </summary>
    /// <typeparam name="TNotification">The type of the notification/event.</typeparam>
    /// <param name="notification">The notification instance.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification;
}