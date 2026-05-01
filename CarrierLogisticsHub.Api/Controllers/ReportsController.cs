using CarrierLogisticsHub.Application.Quotes.Queries.GetMonthlySummary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarrierLogisticsHub.Api.Controllers;

/// <summary>
/// Reports controller for analytics and summaries
/// </summary>
[Authorize]
public class ReportsController(IMediator mediator) : BaseApiController
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Get monthly summary report grouped by carrier
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary([FromQuery] int? year = null, [FromQuery] int? month = null)
    {
        var now = DateTime.UtcNow;
        var targetYear = year ?? now.Year;
        var targetMonth = month ?? now.Month;

        var result = await _mediator.Send(new GetMonthlySummaryQuery
        { 
            Year = targetYear, 
            Month = targetMonth 
        });

        return Ok(result);
    }
}
