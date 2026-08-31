using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using OrderAggregator.Api;

namespace OrderAggregator.Tests.Api;

public sealed class GlobalExceptionHandlerTests
{
    [Test]
    public async Task TryHandleAsync_MapsValidationExceptionToBadRequestProblemDetails()
    {
        var problemDetailsService = new CapturingProblemDetailsService();
        var handler = new GlobalExceptionHandler(
            problemDetailsService,
            NullLogger<GlobalExceptionHandler>.Instance);

        var exception = new ValidationException(
        [
            new ValidationFailure("Orders", "Orders must not be empty.")
        ]);

        var httpContext = new DefaultHttpContext();

        var handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

        Assert.That(handled, Is.True);
        Assert.That(httpContext.Response.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
        Assert.That(problemDetailsService.Context, Is.Not.Null);
        Assert.That(problemDetailsService.Context!.ProblemDetails, Is.TypeOf<ValidationProblemDetails>());

        var validationProblemDetails = (ValidationProblemDetails)problemDetailsService.Context.ProblemDetails;
        Assert.That(validationProblemDetails.Errors["Orders"], Is.EqualTo(new[] { "Orders must not be empty." }));
    }

    [Test]
    public async Task TryHandleAsync_MapsUnexpectedExceptionToInternalServerErrorProblemDetails()
    {
        var problemDetailsService = new CapturingProblemDetailsService();
        var handler = new GlobalExceptionHandler(
            problemDetailsService,
            NullLogger<GlobalExceptionHandler>.Instance);

        var httpContext = new DefaultHttpContext();

        var handled = await handler.TryHandleAsync(
            httpContext,
            new InvalidOperationException("Unexpected failure."),
            CancellationToken.None);

        Assert.That(handled, Is.True);
        Assert.That(httpContext.Response.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));
        Assert.That(problemDetailsService.Context, Is.Not.Null);
        Assert.That(problemDetailsService.Context!.ProblemDetails.Status, Is.EqualTo(StatusCodes.Status500InternalServerError));
    }

    [Test]
    public async Task TryHandleAsync_MapsRequestAbortedCancellationToClientClosedRequestWithoutProblemDetails()
    {
        var problemDetailsService = new CapturingProblemDetailsService();
        var handler = new GlobalExceptionHandler(
            problemDetailsService,
            NullLogger<GlobalExceptionHandler>.Instance);

        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        var httpContext = new DefaultHttpContext
        {
            RequestAborted = cancellationTokenSource.Token
        };

        var handled = await handler.TryHandleAsync(
            httpContext,
            new OperationCanceledException(cancellationTokenSource.Token),
            CancellationToken.None);

        Assert.That(handled, Is.True);
        Assert.That(httpContext.Response.StatusCode, Is.EqualTo(StatusCodes.Status499ClientClosedRequest));
        Assert.That(problemDetailsService.Context, Is.Null);
    }

    private sealed class CapturingProblemDetailsService : IProblemDetailsService
    {
        public ProblemDetailsContext? Context { get; private set; }

        public ValueTask WriteAsync(ProblemDetailsContext context)
        {
            Context = context;
            return ValueTask.CompletedTask;
        }

        public ValueTask<bool> TryWriteAsync(ProblemDetailsContext context)
        {
            Context = context;
            return ValueTask.FromResult(true);
        }
    }
}
