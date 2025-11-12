using Resume.Domain.Common.ValueObject;
using ErrorOr;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class LanguageId : ValueObject
{
    public Guid Value { get; }

    private LanguageId() { }
    private LanguageId(Guid value) => Value = value;

    public static ErrorOr<LanguageId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.LanguageIdIsEmpty;

        return new LanguageId(guid);
    }

    public static LanguageId Create(Guid value) => new LanguageId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(LanguageId id) => id.Value;
}
