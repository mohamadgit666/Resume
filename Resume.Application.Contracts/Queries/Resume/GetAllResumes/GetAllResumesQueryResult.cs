

using Resume.Application.Contracts.DTOs;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Application.Contracts.Queries.Resume.GetAllResumes;

public record GetAllResumesQueryResult(List<ResumeDto> Resumes) : IQueryResult;