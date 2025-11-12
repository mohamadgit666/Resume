

using ErrorOr;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Resume.Infrastructure.Dispatcher.Decorator;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Infrastructure.Dispatcher.Bus;


public class QueryBus : IQueryBus
{
    private readonly IServiceProvider _serviceProvider;

    public QueryBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<ErrorOr<TQueryResult>> QueryAsync<TQuery, TQueryResult>(TQuery query, CancellationToken cancellationToken)
        where TQuery : IQuery
        where TQueryResult : IQueryResult
    {
        using var scope = _serviceProvider.CreateScope();

        // هندلر اصلی
        var handler = scope.ServiceProvider.GetService<IQueryHandler<TQuery, TQueryResult>>();
        if (handler == null)
            return Errors.BusErrors.Query.IQueryHandlerIsNull;

        // گرفتن Validator (اگه وجود داشته باشه)
        var validator = scope.ServiceProvider.GetService<IValidator<TQuery>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<LoggerQueryHandlerDecorator<TQuery, TQueryResult>>>();

        // ساخت زنجیره دکوراتورها
        IQueryHandler<TQuery, TQueryResult> decoratedHandler =
           new LoggerQueryHandlerDecorator<TQuery, TQueryResult>(
               new ValidationQueryHandlerDecorator<TQuery, TQueryResult>(
                   handler,
                   validator
               ),
          logger
           );

        // اجرای زنجیره
        return await decoratedHandler.HandleAsync(query, cancellationToken);
    }
}

