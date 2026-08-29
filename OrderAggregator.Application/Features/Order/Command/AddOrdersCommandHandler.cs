using Mediator;
using Microsoft.Extensions.Logging;
using OrderAggregator.Application.Services;
using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Application.Features.Order.Command;

public class AddOrdersCommandHandler(
    IOrderQueue orderQueue,
    ILogger<AddOrdersCommandHandler> logger) : IRequestHandler<AddOrdersCommand, AddOrdersCommandResult>
{
    public async ValueTask<AddOrdersCommandResult> Handle(AddOrdersCommand request, CancellationToken cancellationToken)
    {
        var items = request.Orders
            .Select(order => new OrderItem(order.ProductId, order.Quantity))
            .ToArray();

        var batch = new OrderBatch(items);

        await orderQueue.EnqueueAsync(batch, cancellationToken);

        var addedCount = items.Length;

        logger.LogInformation("Successfully added {AddedCount} orders to the queue", addedCount);

        return new AddOrdersCommandResult(addedCount);
    }
}
