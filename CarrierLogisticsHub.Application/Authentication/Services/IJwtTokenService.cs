using System.Security.Claims;

namespace CarrierLogisticsHub.Application.Authentication.Services;

/// <summary>
/// Interface for JWT token service
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Generate JWT token with claims
    /// </summary>
    /// <param name="claims">User claims</param>
    /// <returns>JWT token string</returns>
    string GenerateToken(IEnumerable<Claim> claims);
}
