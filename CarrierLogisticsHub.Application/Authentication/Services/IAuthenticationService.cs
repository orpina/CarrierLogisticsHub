using CarrierLogisticsHub.Application.Authentication.DTOs;

namespace CarrierLogisticsHub.Application.Authentication.Services;

/// <summary>
/// Interface for authentication service
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Authenticate user and generate JWT token
    /// </summary>
    /// <param name="request">Login credentials</param>
    /// <returns>Login response with JWT token</returns>
    LoginResponse Login(LoginRequest request);
}
