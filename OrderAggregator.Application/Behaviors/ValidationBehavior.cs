using FluentValidation;
using Mediator;

namespace OrderAggregator.Application.Behaviors;

public sealed class ValidationBehavior<TMessage, TResponse>(
    IEnumerable<IValidator<TMessage>> validators) : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var validationTasks = validators.Select(validator =>
            validator.ValidateAsync(message, cancellationToken));

        var validationResults = await Task.WhenAll(validationTasks);
        var validationFailures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToArray();

        if (validationFailures.Length > 0)
        {
            throw new ValidationException(validationFailures);
        }

        return await next(message, cancellationToken);
    }
}
