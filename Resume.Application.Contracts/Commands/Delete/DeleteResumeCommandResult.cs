

using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Application.Contracts.Commands.Delete;
 
public record DeleteResumeCommandResult(string status, string message) : ICommandResult;
