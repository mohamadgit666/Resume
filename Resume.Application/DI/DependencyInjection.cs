using Microsoft.Extensions.DependencyInjection;


namespace Resume.Application.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        var types = assembly.GetTypes()
            .Where(t => !t.IsInterface && !t.IsAbstract)
            .Select(t => new
            {
                Implementation = t,
                Service = t.GetInterfaces().FirstOrDefault()
            })
            .Where(x => x.Service != null);

        foreach (var type in types)
        {
            // فقط هندلرها و سرویس‌های Application رجیستر بشن
            if (IsUseCase(type.Implementation) || type.Service.Name.EndsWith("Service"))
            {
                services.AddScoped(type.Service, type.Implementation);
            }
           
        }

        return services;
    }

    private static bool IsUseCase(Type type)
    {
        return type.GetInterfaces().Any(i =>
            i.IsGenericType &&
            (i.GetGenericTypeDefinition().Name.Contains("CommandHandler") ||
             i.GetGenericTypeDefinition().Name.Contains("QueryHandler"))
        );
    }
}
