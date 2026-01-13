using BloomTalent.Application.Core.Commands;
using BloomTalent.Application.Core.Common.Result;
using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Application.Core.Interfaces.TinyMediator;
using BloomTalent.Application.Identity.Interfaces;
using BloomTalent.Domain.Core.Entities;
using BloomTalent.Domain.Core.Enums;

namespace BloomTalent.Application.Identity.Commands.CheckRecruiterRole
{
    /// <summary>
    /// Handles the verification of a user's role, ensuring the specified User ID belongs to an active Recruiter.
    /// This acts as a business-level authorization check.
    /// </summary>
    public class CheckRecruiterRoleCommandHandler : ICommandHandler<CheckRecruiterRoleCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<CheckRecruiterRoleCommandHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckRecruiterRoleCommandHandler"/> class.
        /// </summary>
        /// <param name="userRepository">Repository for accessing User entities and checking roles.</param>
        /// <param name="logger">The logger service for recording operation details.</param>
        public CheckRecruiterRoleCommandHandler(IUserRepository userRepository, ILogger<CheckRecruiterRoleCommandHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        /// <summary>
        /// Executes the Recruiter role check.
        /// </summary>
        /// <param name="command">The command containing the Recruiter's User ID.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result}"/> indicating success if the user is a Recruiter, or failure otherwise.</returns>
        public async Task<Result> HandleAsync(CheckRecruiterRoleCommand command, CancellationToken cancellationToken = default)
        {
            User? user = await _userRepository.GetByIdAsync(command.UserId, cancellationToken);

            if (user is null)
            {
                string error = $"Authorization failed: User with ID {command.UserId} not found.";
                _logger.LogWarning(error);
                return Result.Failure(error);
            }

            // Check if the user has the required Recruiter role using the domain method.
            if (!user.HasRole(EUserRole.Recruiter))
            {
                string error = $"Authorization failed: Recruiter role is required, but user has roles '{user.Roles.ToString()}'.";
                _logger.LogWarning(error);
                return Result.Failure(error);
            }

            _logger.LogInformation("Recruiter check successful for User ID: {UserId}", command.UserId);
            return Result.Success();
        }
    }
}