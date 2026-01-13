using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Identity
{
    /// <summary>
    /// Represents a candidate user auto-login access.
    /// </summary>
    public class CandidateAuthToken : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the User (Candidate).
        /// </summary>
        public Guid CandidateId { get; private set; }

        /// <summary>
        /// Gets or sets the access token.
        /// </summary>
        public Guid TokenValue { get; private set; }

        /// <summary>
        /// Gets or sets the expiration date of the access token.
        /// </summary>
        public DateTime ExpirationDate { get; private set; }

        /// <summary>
        /// Gets or sets the flag that indicate if the access token was used.
        /// </summary>
        public bool IsUsed { get; private set; }

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private CandidateAuthToken() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new CandidateAuthToken.
        /// </summary>
        public static CandidateAuthToken Create(Guid candidateId, int expirationInHours = 48)
        {
            return new CandidateAuthToken
            {
                CandidateId = candidateId,
                TokenValue = Guid.NewGuid(),
                ExpirationDate = DateTime.UtcNow.AddHours(expirationInHours),
                IsUsed = false
            };
        }

        /// <summary>
        /// Method to update the flag IsUsed.
        /// </summary>
        public void Consume() => IsUsed = true;

        /// <summary>
        /// Method to check the access token validity.
        /// </summary>
        public bool IsValid() => !IsUsed && DateTime.UtcNow <= ExpirationDate;
    }
}