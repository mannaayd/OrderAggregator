using Microsoft.Extensions.DependencyInjection;
using OrderAggregator.Application.Services;

namespace OrderAggregator.Infrastructure;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<IOrderQueue, ChannelOrderQueue>();
        
        return services;
    }
}