

using ErrorOr;
using Resume.Domain.Common.ValueObject;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class SocialProfileId : ValueObject
{
    public Guid Value { get; }

    private SocialProfileId() { }
    private SocialProfileId(Guid value) => Value = value;

    public static ErrorOr<SocialProfileId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.SocialProfileIdIsEmpty;

        return new SocialProfileId(guid);
    }

    public static SocialProfileId Create(Guid value) => new SocialProfileId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(SocialProfileId id) => id.Value;
}
