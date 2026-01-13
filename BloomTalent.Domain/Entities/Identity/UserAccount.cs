using BloomTalent.Domain.Core.Exceptions;
using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Identity
{
    /// <summary>
    /// Represents a user within the system, who can be a Candidate, Recruiter, or Admin.
    /// Roles are managed via an EUserRole Flag enumeration for efficiency.
    /// </summary>
    public class UserAccount : AggregateRoot
    {
        /// <summary>
        /// The unique email address of the User.
        /// </summary>
        public string Email { get; private set; } = string.Empty;

        /// <summary>
        /// The user's first name.
        /// </summary>
        public string FirstName { get; private set; } = string.Empty;

        /// <summary>
        /// The user's last name.
        /// </summary>
        public string LastName { get; private set; } = string.Empty;

        /// <summary>
        /// The combined roles of the User, stored as an EUserRole Flag (bitwise mask).
        /// </summary>
        public EUserRole Roles { get; private set; }

        /// <summary>
        /// A temporary authentication hash password.
        /// </summary>
        public string? PasswordHash { get; private set; }

        /// <summary>
        /// The external authentication provider identifier (e.g. Google SSO ID).
        /// </summary>
        public string? ExternalId { get; private set; }

        /// <summary>
        /// The user's creation date.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// The collection of technologies this user is certified or specialized in.
        /// This is the navigation property for the many-to-many relationship via the UserTechnology junction table.
        /// </summary>
        private readonly List<UserTechnology> _technologies = new();
        public IReadOnlyCollection<UserTechnology> Technologies => _technologies.AsReadOnly();

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        protected UserAccount() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new UserAccount.
        /// </summary>
        public static UserAccount Create(string email, string firstName, string lastName, EUserRole roles)
        {
            return new UserAccount
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Roles = roles,
                CreatedAt = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Method to set the temorary hash passord.
        /// </summary>
        public void SetPassword(string hash) => PasswordHash = hash;

        /// <summary>
        /// Method to set the external authentication provider identifier.
        /// </summary>
        public void LinkExternalProvider(string externalId) => ExternalId = externalId;

        /// <summary>
        /// Checks if the user possesses the required role(s) using bitwise comparison.
        /// Returns a boolean to maintain the purity of the Domain layer (no dependency on Result).
        /// </summary>
        public bool HasRole(EUserRole requiredRole) => Roles.HasFlag(requiredRole);

        /// <summary>
        /// Method to add or update the user's technologies and theirs expertises level.
        /// </summary>
        public void AddOrUpdateTechnology(Guid technologyId, EExpertiseLevel level)
        {
            if (!Roles.HasFlag(EUserRole.Examiner & EUserRole.Candidate))
                throw new DomainException("Seuls les examinateurs et les candidat peuvent posséder des expertises technologiques.");

            var existing = _technologies.FirstOrDefault(t => t.TechnologyId == technologyId);
            if (existing != null)
                existing.UpdateExpertise(level);
            else
                _technologies.Add(UserTechnology.Create(Id, technologyId, level));
        }
    }
}