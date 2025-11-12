
using Resume.Domain.Common.BaseEntity;
using System.ComponentModel.DataAnnotations;
using Resume.Shared.Abstractions.Interfaces.Events;

namespace Resume.Domain.Common.AggregateRoot;

public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot where TId : notnull
{
    
    private readonly List<IDomainEvent> _domainEvents = new();

    protected AggregateRoot(TId id)
        : base(id) { }

    protected void AddEventChanges(IDomainEvent @event) => _domainEvents.Add(@event);
    public IReadOnlyList<IDomainEvent> GetChangesDomainEvents() => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
}
