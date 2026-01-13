using BloomTalent.Application.Candidacy.Commands.CreateCandidacy;
using BloomTalent.Application.Candidacy.Interfaces;
using BloomTalent.Application.Core.Commands;
using BloomTalent.Application.Core.Commands.Identity;
using BloomTalent.Application.Core.Common.Result;
using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Application.Core.Interfaces.TinyMediator;
using BloomTalent.Domain.Core.Entities;
using Moq;

public class CreateCandidacyCommandHandlerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<IRepository<Specialization>> _specializationRepoMock;
    private readonly Mock<ICandidacyRepository> _candidacyRepositoryMock; 
    private readonly Mock<ILogger<CreateCandidacyCommandHandler>> _loggerMock;

    private readonly CreateCandidacyCommandHandler _handler;

    // Test Data
    private readonly Guid RecruiterId = Guid.NewGuid();
    private readonly Guid CandidateId = Guid.NewGuid();
    private readonly List<Guid> ValidSpecializationIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
    private readonly CancellationToken DefaultCancellationToken = CancellationToken.None;

    public CreateCandidacyCommandHandlerTests()
    {
        // Mock Initialization
        _mediatorMock = new Mock<IMediator>();
        _specializationRepoMock = new Mock<IRepository<Specialization>>();
        _candidacyRepositoryMock = new Mock<ICandidacyRepository>();
        _loggerMock = new Mock<ILogger<CreateCandidacyCommandHandler>>();

        // Configuration: Assume ICandidacyRepository handles persistence and returns success
        _candidacyRepositoryMock.Setup(r => r.SaveEntitiesAsync(It.IsAny<CancellationToken>()))
                       .ReturnsAsync(true);

        // Handler Initialization with all dependencies
        // Signature: (IRepository<Candidacy>, IMediator, IUnitOfWork, IRepository<Specialization>, ILogger<T>)
        _handler = new CreateCandidacyCommandHandler(
            _candidacyRepositoryMock.Object,
            _mediatorMock.Object,
            _specializationRepoMock.Object,
            _loggerMock.Object
        );
    }

    // Utility function for mocking the Specialization entity
    private Specialization CreateMockSpecialization(Guid id)
    {
        return new Specialization(id, $"Tech-{id}");
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnSuccessWithCandidacyId_WhenAllChecksPass()
    {
        // Arrange
        var command = new CreateCandidacyCommand(
            recruiterId: RecruiterId,
            candidateFirstName: "Jean",
            candidateLastName: "Dupont",
            candidateEmail: "jean.dupont@test.com",
            experienceLevel: 5,
            recruiterNotes: "Good profile",
            technologySpecializationIds: ValidSpecializationIds
        );

        // MOCK 1: Recruiter Role Check (Returns Success)
        _mediatorMock
            .Setup(m => m.SendAsync(It.IsAny<CheckRecruiterRoleCommand>(), DefaultCancellationToken))
            .ReturnsAsync(Result.Success());

        // MOCK 2: Candidate Creation/Update (Returns Success with CandidateId)
        _mediatorMock
            .Setup(m => m.SendAsync<Guid>(It.IsAny<CreateOrUpdateCandidateCommand>(), DefaultCancellationToken))
            .ReturnsAsync(Result<Guid>.Success(CandidateId));

        // MOCK 3: Specialization Repository (Each ID returns an existing Specialization)
        _specializationRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), DefaultCancellationToken))
            .ReturnsAsync((Guid id, CancellationToken token) => CreateMockSpecialization(id));

        // Act
        Result<Guid> result = await _handler.HandleAsync(command, DefaultCancellationToken);

        // Assert
        // 1. Verify that the overall result is a success
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);

        // 2. Verify that the new Candidacy entity was added to the Repository
        _candidacyRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Candidacy>(), DefaultCancellationToken), Times.Once, "The Candidacy entity was not added to the repository.");

        // 3. Verify that persistence was called
        _candidacyRepositoryMock.Verify(u => u.SaveEntitiesAsync(DefaultCancellationToken), Times.Once, "The Unit of Work was not committed.");
    }

    [Fact]
    public async Task HandleAsync_ShouldFailAndStopExecution_WhenRecruiterCheckFails()
    {
        // Arrange
        var command = new CreateCandidacyCommand(
            RecruiterId: RecruiterId,
            CandidateFirstName: "Jean",
            candidateLastName: "Dupont",
            candidateEmail: "jean.dupont@test.com",
            experienceLevel: 5,
            recruiterNotes: "Good profile",
            technologySpecializationIds: ValidSpecializationIds
        );

        const string expectedError = "Recruiter role is invalid or inactive.";

        // MOCK 1: Recruiter Check (Simulate immediate failure)
        _mediatorMock
            .Setup(m => m.SendAsync(It.IsAny<CheckRecruiterRoleCommand>(), DefaultCancellationToken))
            .ReturnsAsync(Result.Failure(expectedError));

        // Act
        Result<Guid> result = await _handler.HandleAsync(command, DefaultCancellationToken);

        // Assert
        // 1. Verify that the overall result is a failure
        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, result.Error);

        // 2. Verify that the candidate creation command was NOT sent
        _mediatorMock.Verify(
            m => m.SendAsync<Guid>(It.IsAny<CreateOrUpdateCandidateCommand>(), DefaultCancellationToken),
            Times.Never,
            "Candidate creation should not be attempted after initial check failure."
        );

        // 3. Verify that persistence was NOT called
        _candidacyRepositoryMock.Verify(u => u.SaveEntitiesAsync(DefaultCancellationToken), Times.Never, "Unit of Work should not be saved.");
    }
}