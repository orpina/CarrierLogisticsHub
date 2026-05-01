using CarrierLogisticsHub.Application.Carriers.Commands.CreateCarrier;
using CarrierLogisticsHub.Application.Carriers.Commands.DeleteCarrier;
using CarrierLogisticsHub.Application.Carriers.Queries.GetCarriers;
using CarrierLogisticsHub.Application.Carriers.Queries.GetCarrierById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarrierLogisticsHub.Api.Controllers;

/// <summary>
/// Carriers management controller
/// </summary>
[Authorize]
public class CarriersController(IMediator mediator) : BaseApiController
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Get all carriers with pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCarriers([FromQuery] GetCarriersQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific carrier by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCarrierById(Guid id)
    {
        var result = await _mediator.Send(new GetCarrierByIdQuery { Id = id });
        return HandleNotFoundResult(result, "Carrier not found");
    }

    /// <summary>
    /// Create a new carrier
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCarrier([FromBody] CreateCarrierCommand command)
    {
        var result = await _mediator.Send(command);
        return HandleCreatedResult(result, nameof(GetCarrierById), new { id = result.Data?.Id }, "Failed to create carrier");
    }

    /// <summary>
    /// Soft delete a carrier
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCarrier(Guid id)
    {
        var result = await _mediator.Send(new DeleteCarrierCommand { Id = id });
        return HandleNotFoundResult(result, "Carrier not found");
    }
}
