using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Json;
using OrderAggregator.Contracts.Order;

var options = LoadTestOptions.Parse(args);
var plannedRequests = (int)Math.Ceiling(options.Duration.TotalSeconds * options.TargetRequestsPerSecond);

using var cancellationTokenSource = new CancellationTokenSource(options.Duration);
using var httpClient = new HttpClient
{
    BaseAddress = options.BaseAddress,
    Timeout = options.RequestTimeout
};
using var concurrencyLimiter = new SemaphoreSlim(options.MaxConcurrency);

var metrics = new LoadTestMetrics();
var stopwatch = Stopwatch.StartNew();

Console.WriteLine("OrderAggregator load test started");
Console.WriteLine($"URL: {new Uri(options.BaseAddress, options.Endpoint)}");
Console.WriteLine($"Duration: {options.Duration}");
Console.WriteLine($"Target orders/sec: {options.TargetOrdersPerSecond}");
Console.WriteLine($"Target requests/sec: {options.TargetRequestsPerSecond:F2}");
Console.WriteLine($"Batch size: {options.BatchSize}");
Console.WriteLine($"Product count: {options.ProductCount}");
Console.WriteLine($"Max concurrency: {options.MaxConcurrency}");

var requestInterval = TimeSpan.FromSeconds(1 / options.TargetRequestsPerSecond);
var nextRequestAt = Stopwatch.GetTimestamp();
var requests = new List<Task>(plannedRequests);

try
{
    for (var requestIndex = 0; requestIndex < plannedRequests; requestIndex++)
    {
        if (cancellationTokenSource.IsCancellationRequested)
        {
            break;
        }

        await WaitUntilAsync(nextRequestAt, cancellationTokenSource.Token);
        nextRequestAt += (long)(requestInterval.TotalSeconds * Stopwatch.Frequency);

        await concurrencyLimiter.WaitAsync(cancellationTokenSource.Token);

        requests.Add(Task.Run(async () =>
        {
            try
            {
                await SendRequestAsync(httpClient, options, metrics, cancellationTokenSource.Token);
            }
            finally
            {
                concurrencyLimiter.Release();
            }
        }, CancellationToken.None));
    }
}
catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
{
}

await Task.WhenAll(requests);

stopwatch.Stop();

PrintSummary(metrics, stopwatch.Elapsed, options);

static async Task SendRequestAsync(
    HttpClient httpClient,
    LoadTestOptions options,
    LoadTestMetrics metrics,
    CancellationToken cancellationToken)
{
    var orders = CreateOrders(options);
    var requestStopwatch = Stopwatch.StartNew();

    try
    {
        using var response = await httpClient.PostAsJsonAsync(options.Endpoint, orders, cancellationToken);

        requestStopwatch.Stop();
        metrics.RecordResponse(response.IsSuccessStatusCode, requestStopwatch.Elapsed, orders.Count);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
        }
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
    }
    catch (Exception exception)
    {
        requestStopwatch.Stop();
        metrics.RecordException(requestStopwatch.Elapsed);
        Console.WriteLine($"{exception.GetType().Name}: {exception.Message}");
    }
}

static IReadOnlyCollection<OrderItemRequest> CreateOrders(LoadTestOptions options)
{
    var orders = new OrderItemRequest[options.BatchSize];

    for (var index = 0; index < orders.Length; index++)
    {
        orders[index] = new OrderItemRequest(
            Random.Shared.Next(1, options.ProductCount + 1).ToString(),
            Random.Shared.NextInt64(1, options.MaxQuantity + 1));
    }

    return orders;
}

static async Task WaitUntilAsync(long timestamp, CancellationToken cancellationToken)
{
    var delay = timestamp - Stopwatch.GetTimestamp();

    if (delay <= 0)
    {
        return;
    }

    await Task.Delay(TimeSpan.FromSeconds((double)delay / Stopwatch.Frequency), cancellationToken);
}

static void PrintSummary(LoadTestMetrics metrics, TimeSpan elapsed, LoadTestOptions options)
{
    var totalRequests = metrics.SuccessfulRequests + metrics.FailedRequests + metrics.Exceptions;
    var requestsPerSecond = totalRequests / elapsed.TotalSeconds;
    var ordersPerSecond = metrics.AcceptedOrders / elapsed.TotalSeconds;
    var latencies = metrics.LatenciesMs.ToArray();
    Array.Sort(latencies);

    Console.WriteLine();
    Console.WriteLine("Summary");
    Console.WriteLine($"Elapsed: {elapsed}");
    Console.WriteLine($"Target requests: {options.TargetRequestsPerSecond:F2}/sec");
    Console.WriteLine($"Target orders: {options.TargetOrdersPerSecond}/sec");
    Console.WriteLine($"Requests: {totalRequests}");
    Console.WriteLine($"Successful requests: {metrics.SuccessfulRequests}");
    Console.WriteLine($"Failed HTTP requests: {metrics.FailedRequests}");
    Console.WriteLine($"Exceptions: {metrics.Exceptions}");
    Console.WriteLine($"Accepted orders: {metrics.AcceptedOrders}");
    Console.WriteLine($"Requests/sec: {requestsPerSecond:F2}");
    Console.WriteLine($"Orders/sec: {ordersPerSecond:F2}");
    Console.WriteLine($"Latency avg ms: {Average(latencies):F2}");
    Console.WriteLine($"Latency p50 ms: {Percentile(latencies, 0.50):F2}");
    Console.WriteLine($"Latency p95 ms: {Percentile(latencies, 0.95):F2}");
    Console.WriteLine($"Latency p99 ms: {Percentile(latencies, 0.99):F2}");
    Console.WriteLine($"Latency max ms: {(latencies.Length == 0 ? 0 : latencies[^1])}");
}

static double Average(int[] values)
{
    return values.Length == 0 ? 0 : values.Average();
}

static double Percentile(int[] sortedValues, double percentile)
{
    if (sortedValues.Length == 0)
    {
        return 0;
    }

    var index = (int)Math.Ceiling(percentile * sortedValues.Length) - 1;
    return sortedValues[Math.Clamp(index, 0, sortedValues.Length - 1)];
}

internal sealed record LoadTestOptions(
    Uri BaseAddress,
    string Endpoint,
    TimeSpan Duration,
    int TargetOrdersPerSecond,
    int BatchSize,
    int ProductCount,
    long MaxQuantity,
    int MaxConcurrency,
    TimeSpan RequestTimeout)
{
    public double TargetRequestsPerSecond => (double)TargetOrdersPerSecond / BatchSize;

    public static LoadTestOptions Parse(string[] args)
    {
        var values = ParseArgs(args);

        return new LoadTestOptions(
            new Uri(Get(values, "base-url", "http://localhost:5027")),
            Get(values, "endpoint", "/orders"),
            TimeSpan.FromSeconds(GetInt(values, "duration-seconds", 60)),
            GetInt(values, "target-orders-per-second", 300),
            GetInt(values, "batch-size", 10),
            GetInt(values, "product-count", 300),
            GetLong(values, "max-quantity", 50),
            GetInt(values, "max-concurrency", 32),
            TimeSpan.FromSeconds(GetInt(values, "request-timeout-seconds", 10)));
    }

    private static Dictionary<string, string> ParseArgs(string[] args)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (var index = 0; index < args.Length; index++)
        {
            var arg = args[index];

            if (!arg.StartsWith("--", StringComparison.Ordinal))
            {
                continue;
            }

            var key = arg[2..];

            if (index + 1 >= args.Length)
            {
                throw new ArgumentException($"Missing value for argument '{arg}'.");
            }

            values[key] = args[++index];
        }

        return values;
    }

    private static string Get(Dictionary<string, string> values, string key, string defaultValue)
    {
        return values.TryGetValue(key, out var value) ? value : defaultValue;
    }

    private static int GetInt(Dictionary<string, string> values, string key, int defaultValue)
    {
        return values.TryGetValue(key, out var value) ? int.Parse(value) : defaultValue;
    }

    private static long GetLong(Dictionary<string, string> values, string key, long defaultValue)
    {
        return values.TryGetValue(key, out var value) ? long.Parse(value) : defaultValue;
    }
}

internal sealed class LoadTestMetrics
{
    private long _successfulRequests;
    private long _failedRequests;
    private long _exceptions;
    private long _acceptedOrders;

    public ConcurrentBag<int> LatenciesMs { get; } = [];

    public long SuccessfulRequests => Interlocked.Read(ref _successfulRequests);

    public long FailedRequests => Interlocked.Read(ref _failedRequests);

    public long Exceptions => Interlocked.Read(ref _exceptions);

    public long AcceptedOrders => Interlocked.Read(ref _acceptedOrders);

    public void RecordResponse(bool success, TimeSpan latency, int orderCount)
    {
        LatenciesMs.Add((int)latency.TotalMilliseconds);

        if (success)
        {
            Interlocked.Increment(ref _successfulRequests);
            Interlocked.Add(ref _acceptedOrders, orderCount);
            return;
        }

        Interlocked.Increment(ref _failedRequests);
    }

    public void RecordException(TimeSpan latency)
    {
        LatenciesMs.Add((int)latency.TotalMilliseconds);
        Interlocked.Increment(ref _exceptions);
    }
}
