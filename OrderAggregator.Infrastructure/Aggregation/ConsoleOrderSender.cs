using System.Text.Json;
using Microsoft.Extensions.Logging;
using OrderAggregator.Application.Services;
using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Infrastructure.Aggregation;

public sealed class ConsoleOrderSender(
    ILogger<ConsoleOrderSender> logger) : IOrderSender
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web);

    public ValueTask SendAsync(IReadOnlyCollection<OrderItem> orders, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var json = JsonSerializer.Serialize(orders, JsonSerializerOptions);

        Console.WriteLine(json);
        logger.LogInformation("Sent {OrderCount} aggregated orders to the internal system", orders.Count);

        return ValueTask.CompletedTask;
    }
}
