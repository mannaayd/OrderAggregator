namespace OrderAggregator.Contracts.Order;

public sealed record OrderItemRequest(
    string ProductId,
    long Quantity);