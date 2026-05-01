namespace CarrierLogisticsHub.Domain.Models;

/// <summary>
/// Data structure for monthly summary report
/// </summary>
public class MonthlySummaryData
{
    public string CarrierName { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal AverageWeight { get; set; }
    public int QuoteCount { get; set; }
}
