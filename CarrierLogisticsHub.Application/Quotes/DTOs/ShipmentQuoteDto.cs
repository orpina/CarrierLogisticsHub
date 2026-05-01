namespace CarrierLogisticsHub.Application.Quotes.DTOs;

/// <summary>
/// Data transfer object for ShipmentQuote entity
/// </summary>
public record ShipmentQuoteDto
{
    public Guid Id { get; init; }
    public Guid CarrierId { get; init; }
    public string CarrierName { get; init; } = string.Empty;
    public string OriginZipCode { get; init; } = string.Empty;
    public string DestinationZipCode { get; init; } = string.Empty;
    public decimal Weight { get; init; }
    public decimal TotalCost { get; init; }
    public DateTime CreatedAt { get; init; }
}
