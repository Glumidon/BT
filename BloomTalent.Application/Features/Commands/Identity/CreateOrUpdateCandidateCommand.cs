using BloomTalent.Application.Core.Interfaces.TinyMediator;

namespace BloomTalent.Application.Features.Commands.Identity
{
    /// Command to create a new Candidate user or update the details of an existing one, identified by email.
    /// This command is used for inter-domain orchestration (e.g., by the Candidacy domain).
    /// </summary>
    /// <remarks>
    /// The command is defined as a 'record' for immutable, value-based equality.
    /// Implements <see cref="ICommand{Guid}"/> as it returns the created or updated User's ID.
    /// </remarks>
    public record CreateOrUpdateCandidateCommand : ICommand<Guid>
    {
        /// <summary>
        /// The candidate's first name.
        /// </summary>
        public string CandidateFirstName { get; init; }

        /// <summary>
        /// The candidate's last name.
        /// </summary>
        public string CandidateLastName { get; init; }

        /// <summary>
        /// The candidate's unique email address. Used for identification.
        /// </summary>
        public string CandidateEmail { get; init; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrUpdateCandidateCommand"/> record.
        /// </summary>
        /// <param name="candidateFirstName">The candidate's first name..</param>
        /// <param name="candidateLastName">The candidate's last name..</param>
        /// <param name="candidateEmail">The candidate's unique email address.</param>
        public CreateOrUpdateCandidateCommand(string candidateFirstName, string candidateLastName, string candidateEmail)
        {
            CandidateFirstName = candidateFirstName;
            CandidateLastName = candidateLastName;
            CandidateEmail = candidateEmail;
        }
    }
}
