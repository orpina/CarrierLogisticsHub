using CarrierLogisticsHub.Domain.Entities;
using CarrierLogisticsHub.Domain.Repositories;
using CarrierLogisticsHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarrierLogisticsHub.Infrastructure.Repositories;

/// <summary>
/// Implementation of ICarrierRepository
/// </summary>
public class CarrierRepository(ApplicationDbContext context) : ICarrierRepository
{
    private readonly ApplicationDbContext _context = context;

    /// <summary>
    /// Gets a carrier by its unique identifier. Returns null if not found.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<Carrier?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Carriers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    /// <summary>
    /// Asynchronously retrieves a paged list of active carriers, ordered by name.
    /// </summary>
    /// <param name="pageNumber">The one-based page number of results to retrieve. Must be greater than or equal to 1.</param>
    /// <param name="pageSize">The maximum number of carriers to include in the result. Must be greater than 0.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a read-only list of active carriers
    /// for the specified page. The list is empty if no carriers are found for the given page.</returns>
    public async Task<IReadOnlyList<Carrier>> GetActiveCarriersAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Carriers
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Asynchronously gets the number of carriers that are currently active.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the number of active carriers.</returns>
    public async Task<int> GetActiveCarriersCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Carriers
            .Where(c => c.IsActive)
            .CountAsync(cancellationToken);
    }

    /// <summary>
    /// Asynchronously determines whether a carrier with the specified identifier exists.
    /// </summary>
    /// <param name="id">The unique identifier of the carrier to check for existence.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains <see langword="true"/> if a carrier
    /// with the specified identifier exists; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Carriers
            .AnyAsync(c => c.Id == id, cancellationToken);
    }

    /// <summary>
    /// Asynchronously adds a carrier entity to the data context.
    /// </summary>
    /// <remarks>The entity is added to the context and will be inserted into the database when changes are
    /// saved. This method does not save changes to the database.</remarks>
    /// <param name="carrier">The carrier entity to add. Cannot be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous add operation.</returns>
    public async Task AddAsync(Carrier carrier, CancellationToken cancellationToken = default)
    {
        await _context.Carriers.AddAsync(carrier, cancellationToken);
    }

    /// <summary>
    /// Updates the specified carrier entity in the data context.
    /// </summary>
    /// <remarks>The changes made to the carrier entity are tracked and will be persisted to the database when
    /// the context is saved. The carrier must be attached to the context or tracked for the update to
    /// succeed.</remarks>
    /// <param name="carrier">The carrier entity to update. Cannot be null.</param>
    public void Update(Carrier carrier)
    {
        _context.Carriers.Update(carrier);
    }

    /// <summary>
    /// Marks the specified carrier as deleted and updates its deletion timestamp in the data context.
    /// </summary>
    /// <remarks>This method performs a soft delete by setting the carrier's deletion flag and timestamp. The
    /// carrier is not physically removed from the data store.</remarks>
    /// <param name="carrier">The carrier entity to mark as deleted. Cannot be null.</param>
    public void Delete(Carrier carrier)
    {
        carrier.IsDeleted = true;
        carrier.DeletedAt = DateTime.UtcNow;
        _context.Carriers.Update(carrier);
    }
}
