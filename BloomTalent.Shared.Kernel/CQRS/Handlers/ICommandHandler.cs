using BloomTalent.Shared.Kernel.Results;

namespace BloomTalent.Shared.Kernel.CQRS;

/// <summary>
/// Defines a handler for commands without a return result.
/// Responsible for executing the business logic associated with the command within its domain.
/// </summary>
/// <typeparam name="TCommand">The type of the command to handle, implementing <see cref="ICommand"/>.</typeparam>
public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    /// <summary>
    /// Handles the specified command asynchronously, returning the outcome as a Result.
    /// </summary>
    /// <param name="command">The command instance to be processed.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>A task containing a <see cref="Result"/> indicating success or failure.</returns>
    Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}

/// <summary>
/// Defines a handler for commands that produce a result.
/// </summary>
/// <typeparam name="TCommand">The type of the command to handle, implementing <see cref="ICommand{TResult}"/>.</typeparam>
/// <typeparam name="TResult">The expected result type upon successful command execution.</typeparam>
public interface ICommandHandler<in TCommand, TResult> where TCommand : ICommand<TResult>
{
    /// <summary>
    /// Handles the specified command asynchronously, returning the outcome as a Result with a value.
    /// </summary>
    /// <param name="command">The command instance to be processed.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>A task containing a <see cref="Result{TResult}"/> indicating success or failure with the value.</returns>
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}