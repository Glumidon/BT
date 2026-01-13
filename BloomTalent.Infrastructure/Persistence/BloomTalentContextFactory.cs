using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BloomTalent.Infrastructure.Data.Persistence
{
    /// <summary>
    /// Factory required by the 'dotnet ef' tooling to instantiate the ApplicationDbContext
    /// without relying on the API's full dependency injection container.
    /// </summary>
    public class BloomTalentContextFactory : IDesignTimeDbContextFactory<BloomTalentContext>
    {
        public BloomTalentContext CreateDbContext(string[] args)
        {
            // 1. Load configuration (to get the connection string)
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                // We point the factory to look for appsettings.json in the API project directory (startup project)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 2. Build DbContextOptions using the connection string from configuration
            var builder = new DbContextOptionsBuilder<BloomTalentContext>();

            // Get the connection string. Using PostgreSQL (UseNpgsql) as agreed.
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            builder.UseNpgsql(connectionString, b =>
                // Ensure the migrations assembly is correctly identified
                b.MigrationsAssembly(typeof(BloomTalentContext).Assembly.FullName));

            // 3. Return a new instance of the DbContext
            return new BloomTalentContext(builder.Options);
        }
    }
}
