using BloomTalent.Shared.Kernel.Results;

namespace BloomTalent.Application.Core.Interfaces.TinyMediator
{
    /// <summary>
    /// Interface for a Handler responsible for executing a specific Query.
    /// </summary>
    /// <typeparam name="TQuery">The query to be handled.</typeparam>
    /// <typeparam name="TResponse">The expected response type.</typeparam>
    public interface IQueryHandler<in TQuery, TResponse> where TQuery : IQuery<TResponse>
    {
        /// <summary>
        /// Handles the specified query asynchronously and returns a result containing a response value.
        /// </summary>
        /// <param name="query">The query instance to be executed.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result{TResponse}}"/> representing the asynchronous operation, containing the result of the query execution with the expected response.</returns>
        Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
    }
}
