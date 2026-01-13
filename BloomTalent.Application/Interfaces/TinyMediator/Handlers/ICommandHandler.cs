using BloomTalent.Shared.Kernel.Results;

namespace BloomTalent.Application.Core.Interfaces.TinyMediator
{
    /// <summary>
    /// Interface for a Handler responsible for executing a specific Command.
    /// </summary>
    /// <typeparam name="TCommand">The command to be handled.</typeparam>
    public interface ICommandHandler<in TCommand> where TCommand : ICommand
    {
        /// <summary>
        /// Handles the specified command asynchronously.
        /// </summary>
        /// <param name="command">The command instance to be processed.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result}"/> representing the asynchronous operation, containing the result of the command execution.</returns>
        Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Interface for a Handler responsible for executing a specific Command that returns a concrete value inside a <see cref="Result{TResponse}"/>.
    /// </summary>
    /// <typeparam name="TCommand">The command to be handled. Must implement <see cref="ICommand{TResponse}"/>.</typeparam>
    /// <typeparam name="TResponse">The type of the expected response value.</typeparam>
    public interface ICommandHandler<in TCommand, TResponse> where TCommand : ICommand<TResponse>
    {
        /// <summary>
        /// Handles the specified command asynchronously, returning a result with the expected response type.
        /// </summary>
        /// <param name="command">The command instance to be processed.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result{TResponse}}"/> representing the asynchronous operation, containing the response value or an error.</returns>
        Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
    }
}
