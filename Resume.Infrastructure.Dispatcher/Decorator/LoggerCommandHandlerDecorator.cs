
using ErrorOr;
using Microsoft.Extensions.Logging;
using Resume.Shared.Abstractions.Interfaces.Bus;
using System.Diagnostics;
 
namespace Resume.Infrastructure.Dispatcher.Decorator;

public class LoggerCommandHandlerDecorator<TCommand, TCommandResult>
: ICommandHandler<TCommand, TCommandResult>
       where TCommand : ICommand
       where TCommandResult : ICommandResult
{
    private readonly ICommandHandler<TCommand, TCommandResult> _handler;
    private readonly ILogger<LoggerCommandHandlerDecorator<TCommand, TCommandResult>> _logger;

    public LoggerCommandHandlerDecorator(ICommandHandler<TCommand, TCommandResult> handler, ILogger<LoggerCommandHandlerDecorator<TCommand, TCommandResult>> logger)
    {
        _handler = handler;
        _logger = logger;
    }

    public async Task<ErrorOr<TCommandResult>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling command {CommandName} with data {@Command}", typeof(TCommand).Name, command);

        var sw = Stopwatch.StartNew();
        var result = await _handler.HandleAsync(command, cancellationToken);
        sw.Stop();

        if (result.IsError)
            _logger.LogWarning("Command {CommandName} failed with errors: {Errors}", typeof(TCommand).Name, string.Join(", ", result.Errors.Select(e => e.Description)));
        else
            _logger.LogInformation("Command {CommandName} completed successfully and executed in {ElapsedMilliseconds} ms", typeof(TCommand).Name, sw.ElapsedMilliseconds);

        return result;
    }

    
}

