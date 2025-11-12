

using ErrorOr;


namespace Resume.Shared.Abstractions.Interfaces.Bus;

public interface IQueryHandler<TQuery, TQueryResult>
     where TQuery : IQuery
     where TQueryResult : IQueryResult
{
    Task<ErrorOr<TQueryResult>> HandleAsync(TQuery query, CancellationToken cancellationToken);

}
