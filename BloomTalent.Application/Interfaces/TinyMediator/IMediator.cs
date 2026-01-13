using BloomTalent.Shared.Kernel.Results;

namespace BloomTalent.Application.Core.Interfaces.TinyMediator
{
    /// <summary>
    /// Defines the contract for sending Commands and Queries to the appropriate Handler.
    /// This replaces external dependencies like MediatR, implementing a lightweight in-house Mediator pattern.
    /// </summary>
    public interface IMediator
    {
        /// <summary>
        /// Sends a Command to its registered handler for execution asynchronously.
        /// Commands are operations that change the system state and typically return a simple <see cref="Result"/>.
        /// </summary>
        /// <typeparam name="TCommand">The type of the command to send. Must implement <see cref="ICommand"/>.</typeparam>
        /// <param name="command">The command instance to be processed by the handler.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation, which resolves once the command is handled and returns the <see cref="Result"/>.</returns>
        Task<Result> SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default) where TCommand : ICommand;

        /// <summary>
        /// Sends a Command that is expected to return a specific response type upon successful execution.
        /// </summary>
        /// <typeparam name="TResponse">The type of the expected return value (e.g., Guid, DTO).</typeparam>
        /// <param name="command">The command instance to be processed by the handler. Must implement <see cref="ICommand{TResponse}"/>.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result{TResponse}}"/> representing the asynchronous operation, containing the command's response.</returns>
        Task<Result<TResponse>> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sends a Query to its registered handler and returns the response asynchronously.
        /// Queries are operations that retrieve data and do not change the system state.
        /// </summary>
        /// <typeparam name="TQuery">The type of the query to send. Must implement <see cref="IQuery{TResponse}"/>.</typeparam>
        /// <typeparam name="TResponse">The expected return type of the query, typically a <see cref="Result{TValue}"/>.</typeparam>
        /// <param name="query">The query instance to be executed by the handler.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result{TResponse}}"/> representing the asynchronous operation, containing the query response.</returns>
        Task<Result<TResponse>> QueryAsync<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken = default) where TQuery : IQuery<TResponse>;
    }
}
