using CarrierLogisticsHub.Application.Quotes.Commands.CreateQuote;
using CarrierLogisticsHub.Application.Quotes.Commands.DeleteQuote;
using CarrierLogisticsHub.Application.Quotes.Queries.GetQuotes;
using CarrierLogisticsHub.Application.Quotes.Queries.GetQuoteById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarrierLogisticsHub.Api.Controllers;

/// <summary>
/// Shipment quotes management controller
/// </summary>
[Authorize]
public class QuotesController(IMediator mediator) : BaseApiController
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Get all quotes with pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetQuotes([FromQuery] GetQuotesQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific quote by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQuoteById(Guid id)
    {
        var result = await _mediator.Send(new GetQuoteByIdQuery { Id = id });
        return HandleNotFoundResult(result, "Quote not found");
    }

    /// <summary>
    /// Create a new shipment quote
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateQuote([FromBody] CreateQuoteCommand command)
    {
        var result = await _mediator.Send(command);
        return HandleCreatedResult(result, nameof(GetQuoteById), new { id = result.Data?.Id }, "Failed to create quote");
    }

    /// <summary>
    /// Soft delete a quote
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteQuote(Guid id)
    {
        var result = await _mediator.Send(new DeleteQuoteCommand { Id = id });
        return HandleNotFoundResult(result, "Quote not found");
    }
}
