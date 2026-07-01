namespace EventManagement.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EventManagement.Application.DTOs.Registrations;
using EventManagement.Application.Services;
using EventManagement.Application.Results;
using EventManagement.Api.Utilities;

[ApiController]
[Route("api/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    /// <summary>
    /// Register user to an event
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Usuario")]
    [ProducesResponseType(typeof(OperationResult<RegistrationDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(OperationResult<RegistrationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterEvent(
        [FromBody] CreateRegistrationRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = IdentityHelper.GetUserId(User);
        var result = await _registrationService.RegisterAsync(request, userId, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Get my registrations
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(OperationResult<IEnumerable<RegistrationSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyRegistrations(CancellationToken cancellationToken)
    {
        var userId = IdentityHelper.GetUserId(User);
        var result = await _registrationService.GetMyRegistrationsAsync(userId, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Cancel registration
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelRegistration(Guid id, CancellationToken cancellationToken)
    {
        var userId = IdentityHelper.GetUserId(User);
        var result = await _registrationService.CancelRegistrationAsync(id, userId, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }

    /// <summary>
    /// Admin: Delete any registration
    /// </summary>
    [HttpDelete("admin/{registrationId:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AdminDeleteRegistration(Guid registrationId, CancellationToken cancellationToken)
    {
        var result = await _registrationService.AdminDeleteRegistrationAsync(registrationId, cancellationToken);
        return StatusCode((int)result.StatusCode, result);
    }
}
