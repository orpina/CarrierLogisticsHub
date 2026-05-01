namespace CarrierLogisticsHub.Domain.Entities;

using CarrierLogisticsHub.Domain.Common;

/// <summary>
/// Represents a shipping carrier
/// </summary>
public class Carrier : AuditableEntity
{
    /// <summary>
    /// Name of the carrier (max 200 characters)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Base rate per pound in USD (precision 18,2)
    /// </summary>
    public decimal BaseRate { get; set; }

    /// <summary>
    /// Indicates whether the carrier is active and available for quotes
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Navigation property for shipment quotes using this carrier
    /// </summary>
    public ICollection<ShipmentQuote> ShipmentQuotes { get; set; } = [];
}
