using Microsoft.Extensions.DependencyInjection;
using Resume.Infrastructure.Dispatcher.Bus;
using Resume.Infrastructure.Dispatcher.Decorator;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Infrastructure.Dispatcher.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddDispatcher(this IServiceCollection services)
    {
        // ثبت Busها
        services.AddScoped<ICommandBus, CommandBus>();
        services.AddScoped<IQueryBus, QueryBus>();

        // ✅ Decorator برای CommandHandlers
        services.TryDecorate(typeof(ICommandHandler<,>), typeof(ValidationCommandHandlerDecorator<,>));
        services.TryDecorate(typeof(ICommandHandler<,>), typeof(LoggerCommandHandlerDecorator<,>));

        return services;
    }
}
