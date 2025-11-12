 
using ErrorOr;
using FluentValidation;
using Resume.Infrastructure.Dispatcher.Errors;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Infrastructure.Dispatcher.Decorator;
public class ValidationQueryHandlerDecorator<TQuery, TQueryResult>
     : IQueryHandler<TQuery, TQueryResult>
    where TQuery : IQuery
       where TQueryResult : IQueryResult
{
    private readonly IQueryHandler<TQuery, TQueryResult> _handler;
    private readonly IValidator<TQuery>? _validator;

    public ValidationQueryHandlerDecorator(
       IQueryHandler<TQuery, TQueryResult> handler,
       IValidator<TQuery>? validator = null)
    {
        _handler = handler;
        _validator = validator;
    }


    public async Task<ErrorOr<TQueryResult>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {

        if (_validator is not null)
        {
            var validationResult = await _validator.ValidateAsync(query, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .ConvertAll(failure => Error.Validation(
                        failure.PropertyName,
                        failure.ErrorMessage));

                errors.Add(BusErrors.Query.IValidationQueryHandlerIsFalse(query));
                return errors;
            }
        }

        // اگه ولیدیشن موفق بود، ادامه زنجیره
        return await _handler.HandleAsync(query, cancellationToken);


    }
}

