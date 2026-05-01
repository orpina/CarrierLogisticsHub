using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Application.Quotes.DTOs;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Queries.GetQuotes;

/// <summary>
/// Query to get paginated list of shipment quotes
/// </summary>
public record GetQuotesQuery : IRequest<Result<PaginatedResult<ShipmentQuoteDto>>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
