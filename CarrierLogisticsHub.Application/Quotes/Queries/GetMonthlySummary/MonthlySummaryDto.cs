namespace CarrierLogisticsHub.Application.Quotes.Queries.GetMonthlySummary;

public class MonthlySummaryDto
{
    public string CarrierName { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal AverageWeight { get; set; }
    public int QuoteCount { get; set; }
}
