using System.Threading.Channels;
using Microsoft.Extensions.Options;
using OrderAggregator.Application.Services;
using OrderAggregator.Infrastructure.Aggregation;

namespace OrderAggregator.Infrastructure;

public sealed class ChannelOrderQueue : IOrderQueue
{
    private readonly Channel<OrderBatch> _channel;

    public ChannelOrderQueue(IOptions<OrderAggregationOptions> options)
    {
        _channel = Channel.CreateBounded<OrderBatch>(
            new BoundedChannelOptions(options.Value.QueueCapacity)
            {
                SingleReader = true,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.Wait
            });
    }

    public ValueTask EnqueueAsync(OrderBatch batch, CancellationToken cancellationToken)
        => _channel.Writer.WriteAsync(batch, cancellationToken);

    public IAsyncEnumerable<OrderBatch> DequeueAllAsync(CancellationToken cancellationToken)
        => _channel.Reader.ReadAllAsync(cancellationToken);
}
