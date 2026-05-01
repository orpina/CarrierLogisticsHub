using CarrierLogisticsHub.Domain.Entities;
using CarrierLogisticsHub.Domain.Models;
using CarrierLogisticsHub.Domain.Repositories;
using CarrierLogisticsHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarrierLogisticsHub.Infrastructure.Repositories;

/// <summary>
/// Implementation of IShipmentQuoteRepository
/// </summary>
public class ShipmentQuoteRepository(ApplicationDbContext context) : IShipmentQuoteRepository
{
    private readonly ApplicationDbContext _context = context;

    /// <summary>
    /// Asynchronously retrieves a shipment quote by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the shipment quote to retrieve.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the shipment quote with the
    /// specified identifier, or <see langword="null"/> if no matching quote is found.</returns>
    public async Task<ShipmentQuote?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ShipmentQuotes
            .Include(q => q.Carrier)
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    /// <summary>
    /// asynchronously retrieves a shipment quote by its idempotency key. This method is useful for ensuring that
    /// </summary>
    /// <param name="idempotencyKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<ShipmentQuote?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return await _context.ShipmentQuotes
            .Include(q => q.Carrier)
            .FirstOrDefaultAsync(q => q.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    /// <summary>
    /// Asynchronously retrieves a paged list of shipment quotes, ordered by creation date in descending order.
    /// </summary>
    /// <remarks>The returned shipment quotes include related carrier information. This method does not track
    /// the retrieved entities in the context.</remarks>
    /// <param name="pageNumber">The one-based page number of results to retrieve. Must be greater than or equal to 1.</param>
    /// <param name="pageSize">The maximum number of shipment quotes to include in the result. Must be greater than 0.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a read-only list of shipment quotes
    /// for the specified page. The list will be empty if no shipment quotes are found for the given page.</returns>
    public async Task<IReadOnlyList<ShipmentQuote>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.ShipmentQuotes
            .Include(q => q.Carrier)
            .OrderByDescending(q => q.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Asynchronously retrieves the total number of shipment quotes in the data store.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the total count of shipment quotes.</returns>
    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ShipmentQuotes.CountAsync(cancellationToken);
    }

    /// <summary>
    /// Asynchronously retrieves a summary of shipment quotes for each carrier within the specified month and year.
    /// </summary>
    /// <remarks>The summary includes the total cost, average weight, and quote count for each carrier. The
    /// operation is performed using a read-only query and does not track changes in the context.</remarks>
    /// <param name="year">The year for which to retrieve the monthly summary. Must be a valid four-digit year.</param>
    /// <param name="month">The month for which to retrieve the summary. Must be an integer from 1 (January) to 12 (December).</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a read-only list of monthly summary
    /// data for each carrier. The list is empty if no shipment quotes exist for the specified period.</returns>
    public async Task<IReadOnlyList<MonthlySummaryData>> GetMonthlySummaryAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);

        return await _context.ShipmentQuotes
            .Include(q => q.Carrier)
            .Where(q => q.CreatedAt >= startDate && q.CreatedAt < endDate)
            .GroupBy(q => q.Carrier.Name)
            .Select(g => new MonthlySummaryData
            {
                CarrierName = g.Key,
                TotalCost = g.Sum(q => q.TotalCost),
                AverageWeight = g.Average(q => q.Weight),
                QuoteCount = g.Count()
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Asynchronously adds a shipment quote to the data context.
    /// </summary>
    /// <param name="quote">The shipment quote to add to the context. Cannot be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous add operation.</returns>
    public async Task AddAsync(ShipmentQuote quote, CancellationToken cancellationToken = default)
    {
        await _context.ShipmentQuotes.AddAsync(quote, cancellationToken);
    }

    /// <summary>
    /// Marks the specified shipment quote as deleted and updates its deletion timestamp.
    /// </summary>
    /// <remarks>This method sets the quote's deletion flag and timestamp, and updates the entity in the data
    /// context. The changes are not persisted to the database until the context is saved.</remarks>
    /// <param name="quote">The shipment quote to mark as deleted. Cannot be null.</param>
    public void Delete(ShipmentQuote quote)
    {
        quote.IsDeleted = true;
        quote.DeletedAt = DateTime.UtcNow;
        _context.ShipmentQuotes.Update(quote);
    }
}
