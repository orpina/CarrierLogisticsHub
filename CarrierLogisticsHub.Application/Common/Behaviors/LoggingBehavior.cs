using MediatR;
using Microsoft.Extensions.Logging;

namespace CarrierLogisticsHub.Application.Common.Behaviors;

/// <summary>
/// Pipeline behavior for logging request execution
/// </summary>
public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            var requestName = typeof(TRequest).Name;
            logger.LogInformation("Handling {RequestName}", requestName);
        }

        var response = await next(cancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
        {
            var requestName = typeof(TRequest).Name;
            logger.LogInformation("Handled {RequestName}", requestName);
        }

        return response;
    }
}
