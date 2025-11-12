

using ErrorOr;
using Resume.Domain.Common.BaseEntity;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Domain.Domains.Resume.Entities;

public sealed class SocialProfile : Entity<SocialProfileId>
{
    public string Platform { get; private set; }
    public string Url { get; private set; }

    private SocialProfile() : base(default!) { }

    private SocialProfile(SocialProfileId id, string platform, string url) : base(id)
    {
        Platform = platform;
        Url = url;
    }

    public static ErrorOr<SocialProfile> Create(string platform, string url, IGuidProvider guidProvider)
    {
        return new SocialProfile(
            SocialProfileId.Create(guidProvider.NewGuid()),
            platform,
            url
        );
    }
}