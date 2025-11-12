using Resume.Domain.Common.ValueObject;
using ErrorOr;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class ExperienceId : ValueObject
{
    public Guid Value { get; }

    private ExperienceId() { }
    private ExperienceId(Guid value) => Value = value;

    public static ErrorOr<ExperienceId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.ExperienceIdIsEmpty;

        return new ExperienceId(guid);
    }

    public static ExperienceId Create(Guid value) => new ExperienceId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(ExperienceId id) => id.Value;
}
