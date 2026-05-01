namespace CarrierLogisticsHub.Application.Carriers.DTOs;

/// <summary>
/// Data transfer object for Carrier entity
/// </summary>
public record CarrierDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal BaseRate { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}
