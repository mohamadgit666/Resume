using FluentValidation;
using Resume.Domain.Contract.Commands.Resume.Update;

namespace Resume.Application.UseCases.Resumes.Commands.UpdateResume;

public class UpdateResumeCommandValidator : AbstractValidator<UpdateResumeCommand>
{
    public UpdateResumeCommandValidator()
    {
        RuleFor(x => x.ResumeId)
            .NotEmpty()
            .WithMessage("Resume ID is required.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required.")
            .Length(2, 100)
            .WithMessage("First name must be between 2 and 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required.")
            .Length(2, 100)
            .WithMessage("Last name must be between 2 and 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Invalid email format.")
            .Length(5, 100)
            .WithMessage("Email must be between 5 and 100 characters.");

        RuleFor(x => x.Phone)
            .Matches(@"^\+?[0-9\s\-]{8,15}$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Phone number format is invalid.");

        RuleFor(x => x.Summary)
            .MaximumLength(500)
            .WithMessage("Summary cannot exceed 500 characters.");
    }
}
