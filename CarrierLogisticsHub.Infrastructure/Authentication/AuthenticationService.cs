using CarrierLogisticsHub.Application.Authentication.DTOs;
using CarrierLogisticsHub.Application.Authentication.Services;
using System.Security.Claims;

namespace CarrierLogisticsHub.Infrastructure.Authentication;

/// <summary>
/// Authentication service implementation with hardcoded user
/// </summary>
public class AuthenticationService(IJwtTokenService jwtTokenService) : IAuthenticationService
{
    private readonly IJwtTokenService _jwtTokenService = jwtTokenService;

    // Hardcoded user credentials
    private const string ValidUsername = "admin";
    private const string ValidPassword = "Admin123!";
    private const string ValidFullName = "System Administrator";

    public LoginResponse Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new UnauthorizedAccessException("Username and password are required");
        }

        if (request.Username != ValidUsername || request.Password != ValidPassword)
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, request.Username),
            new(ClaimTypes.NameIdentifier, request.Username),
            new("FullName", ValidFullName)
        };

        var token = _jwtTokenService.GenerateToken(claims);

        return new LoginResponse
        {
            Token = token,
            FullName = ValidFullName,
            Username = request.Username
        };
    }
}
