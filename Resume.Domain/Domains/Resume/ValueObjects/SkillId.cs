using Resume.Domain.Common.ValueObject;
using ErrorOr;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class SkillId : ValueObject
{
    public Guid Value { get; }

    private SkillId() { }
    private SkillId(Guid value) => Value = value;

    public static ErrorOr<SkillId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.SkillIdIsEmpty;

        return new SkillId(guid);
    }

    public static SkillId Create(Guid value) => new SkillId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(SkillId id) => id.Value;
}
