
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Application.Contracts.Commands.Create;
 

public record CreateResumeCommandResult(string status, string message) : ICommandResult;

