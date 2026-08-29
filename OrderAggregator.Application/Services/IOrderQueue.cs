using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Application.Services;

public interface IOrderQueue
{
    public ValueTask EnqueueAsync(OrderBatch batch, CancellationToken cancellationToken);
}

public sealed record OrderBatch(
    IReadOnlyCollection<OrderItem> Items);