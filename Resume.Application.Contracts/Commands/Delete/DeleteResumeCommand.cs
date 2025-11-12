using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Domain.Contract.Commands.Resume.Delete;

public record DeleteResumeCommand(Guid resumeId) : ICommand;