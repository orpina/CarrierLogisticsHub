using AutoMapper;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Application.Quotes.DTOs;
using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Queries.GetQuoteById;

/// <summary>
/// Handler for GetQuoteByIdQuery
/// </summary>
public class GetQuoteByIdQueryHandler(IShipmentQuoteRepository quoteRepository, IMapper mapper) : IRequestHandler<GetQuoteByIdQuery, Result<ShipmentQuoteDto>>
{
    private readonly IShipmentQuoteRepository _quoteRepository = quoteRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<ShipmentQuoteDto>> Handle(GetQuoteByIdQuery request, CancellationToken cancellationToken)
    {
        var quote = await _quoteRepository.GetByIdAsync(request.Id, cancellationToken);

        if (quote == null)
            return Result<ShipmentQuoteDto>.Failure("Quote not found");

        var dto = _mapper.Map<ShipmentQuoteDto>(quote);
        return Result<ShipmentQuoteDto>.Success(dto);
    }
}
