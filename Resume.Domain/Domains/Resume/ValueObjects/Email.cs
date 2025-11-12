using ErrorOr;
using Resume.Domain.Common.ValueObject;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class Email : ValueObject
{
    public string Value { get; }

    private Email() { }

    private Email(string value)
    {
        Value = value;
    }

    public static ErrorOr<Email> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return DomainErrors.Resume.EmailIsEmpty;

        if (!value.Contains("@"))
            return DomainErrors.Resume.EmailInvalidFormat;

        return new Email(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
