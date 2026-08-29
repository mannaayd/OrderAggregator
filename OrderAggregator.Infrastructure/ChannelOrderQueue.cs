using System.Threading.Channels;
using OrderAggregator.Application.Services;

namespace OrderAggregator.Infrastructure;

public class ChannelOrderQueue : IOrderQueue
{
    private readonly Channel<OrderBatch> _channel = Channel.CreateBounded<OrderBatch>(
        new BoundedChannelOptions(10_000)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait
        });

    public ValueTask EnqueueAsync(OrderBatch batch, CancellationToken cancellationToken)
        => _channel.Writer.WriteAsync(batch, cancellationToken);
}