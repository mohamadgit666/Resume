

using ErrorOr;
using Resume.Domain.Common.BaseEntity;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Domain.Domains.Resume.Entities;

public sealed class Language : Entity<LanguageId>
{
    public string Name { get; private set; }
    public string? Level { get; private set; }

    private Language() : base(default!) { }

    private Language(LanguageId id, string name, string? level = null) : base(id)
    {
        Name = name;
        Level = level;
    }

    public static ErrorOr<Language> Create(string name, string? level, IGuidProvider guidProvider)
    {
        return new Language(
            LanguageId.Create(guidProvider.NewGuid()),
            name,
            level
        );
    }
}