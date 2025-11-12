

using Resume.Domain.Common.ValueObject;
using ErrorOr;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class ResumeId : ValueObject
{
    public Guid Value { get; }

    private ResumeId() { }
    private ResumeId(Guid value)
    {
        Value = value;
    }
   
    public static ErrorOr<ResumeId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.ResumeIdIsEmpty;

        return new ResumeId(guid);
    }

    public static ResumeId Create(Guid value) => new ResumeId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
    public override string ToString() => Value.ToString();
    public static implicit operator Guid(ResumeId id) => id.Value;
}






