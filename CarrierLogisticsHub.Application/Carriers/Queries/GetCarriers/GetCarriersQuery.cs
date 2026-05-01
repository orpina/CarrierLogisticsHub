using CarrierLogisticsHub.Application.Carriers.DTOs;
using CarrierLogisticsHub.Application.Common.Models;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Queries.GetCarriers;

/// <summary>
/// Query to get paginated list of active carriers
/// </summary>
public record GetCarriersQuery : IRequest<Result<PaginatedResult<CarrierDto>>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
