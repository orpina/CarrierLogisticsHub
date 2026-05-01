using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Application.Quotes.DTOs;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Queries.GetQuoteById;

/// <summary>
/// Query to get a single quote by ID
/// </summary>
public record GetQuoteByIdQuery : IRequest<Result<ShipmentQuoteDto>>
{
    public Guid Id { get; init; }
}
