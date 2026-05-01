using CarrierLogisticsHub.Application.Carriers.DTOs;
using CarrierLogisticsHub.Application.Common.Models;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Commands.CreateCarrier;

/// <summary>
/// Command to create a new carrier
/// </summary>
public record CreateCarrierCommand : IRequest<Result<CarrierDto>>
{
    public string Name { get; init; } = string.Empty;
    public decimal BaseRate { get; init; }
}
