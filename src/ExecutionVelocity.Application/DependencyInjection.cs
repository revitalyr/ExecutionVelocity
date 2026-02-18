using ExecutionVelocity.Application.Services;
using ExecutionVelocity.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using AutoMapper;

namespace ExecutionVelocity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register application services
        services.AddScoped<IReportingService, ReportingService>();
        
        // Register AutoMapper
        services.AddAutoMapper(typeof(DependencyInjection));
        
        // Register MediatR if using CQRS pattern
        // services.AddMediatR(typeof(DependencyInjection));
        
        // Add validators if using FluentValidation
        // services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        
        return services;
    }
}
