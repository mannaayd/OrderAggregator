using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using OrderAggregator.Application.Features.Order.Command;
using OrderAggregator.Application.Services;
using OrderAggregator.Domain.Entities;

namespace OrderAggregator.Tests.Features.Order.Command;

public sealed class AddOrdersCommandHandlerTests
{
    [Test]
    public async Task Handle_EnqueuesBatchAndReturnsAddedCount()
    {
        var queue = new CapturingOrderQueue();
        var handler = new AddOrdersCommandHandler(
            queue,
            NullLogger<AddOrdersCommandHandler>.Instance);

        var result = await handler.Handle(
            new AddOrdersCommand(
            [
                new AddOrderItemCommand("456", 5),
                new AddOrderItemCommand("789", 42)
            ]),
            CancellationToken.None);

        Assert.That(result.AddedCount, Is.EqualTo(2));
        Assert.That(queue.Batch, Is.Not.Null);
        Assert.That(queue.Batch!.Items, Has.Count.EqualTo(2));
        Assert.That(queue.Batch.Items, Has.Some.Matches<OrderItem>(order => order.ProductId == "456" && order.Quantity == 5));
        Assert.That(queue.Batch.Items, Has.Some.Matches<OrderItem>(order => order.ProductId == "789" && order.Quantity == 42));
    }

    private sealed class CapturingOrderQueue : IOrderQueue
    {
        public OrderBatch? Batch { get; private set; }

        public ValueTask EnqueueAsync(OrderBatch batch, CancellationToken cancellationToken)
        {
            Batch = batch;
            return ValueTask.CompletedTask;
        }

        public async IAsyncEnumerable<OrderBatch> DequeueAllAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
            yield break;
        }
    }
}
