

using ErrorOr;


namespace Resume.Shared.Abstractions.Interfaces.Bus;

public interface IQueryBus
{
    Task<ErrorOr<TQueryResult>> QueryAsync<TQuery, TQueryResult>(TQuery query, CancellationToken cancellationToken = default)
         where TQuery : IQuery
         where TQueryResult : IQueryResult
        ;

}
