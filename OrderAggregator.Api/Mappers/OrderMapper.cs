using OrderAggregator.Application.Features.Order.Command;
using OrderAggregator.Contracts.Order;
using Riok.Mapperly.Abstractions;

namespace OrderAggregator.Api.Mappers;

[Mapper]
public static partial class OrderMapper
{
    public static partial AddOrdersCommand ToCommand(AddOrdersRequest request);

    private static AddOrderItemCommand ToCommand(OrderItemRequest request)
    {
        return new AddOrderItemCommand(
            request.ProductId,
            checked((int)request.Quantity));
    }
}
