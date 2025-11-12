using FluentValidation;
using Resume.Application.Contracts.Queries.Resume.GetResumeById;

namespace Resume.Application.UseCases.Resumes.Queries.GetResumeById;

public class GetResumeByIdQueryValidator : AbstractValidator<GetResumeByIdQuery>
{
    public GetResumeByIdQueryValidator()
    {
        RuleFor(x => x.ResumeId)
            .NotEmpty().WithMessage("ResumeId is required.");
    }
}
