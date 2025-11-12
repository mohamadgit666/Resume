

using Resume.Shared.Abstractions.Interfaces.Events;

namespace Resume.Domain.Domains.Resume.Events;

public class ResumeCreatedEvent : IDomainEvent
{
    public Resume Resume { get; }

    public ResumeCreatedEvent(Resume resume)
    {
        Resume = resume;
    }
}
