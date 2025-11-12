using Resume.Domain.Common.ValueObject;
using ErrorOr;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class ProjectId : ValueObject
{
    public Guid Value { get; }

    private ProjectId() { }
    private ProjectId(Guid value) => Value = value;

    public static ErrorOr<ProjectId> Create(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            return DomainErrors.Resume.ProjectIdIsEmpty;

        return new ProjectId(guid);
    }

    public static ProjectId Create(Guid value) => new ProjectId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(ProjectId id) => id.Value;
}
