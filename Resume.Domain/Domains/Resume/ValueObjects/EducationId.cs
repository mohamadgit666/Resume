using Resume.Domain.Common.ValueObject;
using ErrorOr;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class EducationId : ValueObject
{
    public Guid Value { get; }

    private EducationId() { }
    private EducationId(Guid value) => Value = value;

    public static ErrorOr<EducationId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.EducationIdIsEmpty;

        return new EducationId(guid);
    }

    public static EducationId Create(Guid value) => new EducationId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(EducationId id) => id.Value;
}
