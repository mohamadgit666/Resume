using FluentValidation;
using Resume.Application.Contracts.Queries.Resume.GetResumeByEmail;

namespace Resume.Application.UseCases.Resumes.Queries.GetResumeByEmail;

public class GetResumeByEmailQueryValidator : AbstractValidator<GetResumeByEmailQuery>
{
    public GetResumeByEmailQueryValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().Length(10, 100).WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
    }
}
