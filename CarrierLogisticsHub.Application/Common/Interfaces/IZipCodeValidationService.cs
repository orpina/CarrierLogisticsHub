namespace CarrierLogisticsHub.Application.Common.Interfaces;

/// <summary>
/// Service for validating ZIP codes using external API
/// </summary>
public interface IZipCodeValidationService
{
    /// <summary>
    /// Validates a US ZIP code using external service
    /// </summary>
    Task<ZipCodeValidationResult> ValidateZipCodeAsync(string zipCode, CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of ZIP code validation
/// </summary>
public class ZipCodeValidationResult
{
    public bool IsValid { get; init; }
    public string? Error { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }

    public static ZipCodeValidationResult Success(string city, string state) => 
        new() { IsValid = true, City = city, State = state };

    public static ZipCodeValidationResult Failure(string error) => 
        new() { IsValid = false, Error = error };
}
