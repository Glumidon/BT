using BloomTalent.Application.Core.Interfaces.TinyMediator;

namespace BloomTalent.Application.Features.Commands.Candidacy
{
    /// <summary>
    /// Command to initiate the creation of a new Candidacy.
    /// This command encapsulates all the necessary data to register a new candidate and their application.
    /// </summary>
    /// <remarks>
    /// The command is defined as a 'record' for immutable, value-based equality.
    /// It implements <see cref="ICommand{TResponse}"/> and returns the ID (<see cref="Guid"/>) of the newly created Candidacy upon success.
    /// </remarks>
    public record CreateCandidacyCommand : ICommand<Guid>
    {
        /// <summary>
        /// Gets the first name of the candidate. Required for identification.
        /// </summary>
        public string CandidateFirstName { get; init; } = default!;

        /// <summary>
        /// Gets the last name of the candidate. Required for identification.
        /// </summary>
        public string CandidateLastName { get; init; } = default!;

        /// <summary>
        /// Gets the unique email address of the candidate. Used to link or create the User entity.
        /// </summary>
        public string CandidateEmail { get; init; } = default!;

        /// <summary>
        /// Gets the unique identifier of the Recruiter (User) responsible for this candidacy.
        /// </summary>
        public Guid RecruiterId { get; init; }

        /// <summary>
        /// Gets the candidate's declared experience level in years.
        /// </summary>
        public int ExperienceLevel { get; init; } 

        /// <summary>
        /// Gets the specific position or role the candidate is applying for.
        /// </summary>
        public string DesiredPosition { get; init; } = default!;

        /// <summary>
        /// Gets the collection of unique identifiers for the required technology specializations relevant to this candidacy.
        /// </summary>
        public IEnumerable<Guid> TechnologySpecializationIds { get; init; } = new List<Guid>();

        /// <summary>
        /// Gets an optional initial note or comment provided by the recruiter about the candidate or the application.
        /// </summary>
        public string? RecruiterNotes { get; init; }
    }
}