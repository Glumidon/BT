namespace BloomTalent.Application.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for repositories responsible for saving changes to the data store.
    /// This is an alternative to a global IUnitOfWork pattern.
    /// </summary>
    public interface IPersistableRepository
    {
        /// <summary>
        /// Saves all pending changes tracked by this specific repository to the data store.
        /// </summary>
        /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
        /// <returns>A Task representing the asynchronous save operation, true if successful, false otherwise.</returns>
        Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default);
    }
}