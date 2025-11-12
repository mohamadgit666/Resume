using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Resume.Domain.Domains.Resume.Repository;
using Resume.Domain.Domains.Resume.Service;
using Resume.Shared.Abstractions.Interfaces.Common;
using Resume.Infrastructure.Service.Common;

namespace Resume.Infrastructure.Persistence.Sql.EF.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ResumeDbContext>(opt =>
        {
            opt.UseSqlServer(configuration.GetConnectionString("ResumeConnection"));
            opt.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });

        services.AddScoped<IResumeRepository, ResumeRepository>();

        // Register Domain Services
        services.AddScoped<ResumeDomainService>();

        // Common Utilities
        services.AddSingleton<IGuidProvider, GuidProvider>();

        return services;
    }
}
