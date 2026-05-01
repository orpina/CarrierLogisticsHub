using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Application.Quotes.DTOs;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Commands.CreateQuote;

/// <summary>
/// Command to create a new shipment quote
/// </summary>
public record CreateQuoteCommand : IRequest<Result<ShipmentQuoteDto>>
{
    public string OriginZipCode { get; init; } = string.Empty;
    public string DestinationZipCode { get; init; } = string.Empty;
    public decimal Weight { get; init; }
    public Guid CarrierId { get; init; }
}
