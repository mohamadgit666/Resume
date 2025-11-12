using Resume.Domain.Common.ValueObject;
using ErrorOr;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class JobExperienceId : ValueObject
{
    public Guid Value { get; }

    private JobExperienceId() { }
    private JobExperienceId(Guid value) => Value = value;

    public static ErrorOr<JobExperienceId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.JobExperienceIdIsEmpty;

        return new JobExperienceId(guid);
    }

    public static JobExperienceId Create(Guid value) => new JobExperienceId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(JobExperienceId id) => id.Value;
}
