using BloomTalent.Application.Core.Commands;
using FluentValidation;

namespace BloomTalent.Application.Identity.Commands.CheckRecruiterRole
{
    /// <summary>
    /// Validates the data required for the <see cref="CheckRecruiterRoleCommand"/>.
    /// Ensures the Recruiter ID is a non-empty GUID.
    /// </summary>
    public class CheckRecruiterRoleCommandValidator : AbstractValidator<CheckRecruiterRoleCommand>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CheckRecruiterRoleCommandValidator"/> class.
        /// </summary>
        public CheckRecruiterRoleCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID (Recruiter) must be provided for the role check.");
        }
    }
}