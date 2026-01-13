using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Repositories
{
    /// <summary>
    /// Generic implementation of the <see cref="IRepository{T}"/> contract using Entity Framework Core.
    /// This class provides standard CRUD (Create, Read, Update, Delete) and Unit of Work functionality for domain entities.
    /// </summary>
    /// <typeparam name="T">The type of the entity managed by this repository (must be a class).</typeparam>
    public class Repository<T> : IRepository<T> where T : class
    {
        /// <summary>
        /// The application's main database context instance.
        /// </summary>
        protected readonly BloomTalentContext _dbContext;

        /// <summary>
        /// The DbSet representing the collection of all entities of type <typeparamref name="T"/> in the context.
        /// </summary>
        protected readonly DbSet<T> _dbSet;

        /// <summary>
        /// Initializes a new instance of the <see cref="Repository{T}"/> class.
        /// </summary>
        /// <param name="dbContext">The Entity Framework Core database context.</param>
        public Repository(BloomTalentContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<T>();
        }

        /// <summary>
        /// Retrieves an entity by its unique identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the entity.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{T}"/> representing the asynchronous operation, containing the entity if found; otherwise, null.</returns>
        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // Uses FindAsync which looks in the change tracker first, then queries the database.
            return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        }

        /// <summary>
        /// Retrieves all entities of the specified type asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{IEnumerable{T}}"/> representing the asynchronous operation, containing a collection of all entities.</returns>
        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Adds a new entity to the persistence context asynchronously.
        /// Note: Changes are not persisted to the database until <see cref="SaveChangesAsync"/> is called.
        /// </summary>
        /// <param name="entity">The entity instance to add.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous add operation.</returns>
        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        /// <summary>
        /// Marks an existing entity for update within the persistence context.
        /// This is typically used for entities not retrieved within the current context scope (detached entities).
        /// </summary>
        /// <param name="entity">The entity instance to update.</param>
        public void Update(T entity)
        {
            // Explicitly sets the entity's state to Modified in the change tracker.
            _dbContext.Entry(entity).State = EntityState.Modified;
        }

        /// <summary>
        /// Marks an existing entity for removal from the persistence context.
        /// Note: Changes are not persisted to the database until <see cref="SaveChangesAsync"/> is called.
        /// </summary>
        /// <param name="entity">The entity instance to delete.</param>
        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}
