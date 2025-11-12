using Resume.Application.Contracts.DTOs;
using Resume.Shared.Abstractions.Interfaces.Bus;
 
namespace Resume.Application.Contracts.Queries.Resume.GetResumeByEmail;
 
public record GetResumeByEmailQueryResult(ResumeDto Resume) : IQueryResult;