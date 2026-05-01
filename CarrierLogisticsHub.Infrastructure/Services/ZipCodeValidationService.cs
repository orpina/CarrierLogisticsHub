using CarrierLogisticsHub.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using System.Text.Json;

namespace CarrierLogisticsHub.Infrastructure.Services;

/// <summary>
/// ZIP code validation service using external API with resilience and caching
/// </summary>
public class ZipCodeValidationService : IZipCodeValidationService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ZipCodeValidationService> _logger;
    private readonly AsyncRetryPolicy<ZipCodeValidationResult> _retryPolicy;
    private const string CacheKeyPrefix = "zipcode_";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    public ZipCodeValidationService(
        HttpClient httpClient,
        IMemoryCache cache,
        ILogger<ZipCodeValidationService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;

        _retryPolicy = Policy<ZipCodeValidationResult>
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    if (_logger.IsEnabled(LogLevel.Warning))
                    {
                        _logger.LogWarning(
                            "ZIP code validation retry {RetryCount} after {Delay}ms due to: {Exception}",
                            retryCount,
                            timespan.TotalMilliseconds,
                            outcome.Exception?.Message);
                    }
                });
    }

    public async Task<ZipCodeValidationResult> ValidateZipCodeAsync(string zipCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(zipCode) || zipCode.Length != 5 || !zipCode.All(char.IsDigit))
        {
            return new ZipCodeValidationResult { IsValid = false, Error = "Invalid ZIP code format. Must be 5 digits." };
        }

        var cacheKey = $"{CacheKeyPrefix}{zipCode}";

        if (_cache.TryGetValue<ZipCodeValidationResult>(cacheKey, out var cachedResult))
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("ZIP code {ZipCode} found in cache", zipCode);
            }
            return cachedResult!;
        }

        try
        {
            var result = await _retryPolicy.ExecuteAsync(async () =>
            {
                var response = await _httpClient.GetAsync(
                    $"https://api.zippopotam.us/us/{zipCode}",
                    cancellationToken);

                return new ZipCodeValidationResult 
                { 
                    IsValid = response.IsSuccessStatusCode,
                    Error = response.IsSuccessStatusCode ? null : "ZIP code not found"
                };
            });

            _cache.Set(cacheKey, result, CacheDuration);
            
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("ZIP code {ZipCode} validation result: {IsValid}", zipCode, result.IsValid);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to validate ZIP code {ZipCode} after retries", zipCode);
            return new ZipCodeValidationResult { IsValid = false, Error = ex.Message };
        }
    }
}
