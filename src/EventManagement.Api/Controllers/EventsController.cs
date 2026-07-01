namespace EventManagement.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EventManagement.Application.DTOs.Events;
using EventManagement.Application.Services;
using EventManagement.Application.Results;
using EventManagement.Api.Utilities;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    /// <summary>
    /// Get all published events
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(OperationResult<IEnumerable<EventSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEvents(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _eventService.GetPublishedAsync(cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Get event by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OperationResult<EventDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResult<EventDetailDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEventById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _eventService.GetByIdAsync(id, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Create new event (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(OperationResult<EventDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(OperationResult<EventDetailDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEvent(
        [FromBody] CreateEventRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _eventService.CreateAsync(request, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Update event (Admin only)
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(OperationResult<EventDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResult<EventDetailDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEvent(
        Guid id,
        [FromBody] UpdateEventRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _eventService.UpdateAsync(id, request, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Delete event (Admin only)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEvent(Guid id, CancellationToken cancellationToken)
    {
        var result = await _eventService.DeleteAsync(id, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Get event statistics with detailed registrations
    /// </summary>
    [HttpGet("{id:guid}/statistics")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(OperationResult<EventStatisticsDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResult<EventStatisticsDetailDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatistics(Guid id, CancellationToken cancellationToken)
    {
        var result = await _eventService.GetStatisticsDetailAsync(id, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }
}
