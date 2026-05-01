using CarrierLogisticsHub.Application.Common.Interfaces;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Commands.DeleteCarrier;

public class DeleteCarrierCommandHandler(
    ICarrierRepository carrierRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService) : IRequestHandler<DeleteCarrierCommand, Result>
{
    private readonly ICarrierRepository _carrierRepository = carrierRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    public async Task<Result> Handle(DeleteCarrierCommand request, CancellationToken cancellationToken)
    {
        var carrier = await _carrierRepository.GetByIdAsync(request.Id, cancellationToken);
        if (carrier == null)
            return Result.Failure("Carrier not found");

        carrier.DeletedBy = _currentUserService.UserId;
        _carrierRepository.Delete(carrier);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
