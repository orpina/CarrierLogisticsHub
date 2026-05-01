namespace CarrierLogisticsHub.Domain.Entities;

using CarrierLogisticsHub.Domain.Common;

/// <summary>
/// Represents a shipment quote
/// </summary>
public class ShipmentQuote : AuditableEntity
{
    /// <summary>
    /// Foreign key to the Carrier
    /// </summary>
    public Guid CarrierId { get; set; }

    /// <summary>
    /// Origin ZIP code (5 digits)
    /// </summary>
    public string OriginZipCode { get; set; } = string.Empty;

    /// <summary>
    /// Destination ZIP code (5 digits)
    /// </summary>
    public string DestinationZipCode { get; set; } = string.Empty;

    /// <summary>
    /// Weight in pounds (precision 18,2)
    /// </summary>
    public decimal Weight { get; set; }

    /// <summary>
    /// Total cost in USD (precision 18,2)
    /// Calculated as BaseRate * Weight with banker's rounding
    /// </summary>
    public decimal TotalCost { get; set; }

    /// <summary>
    /// Idempotency key to prevent duplicate quote submissions
    /// </summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>
    /// Navigation property to the carrier
    /// </summary>
    public Carrier Carrier { get; set; } = null!;
}
