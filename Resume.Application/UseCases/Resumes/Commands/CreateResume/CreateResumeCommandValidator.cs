using FluentValidation;
using Resume.Domain.Contract.Commands.Resume.Create;

namespace Resume.Application.UseCases.Resumes.Commands.CreateResume;

public class CreateResumeCommandValidator : AbstractValidator<CreateResumeCommand>
{
    public CreateResumeCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .Length(2, 100).WithMessage("First name must be between 2 and 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .Length(2, 100).WithMessage("Last name must be between 2 and 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .Length(2, 100).WithMessage("Email must be between 2 and 100 characters.");

        RuleFor(x => x.Phone)
            .Matches(@"^\+?\d{10,15}$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Phone number format is invalid.");

        RuleFor(x => x.Summary)
            .MaximumLength(500)
            .WithMessage("Summary cannot exceed 500 characters.");
    }
}
