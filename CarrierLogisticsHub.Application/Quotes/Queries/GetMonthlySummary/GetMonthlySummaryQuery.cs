using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Queries.GetMonthlySummary;

public class GetMonthlySummaryQuery : IRequest<IReadOnlyList<MonthlySummaryDto>>
{
    public int Year { get; set; }
    public int Month { get; set; }
}
