using Mediator;
using Microsoft.AspNetCore.Mvc;
using OrderAggregator.Api.Mappers;
using OrderAggregator.Contracts.Order;

namespace OrderAggregator.Api.Controllers;

[Route("tournament/[controller]")]
[ApiController]
public class MatchController(ISender mediator) : ControllerBase
{
    [HttpPost("orders")]
    public async Task<IActionResult> AddOrders([FromBody] AddOrdersRequest request)
    {
        var response = await mediator.Send(OrderMapper.ToCommand(request));
        return Ok(response);
    }
}
