using AutoMapper;
using CarrierLogisticsHub.Application.Carriers.DTOs;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Queries.GetCarriers;

/// <summary>
/// Handler for GetCarriersQuery
/// </summary>
public class GetCarriersQueryHandler(ICarrierRepository carrierRepository, IMapper mapper) : IRequestHandler<GetCarriersQuery, Result<PaginatedResult<CarrierDto>>>
{
    private readonly ICarrierRepository _carrierRepository = carrierRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<PaginatedResult<CarrierDto>>> Handle(GetCarriersQuery request, CancellationToken cancellationToken)
    {
        var carriers = await _carrierRepository.GetActiveCarriersAsync(request.PageNumber, request.PageSize, cancellationToken);
        var totalCount = await _carrierRepository.GetActiveCarriersCountAsync(cancellationToken);

        var carrierDtos = _mapper.Map<IReadOnlyList<CarrierDto>>(carriers);

        var result = new PaginatedResult<CarrierDto>
        {
            Items = carrierDtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };

        return Result<PaginatedResult<CarrierDto>>.Success(result);
    }
}
