using ErrorOr;
using Resume.Domain.Common.BaseEntity;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Shared.Abstractions.Interfaces.Common;
 

namespace Resume.Domain.Entities;

public sealed class Skill : Entity<SkillId>
{
    public string Name { get; private set; }
    public string? Level { get; private set; }

    private Skill() : base(default!) { }

    private Skill(SkillId id, string name, string? level = null) : base(id)
    {
        Name = name;
        Level = level;
    }

    public static ErrorOr<Skill> Create(string name, string? level, IGuidProvider guidProvider)
    {
        return new Skill(
            SkillId.Create(guidProvider.NewGuid()),
            name,
            level
        );
    }
}
