using ErrorOr;
using Resume.Application.Contracts.Queries.Resume.GetResumeByEmail;
using Resume.Application.Errors.Resume;
using Resume.Application.Mappings;
using Resume.Domain.Domains.Resume.Repository;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Application.UseCases.Resumes.Queries.GetResumeByEmail;

public class GetResumeByEmailQueryHandler : IQueryHandler<GetResumeByEmailQuery, GetResumeByEmailQueryResult>
{
    private readonly IResumeRepository _resumeRepository;

    public GetResumeByEmailQueryHandler(IResumeRepository resumeRepository)
    {
        _resumeRepository = resumeRepository;
    }

    public async Task<ErrorOr<GetResumeByEmailQueryResult>> HandleAsync(GetResumeByEmailQuery query, CancellationToken cancellationToken)
    {
        var resume = await _resumeRepository.GetByEmailAsync(query.Email, cancellationToken);
        if (resume is null)
            return ApplicationErrors.Resume.ResumeNotFound;

        var dto = ResumeQueryMapper.ToDto(resume);

        return new GetResumeByEmailQueryResult(dto);
    }
}
