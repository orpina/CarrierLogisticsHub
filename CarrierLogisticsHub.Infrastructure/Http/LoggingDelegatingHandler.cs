using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace CarrierLogisticsHub.Infrastructure.Http;

/// <summary>
/// HTTP delegating handler for adding correlation IDs and logging
/// </summary>
public class LoggingDelegatingHandler(ILogger<LoggingDelegatingHandler> logger) : DelegatingHandler
{
    private readonly ILogger<LoggingDelegatingHandler> _logger = logger;

    /// <summary>
    /// Sends an HTTP request asynchronously and logs request and response details, including correlation and timing
    /// information.
    /// </summary>
    /// <remarks>Adds a correlation ID and request timestamp to the outgoing request headers. Logs request and
    /// response information for diagnostic purposes. The correlation ID can be used to trace the request across
    /// systems.</remarks>
    /// <param name="request">The HTTP request message to send. Cannot be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous send operation. The task result contains the HTTP response message
    /// received from the server.</returns>
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var correlationId = Guid.NewGuid().ToString();
        var stopwatch = Stopwatch.StartNew();

        // Add correlation ID header
        request.Headers.Add("X-Correlation-ID", correlationId);
        request.Headers.Add("X-Request-Time", DateTime.UtcNow.ToString("o"));

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation(
                "HTTP Request: {Method} {Uri} | CorrelationId: {CorrelationId}",
                request.Method,
                request.RequestUri,
                correlationId);
        }

        try
        {
            var response = await base.SendAsync(request, cancellationToken);

            stopwatch.Stop();

            if (_logger.IsEnabled(LogLevel.Information))
            {
                var statusCode = (int)response.StatusCode;
                _logger.LogInformation(
                    "HTTP Response: {StatusCode} | Duration: {Duration}ms | CorrelationId: {CorrelationId}",
                    statusCode,
                    stopwatch.ElapsedMilliseconds,
                    correlationId);
            }

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            if (_logger.IsEnabled(LogLevel.Error))
            {
                _logger.LogError(
                    ex,
                    "HTTP Request Failed: {Method} {Uri} | Duration: {Duration}ms | CorrelationId: {CorrelationId}",
                    request.Method,
                    request.RequestUri,
                    stopwatch.ElapsedMilliseconds,
                    correlationId);
            }

            throw;
        }
    }
}
