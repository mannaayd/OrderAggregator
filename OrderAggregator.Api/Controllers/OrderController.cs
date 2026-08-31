using Mediator;
using Microsoft.AspNetCore.Mvc;
using OrderAggregator.Api.Mappers;
using OrderAggregator.Contracts.Order;

namespace OrderAggregator.Api.Controllers;

[ApiController]
public class OrderController(ISender mediator) : ControllerBase
{
    [HttpPost("orders")]
    public async Task<IActionResult> AddOrders([FromBody] IReadOnlyCollection<OrderItemRequest> request)
    {
        var response = await mediator.Send(OrderMapper.ToCommand(request));
        return Ok(response);
    }
}
