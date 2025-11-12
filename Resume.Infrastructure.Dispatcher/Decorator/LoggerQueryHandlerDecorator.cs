
using ErrorOr;
using Microsoft.Extensions.Logging;
using Resume.Shared.Abstractions.Interfaces.Bus;
using System.Diagnostics;
 

namespace Resume.Infrastructure.Dispatcher.Decorator;

public class LoggerQueryHandlerDecorator<TQuery, TQueryResult>
: IQueryHandler<TQuery, TQueryResult>
       where TQuery : IQuery
       where TQueryResult : IQueryResult
{
    private readonly IQueryHandler<TQuery, TQueryResult> _handler;
    private readonly ILogger<LoggerQueryHandlerDecorator<TQuery, TQueryResult>> _logger;

    public LoggerQueryHandlerDecorator(IQueryHandler<TQuery, TQueryResult> handler, ILogger<LoggerQueryHandlerDecorator<TQuery, TQueryResult>> logger)
    {
        _handler = handler;
        _logger = logger;
    }

    public async Task<ErrorOr<TQueryResult>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling Query {QueryName} with data {@Query}", typeof(TQuery).Name, query);

        var sw = Stopwatch.StartNew();
        var result = await _handler.HandleAsync(query, cancellationToken);
        sw.Stop();

        if (result.IsError)
            _logger.LogWarning("Query {QueryName} failed with errors: {Errors}", typeof(TQuery).Name, string.Join(", ", result.Errors.Select(e => e.Description)));
        else
            _logger.LogInformation("Query {QueryName} completed successfully and executed in {ElapsedMilliseconds} ms", typeof(TQuery).Name, sw.ElapsedMilliseconds);

        return result;
    }


}

