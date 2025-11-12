
using ErrorOr;
using Resume.Domain.Common.BaseEntity;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Domain.Domains.Resume.Entities;
 

public sealed class JobExperience : Entity<JobExperienceId>
{
    public string Title { get; private set; }
    public string Company { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }

    private JobExperience() : base(default!) { }

    private JobExperience(JobExperienceId id, string title, string company, DateTime startDate, DateTime? endDate = null) : base(id)
    {
        Title = title;
        Company = company;
        StartDate = startDate;
        EndDate = endDate;
    }

    public static ErrorOr<JobExperience> Create(string title, string company, DateTime startDate, DateTime? endDate, IGuidProvider guidProvider)
    {
        return new JobExperience(
            JobExperienceId.Create(guidProvider.NewGuid()),
            title,
            company,
            startDate,
            endDate
        );
    }
}
