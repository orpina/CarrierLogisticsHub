using AutoMapper;
using CarrierLogisticsHub.Application.Carriers.DTOs;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Queries.GetCarrierById;

/// <summary>
/// Handler for getting a carrier by ID
/// </summary>
public class GetCarrierByIdQueryHandler(ICarrierRepository carrierRepository, IMapper mapper) : IRequestHandler<GetCarrierByIdQuery, Result<CarrierDto>>
{
    private readonly ICarrierRepository _carrierRepository = carrierRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<CarrierDto>> Handle(GetCarrierByIdQuery request, CancellationToken cancellationToken)
    {
        var carrier = await _carrierRepository.GetByIdAsync(request.Id, cancellationToken);

        if (carrier == null)
        {
            return Result<CarrierDto>.Failure("Carrier not found");
        }

        var carrierDto = _mapper.Map<CarrierDto>(carrier);
        return Result<CarrierDto>.Success(carrierDto);
    }
}
