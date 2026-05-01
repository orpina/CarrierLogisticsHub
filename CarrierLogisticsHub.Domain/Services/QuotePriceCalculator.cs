namespace CarrierLogisticsHub.Domain.Services;

/// <summary>
/// Domain service for calculating shipment quote prices
/// </summary>
public class QuotePriceCalculator
{
    /// <summary>
    /// Calculates total cost for a shipment quote using banker's rounding
    /// </summary>
    /// <param name="baseRate">Carrier's base rate per pound in USD</param>
    /// <param name="weight">Weight of shipment in pounds</param>
    /// <returns>Total cost in USD with 2 decimal precision</returns>
    /// <exception cref="ArgumentException">Thrown when parameters are invalid</exception>
    public static decimal CalculateTotalCost(decimal baseRate, decimal weight)
    {
        if (baseRate < 0)
            throw new ArgumentException("Base rate cannot be negative", nameof(baseRate));

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero", nameof(weight));

        var totalCost = baseRate * weight;

        return Math.Round(totalCost, 2, MidpointRounding.ToEven);
    }
}
