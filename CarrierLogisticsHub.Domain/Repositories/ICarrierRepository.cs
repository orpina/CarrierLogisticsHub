namespace CarrierLogisticsHub.Domain.Repositories;

using CarrierLogisticsHub.Domain.Entities;

/// <summary>
/// Repository interface for Carrier entity operations
/// </summary>
public interface ICarrierRepository
{
    /// <summary>
    /// Gets a carrier by its unique identifier
    /// </summary>
    Task<Carrier?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of active carriers
    /// </summary>
    Task<IReadOnlyList<Carrier>> GetActiveCarriersAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of active carriers
    /// </summary>
    Task<int> GetActiveCarriersCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a carrier exists with the given id
    /// </summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new carrier
    /// </summary>
    Task AddAsync(Carrier carrier, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing carrier
    /// </summary>
    void Update(Carrier carrier);

    /// <summary>
    /// Soft deletes a carrier
    /// </summary>
    void Delete(Carrier carrier);
}
