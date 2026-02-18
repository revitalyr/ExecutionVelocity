using Microsoft.Extensions.DependencyInjection;
using ExecutionVelocity.Core.Services;

namespace ExecutionVelocity.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        // Register core services with clean implementations
        services.AddScoped<IStatusEngine, StatusEngine>();
        services.AddScoped<ISnapshotService, SnapshotService>();
        services.AddScoped<IVelocityEngine, VelocityEngine>();
        services.AddScoped<IBottleneckDetector, BottleneckDetector>();
        return services;
    }
}