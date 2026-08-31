namespace OrderAggregator.Domain.Entities;

public sealed record OrderItem(
    string ProductId,
    long Quantity);
