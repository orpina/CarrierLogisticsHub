using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Application.Carriers.DTOs;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Queries.GetCarrierById;

/// <summary>
/// Query to get a carrier by ID
/// </summary>
public class GetCarrierByIdQuery : IRequest<Result<CarrierDto>>
{
    public Guid Id { get; set; }
}
