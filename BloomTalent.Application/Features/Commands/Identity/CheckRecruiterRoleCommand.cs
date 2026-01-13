using BloomTalent.Application.Core.Interfaces.TinyMediator;

namespace BloomTalent.Application.Features.Commands.Identity
{
    /// <summary>
    /// Command to verify if a specific User ID corresponds to an existing Recruiter.
    /// This is used as a security/integrity check during processes like creating a Candidacy.
    /// </summary>
    /// <remarks>
    /// The command is defined as a 'record' for immutable, value-based equality.
    /// Implements the non-generic <see cref="ICommand"/> as it only returns a simple success/failure <see cref="Result"/>.
    /// </remarks>
    public record CheckRecruiterRoleCommand : ICommand
    {
        /// <summary>
        /// The unique identifier (Guid) of the user whose role needs to be checked.
        /// </summary>
        public Guid UserId { get; init; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckRecruiterRoleCommand"/> record.
        /// </summary>
        /// <param name="userId">The unique identifier of the user (Recruiter).</param>
        public CheckRecruiterRoleCommand(Guid userId)
        {
            UserId = userId;
        }
    }
}