using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Application.Services;

public interface IOrderSender
{
    ValueTask SendAsync(IReadOnlyCollection<OrderItem> orders, CancellationToken cancellationToken);
}
