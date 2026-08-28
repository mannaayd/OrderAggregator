using System.Reflection;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace OrderAggregator.Application;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Singleton;
            options.GenerateTypesAsInternal = true;
            options.NotificationPublisherType = typeof(Mediator.ForeachAwaitPublisher);
            options.Assemblies = [typeof(...)];
            options.PipelineBehaviors = [];
            options.StreamPipelineBehaviors = [];
            // Only available from v3.1:
            options.CachingMode = CachingMode.Eager;
        });
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        
        return services;
    }
}