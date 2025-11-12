

 
 
 
using ErrorOr;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Resume.Infrastructure.Dispatcher.Decorator;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Infrastructure.Dispatcher.Bus;


public class CommandBus : ICommandBus
{
    private readonly IServiceProvider _serviceProvider;

    public CommandBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<ErrorOr<TCommandResult>> SendAsync<TCommand, TCommandResult>(TCommand command, CancellationToken cancellationToken)
        where TCommand : ICommand
        where TCommandResult : ICommandResult
    {
        using var scope = _serviceProvider.CreateScope();

        // هندلر اصلی
        var handler = scope.ServiceProvider.GetService<ICommandHandler<TCommand, TCommandResult>>();
        if (handler == null)
            return Errors.BusErrors.Command.ICommandHandlerIsNull;

        // گرفتن Validator (اگه وجود داشته باشه)
        var validator = scope.ServiceProvider.GetService<IValidator<TCommand>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<LoggerCommandHandlerDecorator<TCommand, TCommandResult>>>();


        // ساخت زنجیره دکوراتورها
        ICommandHandler<TCommand, TCommandResult> decoratedHandler =
           new LoggerCommandHandlerDecorator<TCommand, TCommandResult>(
               new ValidationCommandHandlerDecorator<TCommand, TCommandResult>(
                   handler,
                   validator
               ),
               logger
           );

        // اجرای زنجیره
        return await decoratedHandler.HandleAsync(command, cancellationToken);

    }
     
    
}
