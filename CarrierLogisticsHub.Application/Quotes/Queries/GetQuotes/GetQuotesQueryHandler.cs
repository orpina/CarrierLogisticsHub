using AutoMapper;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Application.Quotes.DTOs;
using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Queries.GetQuotes;

/// <summary>
/// Handler for GetQuotesQuery
/// </summary>
public class GetQuotesQueryHandler(IShipmentQuoteRepository quoteRepository, IMapper mapper) : IRequestHandler<GetQuotesQuery, Result<PaginatedResult<ShipmentQuoteDto>>>
{
    private readonly IShipmentQuoteRepository _quoteRepository = quoteRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<PaginatedResult<ShipmentQuoteDto>>> Handle(GetQuotesQuery request, CancellationToken cancellationToken)
    {
        var quotes = await _quoteRepository.GetAllAsync(request.PageNumber, request.PageSize, cancellationToken);
        var totalCount = await _quoteRepository.GetCountAsync(cancellationToken);

        var quoteDtos = _mapper.Map<IReadOnlyList<ShipmentQuoteDto>>(quotes);

        var result = new PaginatedResult<ShipmentQuoteDto>
        {
            Items = quoteDtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };

        return Result<PaginatedResult<ShipmentQuoteDto>>.Success(result);
    }
}
