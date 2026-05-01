using CarrierLogisticsHub.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Security.Claims;

namespace CarrierLogisticsHub.Infrastructure.Services;

/// <summary>
/// Service for accessing current authenticated user information
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public string UserId => _httpContextAccessor.HttpContext?.User?.Claims
                               .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value
                           ?? "anonymous";

    public string? Email => _httpContextAccessor.HttpContext?.User?.Claims
                               .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

    public string? Name => _httpContextAccessor.HttpContext?.User?.Claims
                              .FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value
                          ?? _httpContextAccessor.HttpContext?.User?.Claims
                              .FirstOrDefault(c => c.Type == "preferred_username")?.Value;

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
