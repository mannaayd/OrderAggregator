using Mediator;

namespace OrderAggregator.Application.Features.Order.Command;

public sealed record AddOrdersCommand(
    IReadOnlyCollection<AddOrderItemCommand> Orders) : IRequest<AddOrdersCommandResult>;

public sealed record AddOrderItemCommand(
    string ProductId,
    long Quantity);
