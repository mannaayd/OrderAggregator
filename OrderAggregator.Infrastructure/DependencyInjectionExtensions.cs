using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderAggregator.Application.Services;
using OrderAggregator.Infrastructure.Aggregation;

namespace OrderAggregator.Infrastructure;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<OrderAggregationOptions>()
            .Bind(configuration.GetSection(OrderAggregationOptions.SectionName))
            .Validate(
                options => options.FlushIntervalSeconds >= OrderAggregationOptions.MinimumFlushIntervalSeconds,
                $"Order aggregation flush interval must be at least {OrderAggregationOptions.MinimumFlushIntervalSeconds} seconds.")
            .Validate(
                options => options.QueueCapacity > 0,
                "Order queue capacity must be greater than zero.")
            .ValidateOnStart();

        services.AddSingleton<IOrderQueue, ChannelOrderQueue>();
        services.AddSingleton<IOrderAggregationStore, InMemoryOrderAggregationStore>();
        services.AddSingleton<IOrderSender, ConsoleOrderSender>();
        services.AddHostedService<OrderAggregationBackgroundService>();

        return services;
    }
}
