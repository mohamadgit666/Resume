


using Resume.Shared.Abstractions.Interfaces.Events;

namespace Resume.Shared.Abstractions.Interfaces.Bus;

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event) where TEvent : IDomainEvent;
    Task PublishAsync<TEvent>(IEnumerable<TEvent> events) where TEvent : IDomainEvent;
}
