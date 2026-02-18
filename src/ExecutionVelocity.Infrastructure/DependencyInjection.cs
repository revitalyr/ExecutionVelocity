using ExecutionVelocity.Core.Services;
using ExecutionVelocity.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ExecutionVelocity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Register infrastructure services
        services.AddScoped<IStorageService, MongoService>();

        // Add any other infrastructure services here
        // services.AddScoped<IRepository, Repository>();
        // services.AddScoped<IEmailService, EmailService>();

        return services;
    }
}
