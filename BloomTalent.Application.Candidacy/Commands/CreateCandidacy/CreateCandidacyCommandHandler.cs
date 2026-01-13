using BloomTalent.Application.Candidacy.Interfaces;
using BloomTalent.Application.Core.Commands;
using BloomTalent.Application.Core.Commands.Identity;
using BloomTalent.Application.Core.Common.Result;
using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Application.Core.Interfaces.TinyMediator;
using BloomTalent.Domain.Core.Entities;

namespace BloomTalent.Application.Candidacy.Commands.CreateCandidacy
{
    /// <summary>
    /// Handles the creation of a new Candidacy.
    /// This handler acts as an orchestrator, delegating User-related logic to the Identity domain via the Mediator, 
    /// and managing the persistence of the Candidacy entity itself.
    /// </summary>
    public class CreateCandidacyCommandHandler : ICommandHandler<CreateCandidacyCommand, Guid>
    {
        private readonly ICandidacyRepository _candidacyRepository;
        private readonly IRepository<Specialization> _specializationRepository;
        private readonly IMediator _mediator;
        private readonly ILogger<CreateCandidacyCommandHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCandidacyCommandHandler"/> class.
        /// </summary>
        /// <param name="candidacyRepository">Repository for managing candidacy persistence.</param>
        /// <param name="mediator">The Mediator service for command/query orchestration between application domains.</param>
        /// <param name="specializationRepository">Repository for validating specialization IDs.</param>
        /// <param name="logger">Repository for validating specialization IDs.</param>
        public CreateCandidacyCommandHandler(
            ICandidacyRepository candidacyRepository,
            IMediator mediator,
            IRepository<Specialization> specializationRepository,
            ILogger<CreateCandidacyCommandHandler> logger
        )
        {
            _candidacyRepository = candidacyRepository;
            _mediator = mediator;
            _specializationRepository = specializationRepository;
            _logger = logger;
        }

        /// <summary>
        /// Executes the command to create a new candidacy, handling user creation/update and persistence.
        /// </summary>
        /// <param name="command">The command containing the candidacy data.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Result{Guid}"/> containing the ID of the new candidacy upon success.</returns>
        public async Task<Result<Guid>> HandleAsync(CreateCandidacyCommand command, CancellationToken cancellationToken = default)
        {
            // Recruter check (delegated to Identity domain)
            Result recruiterCheckResult = await _mediator.SendAsync(new CheckRecruiterRoleCommand(command.RecruiterId), cancellationToken);

            if (recruiterCheckResult.IsFailure)
            {
                _logger.LogWarning("Recruiter check failed for ID: {RecruiterId}. Error: {Error}", command.RecruiterId, recruiterCheckResult.Error);
                return Result<Guid>.Failure(recruiterCheckResult.Error);
            }

            // Candidate creation/update (delegated to Identity domain)
            CreateOrUpdateCandidateCommand candidateCommand = new CreateOrUpdateCandidateCommand(
                command.CandidateFirstName,
                command.CandidateLastName,
                command.CandidateEmail
            );

            Result<Guid> candidateResult = await _mediator.SendAsync<Guid>(candidateCommand, cancellationToken);

            if (candidateResult.IsFailure)
            {
                _logger.LogError(new Exception(candidateResult.Error), "Candidate creation/update failed for email: {Email}", command.CandidateEmail);
                return Result<Guid>.Failure(candidateResult.Error);
            }

            Guid candidateId = candidateResult.Value;

            // Specialization validation (data integrity check)
            foreach (var techId in command.TechnologySpecializationIds)
            {
                var specialization = await _specializationRepository.GetByIdAsync(techId, cancellationToken);
                if (specialization == null)
                {
                    string error = $"Validation failed: Specialization with ID {techId} not found.";
                    _logger.LogWarning(error);
                    return Result<Guid>.Failure(error);
                }
            }

            _logger.LogInformation("Domain checks passed. Proceeding to Candidacy entity creation.");

            // Candidacy entity creation
            var newCandidacy = new Domain.Core.Entities.Candidacy(
                recruiterId: command.RecruiterId,
                candidateId: candidateId,
                experienceLevel: command.ExperienceLevel,
                recruiterNotes: command.RecruiterNotes
            );

            // Addind candidacy te
            foreach (var techId in command.TechnologySpecializationIds)
            {
                newCandidacy.AddTechnology(new CandidacyTechnology
                {
                    CandidacyId = newCandidacy.Id,
                    SpecializationId = techId
                });
            }

            // Persistence
            await _candidacyRepository.AddAsync(newCandidacy, cancellationToken);

            return Result<Guid>.Success(newCandidacy.Id);
        }
    }
}