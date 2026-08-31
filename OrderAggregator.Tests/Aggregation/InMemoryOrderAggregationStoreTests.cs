using OrderAggregator.Application.Services;
using OrderAggregator.Domain.Entities;
using OrderAggregator.Infrastructure.Aggregation;
using NUnit.Framework;

namespace OrderAggregator.Tests.Aggregation;

public sealed class InMemoryOrderAggregationStoreTests
{
    [Test]
    public async Task FlushAsync_ReturnsAggregatedQuantitiesGroupedByProductId()
    {
        var store = new InMemoryOrderAggregationStore();

        await store.AddAsync(
            new OrderBatch(
            [
                new OrderItem("456", 5),
                new OrderItem("789", 42)
            ]),
            CancellationToken.None);

        await store.AddAsync(
            new OrderBatch(
            [
                new OrderItem("456", 7)
            ]),
            CancellationToken.None);

        var result = await store.FlushAsync(CancellationToken.None);

        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result.Single(order => order.ProductId == "456").Quantity, Is.EqualTo(12));
        Assert.That(result.Single(order => order.ProductId == "789").Quantity, Is.EqualTo(42));
    }

    [Test]
    public async Task FlushAsync_ClearsAggregatedState()
    {
        var store = new InMemoryOrderAggregationStore();

        await store.AddAsync(
            new OrderBatch([new OrderItem("456", 5)]),
            CancellationToken.None);

        _ = await store.FlushAsync(CancellationToken.None);
        var secondFlush = await store.FlushAsync(CancellationToken.None);

        Assert.That(secondFlush, Is.Empty);
    }
}
