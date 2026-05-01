namespace CarrierLogisticsHub.Domain.Repositories;

using CarrierLogisticsHub.Domain.Entities;
using CarrierLogisticsHub.Domain.Models;

/// <summary>
/// Repository interface for ShipmentQuote entity operations
/// </summary>
public interface IShipmentQuoteRepository
{
    /// <summary>
    /// Gets a shipment quote by its unique identifier
    /// </summary>
    Task<ShipmentQuote?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a shipment quote by its idempotency key
    /// </summary>
    Task<ShipmentQuote?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of shipment quotes
    /// </summary>
    Task<IReadOnlyList<ShipmentQuote>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of shipment quotes
    /// </summary>
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new shipment quote
    /// </summary>
    Task AddAsync(ShipmentQuote quote, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets monthly summary report data grouped by carrier
    /// </summary>
    Task<IReadOnlyList<MonthlySummaryData>> GetMonthlySummaryAsync(int year, int month, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes a shipment quote
    /// </summary>
    void Delete(ShipmentQuote quote);
}
