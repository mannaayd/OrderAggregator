namespace OrderAggregator.Contracts.Order;

public sealed record AddOrdersRequest(
    IReadOnlyCollection<OrderItemRequest> Orders);