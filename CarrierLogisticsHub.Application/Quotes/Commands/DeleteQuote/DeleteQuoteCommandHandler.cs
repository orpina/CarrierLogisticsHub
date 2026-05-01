using CarrierLogisticsHub.Application.Common.Interfaces;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Commands.DeleteQuote;

public class DeleteQuoteCommandHandler(
    IShipmentQuoteRepository quoteRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService) : IRequestHandler<DeleteQuoteCommand, Result>
{
    private readonly IShipmentQuoteRepository _quoteRepository = quoteRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    public async Task<Result> Handle(DeleteQuoteCommand request, CancellationToken cancellationToken)
    {
        var quote = await _quoteRepository.GetByIdAsync(request.Id, cancellationToken);
        if (quote == null)
            return Result.Failure("Quote not found");

        quote.DeletedBy = _currentUserService.UserId;
        _quoteRepository.Delete(quote);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
