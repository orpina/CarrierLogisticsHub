using AutoMapper;
using CarrierLogisticsHub.Application.Carriers.DTOs;
using CarrierLogisticsHub.Application.Common.Interfaces;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Domain.Entities;
using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Commands.CreateCarrier;

/// <summary>
/// Handler for CreateCarrierCommand
/// </summary>
public class CreateCarrierCommandHandler(
    ICarrierRepository carrierRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateCarrierCommand, Result<CarrierDto>>
{
    private readonly ICarrierRepository _carrierRepository = carrierRepository;
    private readonly ICurrentUserService _currentUserService = currentUserService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<CarrierDto>> Handle(CreateCarrierCommand request, CancellationToken cancellationToken)
    {
        var carrier = new Carrier
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            BaseRate = request.BaseRate,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUserService.UserId
        };

        await _carrierRepository.AddAsync(carrier, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<CarrierDto>(carrier);
        return Result<CarrierDto>.Success(dto);
    }
}
