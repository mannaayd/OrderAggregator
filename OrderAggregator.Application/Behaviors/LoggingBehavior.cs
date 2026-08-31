using FluentValidation;
using Mediator;
using Microsoft.Extensions.Logging;

namespace OrderAggregator.Application.Behaviors;

public sealed class LoggingBehavior<TMessage, TResponse>(
    ILogger<LoggingBehavior<TMessage, TResponse>> logger) : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var messageName = typeof(TMessage).Name;

        logger.LogDebug("Handling {MessageName}", messageName);

        try
        {
            var response = await next(message, cancellationToken);

            logger.LogDebug("Handled {MessageName}", messageName);

            return response;
        }
        catch (ValidationException exception)
        {
            logger.LogWarning(exception, "Validation failed while handling {MessageName}", messageName);
            throw;
        }
        catch (OperationCanceledException exception) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogDebug(exception, "Handling {MessageName} was cancelled", messageName);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Error handling {MessageName}", messageName);
            throw;
        }
    }
}
