namespace OrderAggregator.Infrastructure.Aggregation;

public sealed class OrderAggregationOptions
{
    public const string SectionName = "OrderAggregation";
    public const int MinimumFlushIntervalSeconds = 20;
    public const int DefaultQueueCapacity = 10_000;

    public int FlushIntervalSeconds { get; init; } = MinimumFlushIntervalSeconds;

    public int QueueCapacity { get; init; } = DefaultQueueCapacity;

    public TimeSpan FlushInterval => TimeSpan.FromSeconds(FlushIntervalSeconds);
}
