namespace OrderAggregator.Contracts.Order;

public sealed record SubmitOrdersRequest(
    IReadOnlyCollection<OrderItemRequest> Orders);