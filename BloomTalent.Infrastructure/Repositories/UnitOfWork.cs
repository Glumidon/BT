using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Infrastructure.Data.Persistence;
using BloomTalent.Infrastructure.Data.Repositories;
using System.Collections;

namespace BloomTalent.Infrastructure.Repositories
{
    /// <summary>
    /// Generic implementation of the <see cref="IUnitOfWork"/> contract.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        /// <summary>
        /// The application's main database context instance.
        /// </summary>
        private readonly BloomTalentContext _context;

        /// <summary>
        /// 
        /// </summary>
        private Hashtable? _repositories;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnitOfWork"/> class.
        /// </summary>
        /// <param name="context">The Entity Framework Core database context.</param>
        public UnitOfWork(BloomTalentContext context)
        {
            _context = context;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (_repositories == null) _repositories = new Hashtable();

            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(Repository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context);
                _repositories.Add(type, repositoryInstance);
            }

            return (IRepository<TEntity>)_repositories[type];
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public async Task<int> SaveAsync(CancellationToken cancellationToken) => await _context.SaveChangesAsync();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public async Task BeginTransactionAsync(CancellationToken cancellationToken) => await _context.Database.BeginTransactionAsync(cancellationToken);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public async Task CommitTransactionAsync(CancellationToken cancellationToken) => await _context.Database.CommitTransactionAsync(cancellationToken);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken) => await _context.Database.RollbackTransactionAsync(cancellationToken);

        /// <summary>
        /// 
        /// </summary>
        public void Dispose() => _context.Dispose();
    }
}
