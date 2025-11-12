
using ErrorOr;
using Resume.Domain.Common.BaseEntity;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Domain.Domains.Resume.Entities;
 

public sealed class Experience : Entity<ExperienceId>
{
    public string Title { get; private set; }
    public string Company { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public string? Description { get; private set; }

    private Experience() : base(default!) { }

    private Experience(ExperienceId id, string title, string company, DateTime startDate, DateTime? endDate = null, string? description = null) : base(id)
    {
        Title = title;
        Company = company;
        StartDate = startDate;
        EndDate = endDate;
        Description = description;
    }

    public static ErrorOr<Experience> Create(string title, string company, DateTime startDate, DateTime? endDate, string? description, IGuidProvider guidProvider)
    {
        return new Experience(
            ExperienceId.Create(guidProvider.NewGuid()),
            title,
            company,
            startDate,
            endDate,
            description
        );
    }
}
