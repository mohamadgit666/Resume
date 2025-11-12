using Resume.Shared.Abstractions.Interfaces.Bus;
 

namespace Resume.Application.Contracts.Queries.Resume.GetResumeByEmail;
 
public record GetResumeByEmailQuery(string Email) : IQuery;