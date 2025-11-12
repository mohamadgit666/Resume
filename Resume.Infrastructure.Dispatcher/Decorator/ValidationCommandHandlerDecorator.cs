 
using ErrorOr;
using FluentValidation;
using Resume.Infrastructure.Dispatcher.Errors;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Infrastructure.Dispatcher.Decorator;
public class ValidationCommandHandlerDecorator<TCommand, TCommandResult>
     : ICommandHandler<TCommand, TCommandResult>
    where TCommand : ICommand
       where TCommandResult : ICommandResult
{
    private readonly ICommandHandler<TCommand, TCommandResult> _handler;
    private readonly IValidator<TCommand>? _validator;

    public ValidationCommandHandlerDecorator(
       ICommandHandler<TCommand, TCommandResult> handler,
       IValidator<TCommand>? validator = null)
    {
        _handler = handler;
        _validator = validator;
    }


    public async Task<ErrorOr<TCommandResult>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {

        if (_validator is not null)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .ConvertAll(failure => Error.Validation(
                        failure.PropertyName,
                        failure.ErrorMessage));

                errors.Add(BusErrors.Command.IValidationCommandHandlerIsFalse(command));
                return errors;
            }
        }

        // اگه ولیدیشن موفق بود، ادامه زنجیره
        return await _handler.HandleAsync(command, cancellationToken);


    }
}

