

using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Application.Contracts.Queries.Resume.GetResumeById;

public record GetResumeByIdQuery(Guid ResumeId) : IQuery;