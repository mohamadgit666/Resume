

using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Infrastructure.Service.Common;

public class GuidProvider : IGuidProvider
{
    public Guid NewGuid() => Guid.NewGuid();
}
