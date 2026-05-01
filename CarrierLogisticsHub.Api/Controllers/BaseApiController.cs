using CarrierLogisticsHub.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarrierLogisticsHub.Api.Controllers;

/// <summary>
/// Base API controller with common functionality
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Handles a Result object and returns appropriate IActionResult
    /// </summary>
    protected IActionResult HandleResult(Result result, string defaultErrorMessage = "An error occurred")
    {
        if (result.IsSuccess)
        {
            return Ok();
        }

        return BadRequest(new { error = result.GetErrorMessage(defaultErrorMessage) });
    }

    /// <summary>
    /// Handles a Result{T} object and returns appropriate IActionResult
    /// </summary>
    protected IActionResult HandleResult<T>(Result<T> result, string defaultErrorMessage = "An error occurred")
    {
        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }

        return BadRequest(new { error = result.GetErrorMessage(defaultErrorMessage) });
    }

    /// <summary>
    /// Handles a Result{T} object for creation and returns 201 Created
    /// </summary>
    protected IActionResult HandleCreatedResult<T>(Result<T> result, string routeName, object? routeValues, string defaultErrorMessage = "An error occurred")
    {
        if (result.IsSuccess)
        {
            return CreatedAtAction(routeName, routeValues, result.Data);
        }

        return BadRequest(new { error = result.GetErrorMessage(defaultErrorMessage) });
    }

    /// <summary>
    /// Handles a Result{T} object for creation and returns 201 Created with URI
    /// </summary>
    protected IActionResult HandleCreatedResult<T>(Result<T> result, string uri, string defaultErrorMessage = "An error occurred")
    {
        if (result.IsSuccess)
        {
            return Created(uri, result.Data);
        }

        return BadRequest(new { error = result.GetErrorMessage(defaultErrorMessage) });
    }

    /// <summary>
    /// Handles a Result object for not found scenarios
    /// </summary>
    protected IActionResult HandleNotFoundResult(Result result, string defaultErrorMessage = "Resource not found")
    {
        if (result.IsSuccess)
        {
            return NoContent();
        }

        return NotFound(new { error = result.GetErrorMessage(defaultErrorMessage) });
    }

    /// <summary>
    /// Handles a Result{T} object for not found scenarios
    /// </summary>
    protected IActionResult HandleNotFoundResult<T>(Result<T> result, string defaultErrorMessage = "Resource not found")
    {
        if (result.IsSuccess && result.Data != null)
        {
            return Ok(result.Data);
        }

        return NotFound(new { error = result.GetErrorMessage(defaultErrorMessage) });
    }
}
