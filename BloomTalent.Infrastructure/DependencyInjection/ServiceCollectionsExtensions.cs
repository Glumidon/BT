using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Infrastructure.Data.Persistence;
using BloomTalent.Infrastructure.Data.Repositories;
using BloomTalent.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Extension methods for registering Infrastructure data services into the DI container.
    /// This uses PostgreSQL as the default database engine.
    /// </summary>
    public static class ServiceCollectionsExtensions
    {
        /// <summary>
        /// Registers all data persistence services, including the DbContext and repositories, into the dependency injection container.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <param name="configuration">The application's configuration, used to retrieve the database connection string.</param>
        /// <returns>The same <see cref="IServiceCollection"/> instance so that additional calls can be chained.</returns>
        public static IServiceCollection AddInfrastructureData(this IServiceCollection services, IConfiguration configuration)
        {
            // Configure the DbContext to use PostgreSQL
            // NOTE: Assumes the 'Npgsql.EntityFrameworkCore.PostgreSQL' package is installed.
            services.AddDbContext<BloomTalentContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(BloomTalentContext).Assembly.FullName)));

            // Register the Generic Repository & UnitOfWork
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));

            // Register Specific Repositories (concrete implementations)

            return services;
        }
    }
}
