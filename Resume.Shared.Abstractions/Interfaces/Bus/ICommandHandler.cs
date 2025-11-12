

using ErrorOr;

namespace Resume.Shared.Abstractions.Interfaces.Bus;

public interface ICommandHandler<TCommand, TCommandResult>
     where TCommand : ICommand
     where TCommandResult : ICommandResult
{
    Task<ErrorOr<TCommandResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
