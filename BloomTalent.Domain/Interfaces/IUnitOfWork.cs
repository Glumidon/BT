namespace BloomTalent.Application.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for a Unit of Work, encapsulating all repositories and coordinating 
    /// the write operations (transactions) across one or more Aggregate Roots.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Retrieves a repository instance of a specific type.
        /// </summary>
        /// <typeparam name="TEntity">The type of the aggregate root/entity for the repository.</typeparam>
        /// <returns>An instance of the generic repository.</returns>
        IRepository<TEntity> Repository<TEntity>() where TEntity : class;
        
        /// <summary>
        /// Saves all pending changes (Add, Update, Delete) in the unit of work to the database asynchronously.
        /// This represents the Unit of Work pattern's completion step.
        /// </summary>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Int32}"/> representing the asynchronous save operation, containing the number of state entries written to the database.</returns>
        Task<int> SaveAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
        /// <returns></returns>
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
        /// <returns></returns>
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
        /// <returns></returns>
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}