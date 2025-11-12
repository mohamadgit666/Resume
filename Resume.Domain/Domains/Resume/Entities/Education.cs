

using ErrorOr;
using Resume.Domain.Common.BaseEntity;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Domain.Domains.Resume.Entities;

public sealed class Education : Entity<EducationId>
{

    public string School { get; private set; }
    public string Degree { get; private set; }
    public string Institution { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }

    private Education() : base(default!) { }

    private Education(EducationId id,string school, string degree, string institution, DateTime start, DateTime? end = null) : base(id)
    {
        School = school;
        Degree = degree;
        Institution = institution;
        StartDate = start;
        EndDate = end;
    }

    public static ErrorOr<Education> Create(string school,string degree, string institution, DateTime start, DateTime? end, IGuidProvider guidProvider)
    {
        return new Education(
            EducationId.Create(guidProvider.NewGuid()),
            school,
            degree,
            institution,
            start,
            end
        );
    }
}