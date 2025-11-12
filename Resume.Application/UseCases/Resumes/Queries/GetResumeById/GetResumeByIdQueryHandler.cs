using ErrorOr;
using Resume.Application.Contracts.Queries.Resume.GetResumeById;
using Resume.Application.Errors.Resume;
using Resume.Application.Mappings;
using Resume.Domain.Domains.Resume.Repository;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Application.UseCases.Resumes.Queries.GetResumeById;

public class GetResumeByIdQueryHandler : IQueryHandler<GetResumeByIdQuery, GetResumeByIdQueryResult>
{
    private readonly IResumeRepository _resumeRepository;

    public GetResumeByIdQueryHandler(IResumeRepository resumeRepository)
    {
        _resumeRepository = resumeRepository;
    }

    public async Task<ErrorOr<GetResumeByIdQueryResult>> HandleAsync(GetResumeByIdQuery query, CancellationToken cancellationToken)
    {
        var resume = await _resumeRepository.GetByIdAsync(query.ResumeId, cancellationToken);
        if (resume is null)
            return ApplicationErrors.Resume.ResumeNotFound;

        var dto = ResumeQueryMapper.ToDto(resume);

        return new GetResumeByIdQueryResult(dto);
    }
}
