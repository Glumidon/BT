using BloomTalent.Application.Core.Commands;
using FluentValidation;

namespace BloomTalent.Application.Candidacy.Commands.CreateCandidacy
{
    /// <summary>
    /// Validates the data required to create a new Candidacy.
    /// This class uses FluentValidation to enforce business rules on the command data before processing.
    /// </summary>
    public class CreateCandidacyCommandValidator : AbstractValidator<CreateCandidacyCommand>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCandidacyCommandValidator"/> class and defines all validation rules.
        /// </summary>
        public CreateCandidacyCommandValidator()
        {
            RuleFor(x => x.CandidateFirstName)
                .NotEmpty().WithMessage("Candidate first name is required.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

            RuleFor(x => x.CandidateLastName)
                .NotEmpty().WithMessage("Candidate last name is required.")
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

            RuleFor(x => x.CandidateEmail)
                .NotEmpty().WithMessage("Candidate email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(x => x.RecruiterId)
                .NotEmpty().WithMessage("Recruiter ID must be provided.");

            RuleFor(x => x.ExperienceLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Experience level cannot be negative.")
                .LessThanOrEqualTo(50).WithMessage("Experience level seems too high.");

            RuleFor(x => x.DesiredPosition)
                .NotEmpty().WithMessage("Desired position is required.")
                .MaximumLength(100).WithMessage("Desired position must not exceed 100 characters.");

            RuleFor(x => x.TechnologySpecializationIds)
                .NotEmpty().WithMessage("At least one technology specialization must be selected for the candidacy.");

            RuleFor(x => x.RecruiterNotes)
                .MaximumLength(2000).WithMessage("Notes must not exceed 2000 characters.");
        }
    }
}