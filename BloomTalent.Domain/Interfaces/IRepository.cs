namespace BloomTalent.Application.Core.Interfaces
{
    /// <summary>
    /// Generic repository interface defining standard CRUD (Create, Read, Update, Delete) and persistence operations.
    /// This interface abstracts the data access layer from the business logic layer.
    /// </summary>
    /// <typeparam name="T">The type of the entity (must be a class from the Domain layer).</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Retrieves an entity by its unique identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the entity.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{T}"/> representing the asynchronous operation, containing the entity if found; otherwise, null.</returns>
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all entities of the specified type asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{IEnumerable{T}}"/> representing the asynchronous operation, containing a collection of all entities.</returns>
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a new entity to the persistence context asynchronously.
        /// Note: Changes are not persisted to the database until <see cref="SaveChangesAsync"/> is called.
        /// </summary>
        /// <param name="entity">The entity instance to add.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous add operation.</returns>
        Task AddAsync(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Marks an existing entity for update within the persistence context.
        /// This method is typically used when modifying a tracked entity retrieved earlier.
        /// </summary>
        /// <param name="entity">The entity instance to update.</param>
        void Update(T entity);

        /// <summary>
        /// Marks an existing entity for removal from the persistence context.
        /// Note: Changes are not persisted to the database until <see cref="SaveChangesAsync"/> is called.
        /// </summary>
        /// <param name="entity">The entity instance to delete.</param>
        void Delete(T entity);        
    }
}
