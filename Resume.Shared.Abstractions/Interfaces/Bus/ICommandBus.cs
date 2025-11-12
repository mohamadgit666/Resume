
 
using ErrorOr;
 

namespace Resume.Shared.Abstractions.Interfaces.Bus;

public interface ICommandBus
{
    Task<ErrorOr<TCommandResult>> SendAsync<TCommand, TCommandResult>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : ICommand
            where TCommandResult : ICommandResult;

     
}
