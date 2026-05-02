using MediatR;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.ActivityTypes.Queries;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityTypesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ActivityTypesController> _logger;

    public ActivityTypesController(IMediator mediator, ILogger<ActivityTypesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all activity types
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ActivityTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ActivityTypeDto>>> GetAllActivityTypes()
    {
        try
        {
            var query = new GetAllActivityTypesQuery();
            var activityTypes = await _mediator.Send(query);
            return Ok(activityTypes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting activity types");
            return StatusCode(500, new { message = "An error occurred while loading activity types." });
        }
    }
}

