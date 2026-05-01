using CarrierLogisticsHub.Domain.Repositories;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Queries.GetMonthlySummary;

public class GetMonthlySummaryQueryHandler(IShipmentQuoteRepository quoteRepository) : IRequestHandler<GetMonthlySummaryQuery, IReadOnlyList<MonthlySummaryDto>>
{
    private readonly IShipmentQuoteRepository _quoteRepository = quoteRepository;

    public async Task<IReadOnlyList<MonthlySummaryDto>> Handle(GetMonthlySummaryQuery request, CancellationToken cancellationToken)
    {
        var summaryData = await _quoteRepository.GetMonthlySummaryAsync(request.Year, request.Month, cancellationToken);

        var dtos = summaryData.Select(s => new MonthlySummaryDto
        {
            CarrierName = s.CarrierName,
            TotalCost = s.TotalCost,
            AverageWeight = s.AverageWeight,
            QuoteCount = s.QuoteCount
        }).ToList();

        return dtos;
    }
}
