using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Application.Services;

public interface IOrderQueue
{
    ValueTask EnqueueAsync(OrderBatch batch, CancellationToken cancellationToken);

    IAsyncEnumerable<OrderBatch> DequeueAllAsync(CancellationToken cancellationToken);
}

public sealed record OrderBatch(
    IReadOnlyCollection<OrderItem> Items);
