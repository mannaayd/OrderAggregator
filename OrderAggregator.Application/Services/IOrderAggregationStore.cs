using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Application.Services;

public interface IOrderAggregationStore
{
    ValueTask AddAsync(OrderBatch batch, CancellationToken cancellationToken);

    ValueTask<IReadOnlyCollection<OrderItem>> FlushAsync(CancellationToken cancellationToken);
}
