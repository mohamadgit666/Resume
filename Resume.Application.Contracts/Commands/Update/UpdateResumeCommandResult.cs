using Resume.Shared.Abstractions.Interfaces.Bus;
 
namespace Resume.Application.Contracts.Commands.Update;
 
public record UpdateResumeCommandResult(string status, string message) : ICommandResult;
