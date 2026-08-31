using OrderAggregator.Application.Features.Order.Command;
using OrderAggregator.Contracts.Order;
using Riok.Mapperly.Abstractions;

namespace OrderAggregator.Api.Mappers;

[Mapper]
public static partial class OrderMapper
{
    public static AddOrdersCommand ToCommand(IReadOnlyCollection<OrderItemRequest> request)
    {
        return new AddOrdersCommand(request.Select(ToCommand).ToArray());
    }

    private static partial AddOrderItemCommand ToCommand(OrderItemRequest request);
}
