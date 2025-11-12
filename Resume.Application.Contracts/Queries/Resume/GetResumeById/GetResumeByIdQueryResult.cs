

using Resume.Application.Contracts.DTOs;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Application.Contracts.Queries.Resume.GetResumeById;


public record GetResumeByIdQueryResult(ResumeDto Resume) : IQueryResult;
