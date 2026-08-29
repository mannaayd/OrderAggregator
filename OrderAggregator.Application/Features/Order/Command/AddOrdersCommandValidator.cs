using FluentValidation;

namespace OrderAggregator.Application.Features.Order.Command;

public sealed class AddOrdersCommandValidator : AbstractValidator<AddOrdersCommand>
{
    public AddOrdersCommandValidator()
    {
        RuleFor(command => command.Orders)
            .NotEmpty();

        RuleForEach(command => command.Orders)
            .SetValidator(new AddOrderItemCommandValidator());
    }
}

public sealed class AddOrderItemCommandValidator : AbstractValidator<AddOrderItemCommand>
{
    public AddOrderItemCommandValidator()
    {
        RuleFor(order => order.ProductId)
            .NotEmpty();

        RuleFor(order => order.Quantity)
            .GreaterThan(0);
    }
}
