using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderAggregator.Application.Services;

namespace OrderAggregator.Infrastructure.Aggregation;

public sealed class OrderAggregationBackgroundService(
    IOrderQueue orderQueue,
    IOrderAggregationStore aggregationStore,
    IOrderSender orderSender,
    IOptions<OrderAggregationOptions> options,
    ILogger<OrderAggregationBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var flushInterval = options.Value.FlushInterval;

        logger.LogInformation("Order aggregation background service started with {FlushInterval} flush interval", flushInterval);

        using var serviceCancellation = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        var aggregationTask = AggregateIncomingOrdersAsync(serviceCancellation.Token);

        try
        {
            await FlushPeriodicallyAsync(flushInterval, serviceCancellation.Token);
        }
        finally
        {
            await serviceCancellation.CancelAsync();
            await aggregationTask;
        }
    }

    private async Task AggregateIncomingOrdersAsync(CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var batch in orderQueue.DequeueAllAsync(cancellationToken))
            {
                await aggregationStore.AddAsync(batch, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    private async Task FlushPeriodicallyAsync(TimeSpan flushInterval, CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(flushInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(cancellationToken))
            {
                await FlushAsync(cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            await FlushAsync(CancellationToken.None);
        }
    }

    private async Task FlushAsync(CancellationToken cancellationToken)
    {
        var orders = await aggregationStore.FlushAsync(cancellationToken);

        if (orders.Count == 0)
        {
            return;
        }

        await orderSender.SendAsync(orders, cancellationToken);
    }
}
