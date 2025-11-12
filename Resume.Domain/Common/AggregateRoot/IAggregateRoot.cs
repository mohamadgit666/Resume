



using Resume.Shared.Abstractions.Interfaces.Events;

namespace Resume.Domain.Common.AggregateRoot;

public interface IAggregateRoot
{
    IReadOnlyList<IDomainEvent> GetChangesDomainEvents();
    void ClearDomainEvents();
}

