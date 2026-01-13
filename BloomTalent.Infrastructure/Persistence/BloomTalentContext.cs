using BloomTalent.Domain.Entities.Catalogs;
using BloomTalent.Domain.Entities.Identity;
using BloomTalent.Domain.Entities.TestEvaluation;
using Microsoft.EntityFrameworkCore;

namespace BloomTalent.Infrastructure.Data.Persistence
{
    /// <summary>
    /// The main DbContext for the BloomTalent application, managing all Domain entities.
    /// </summary>
    public class BloomTalentContext : DbContext
    {
        public BloomTalentContext(DbContextOptions<BloomTalentContext> options)
            : base(options)
        {
        }

        // Identity
        public DbSet<UserAccount> Users => Set<UserAccount>();
        public DbSet<UserTechnology> UserTechnologies => Set<UserTechnology>();
        public DbSet<CandidateAuthToken> CandidateAuthTokens => Set<CandidateAuthToken>();

        // Catalogs
        public DbSet<Specialization> Specializations => Set<Specialization>();
        public DbSet<Technology> Technologies => Set<Technology>();
        public DbSet<Topic> Topics => Set<Topic>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
        public DbSet<PedagogicalContent> PedagogicalContents => Set<PedagogicalContent>();
        public DbSet<QcmTemplate> QcmTemplates => Set<QcmTemplate>();

        // Test Evaluation
        public DbSet<TestRequest> TestRequests => Set<TestRequest>();
        public DbSet<QcmSession> QcmSessions => Set<QcmSession>();
        public DbSet<TechnicalInterview> TechnicalInterviews => Set<TechnicalInterview>();
        public DbSet<InterviewRating> InterviewRatings => Set<InterviewRating>();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all configurations from the current assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BloomTalentContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Enum>().HaveConversion<int>();
            configurationBuilder.Properties<decimal>().HavePrecision(18, 2);

            base.ConfigureConventions(configurationBuilder);
        }
    }
}
