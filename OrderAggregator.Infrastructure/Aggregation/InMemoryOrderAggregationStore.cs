using OrderAggregator.Application.Services;
using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Infrastructure.Aggregation;

public sealed class InMemoryOrderAggregationStore : IOrderAggregationStore
{
    private readonly Lock _lock = new();
    private readonly Dictionary<string, long> _quantitiesByProductId = new(StringComparer.Ordinal);

    public ValueTask AddAsync(OrderBatch batch, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            foreach (var item in batch.Items)
            {
                _quantitiesByProductId.TryGetValue(item.ProductId, out var currentQuantity);
                _quantitiesByProductId[item.ProductId] = currentQuantity + item.Quantity;
            }
        }

        return ValueTask.CompletedTask;
    }

    public ValueTask<IReadOnlyCollection<OrderItem>> FlushAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            if (_quantitiesByProductId.Count == 0)
            {
                return ValueTask.FromResult<IReadOnlyCollection<OrderItem>>([]);
            }

            var orders = _quantitiesByProductId
                .Select(order => new OrderItem(order.Key, order.Value))
                .ToArray();

            _quantitiesByProductId.Clear();

            return ValueTask.FromResult<IReadOnlyCollection<OrderItem>>(orders);
        }
    }
}
