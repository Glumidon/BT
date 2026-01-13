using BloomTalent.Shared.Kernel.Results;

namespace BloomTalent.Shared.Kernel.CQRS;

/// <summary>
/// Defines a handler for queries.
/// Responsible for retrieving data from the Read Model (optimized for reading).
/// </summary>
/// <typeparam name="TQuery">The type of the query to handle, implementing <see cref="IQuery{TResult}"/>.</typeparam>
/// <typeparam name="TResult">The expected data transfer object (DTO) or result of the query.</typeparam>
public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
{
    /// <summary>
    /// Handles the specified query asynchronously and returns the outcome as a <see cref="Result"/> with a value.
    /// </summary>
    /// <param name="query">The query instance to be processed.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>A task containing a <see cref="Result{TResult}"/> with the data, or an error if failed (e.g., not found).</returns>
    Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}