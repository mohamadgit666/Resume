 
using Microsoft.OpenApi.Models;
using Resume.Application.DI;
using Resume.Infrastructure.Dispatcher.DI;
using Resume.Infrastructure.Persistence.Sql.EF.DI;

namespace Resume.Presentation.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        // Swagger
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Resume API",
                Version = "v1"
            });
        });

        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowOrigin", policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader());
        });

        // Application layer
        services.AddApplication();
        // Infrastructure.Dispatcher layer
        services.AddDispatcher();
        // Infrastructure.Persistence.Sql.EF layer
        services.AddInfrastructure(configuration);
        return services;
    }

    public static IApplicationBuilder UseApiConfiguration(this IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        // CORS
        app.UseCors("AllowOrigin");

        // Authorization
        app.UseAuthorization();

        // Global Exception Middleware
        app.UseGlobalException();

        // Map controllers
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });

        return app;
    }
}
