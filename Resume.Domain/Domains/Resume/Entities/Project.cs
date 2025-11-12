using ErrorOr;
using Resume.Domain.Common.BaseEntity;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Shared.Abstractions.Interfaces.Common;
 

namespace Resume.Domain.Domains.Resume.Entities;


public sealed class Project : Entity<ProjectId>
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string? Url { get; private set; }
    public DateTime? StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }

    private Project() : base(default!) { }

    private Project(ProjectId id, string name, string? description = null, string? url = null, DateTime? startDate = null, DateTime? endDate = null) : base(id)
    {
        Name = name;
        Description = description;
        Url = url;
        StartDate = startDate;
        EndDate = endDate;
    }

    public static ErrorOr<Project> Create(string name, string? description, string? url, DateTime? startDate, DateTime? endDate, IGuidProvider guidProvider)
    {
        return new Project(
            ProjectId.Create(guidProvider.NewGuid()),
            name,
            description,
            url,
            startDate,
            endDate
        );
    }
}