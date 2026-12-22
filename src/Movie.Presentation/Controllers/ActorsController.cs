using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Core.Pagination;

namespace MovieApi.Controllers;

/// <summary>Manages actors.</summary>
[Route("api/[controller]")]
[ApiController]
   public class ActorsController : ControllerBase
{
    private readonly IServiceManager _services;
    private readonly ILogger<ActorsController> _logger;

    public ActorsController(IServiceManager services, ILogger<ActorsController> logger)
    {
        _services = services;
        _logger = logger;
    }

    /// <summary>Retrieves a paginated list of actors.</summary>
    /// <param name="page">Page number, starting at 1. Defaults to 1.</param>
    /// <param name="pageSize">Number of actors per page. Defaults to 10; the maximum is 100.</param>
    /// <returns>A paged list of actors.</returns>
    /// <response code="200">The page of actors was returned.</response>
    /// <response code="400">Page or pageSize is less than 1.</response>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpGet]
public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    _logger.LogDebug("Getting actors, page {Page}, page size {PageSize}", page, pageSize);

    if (page < 1 || pageSize < 1)
    {
        _logger.LogWarning("Invalid pagination: page {Page}, page size {PageSize}", page, pageSize);
        return Problem(statusCode: 400, title: "Invalid pagination", detail: "Page and pageSize must be greater than zero.");
    }

    pageSize = Math.Min(pageSize, 100);

    var result = await _services.Actors.GetPageAsync(page, pageSize);
    return Ok(result);
}

    /// <summary>Gets an actor by ID.</summary>
    /// <param name="id">The ID of the actor.</param>
    /// <returns>The actor with the given ID.</returns>
    /// <response code="200">The actor was found.</response>
    /// <response code="404">No actor exists with the given ID.</response>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        _logger.LogDebug("Getting actor with ID {ActorId}", id);

        var actor = await _services.Actors.GetByIdAsync(id);

        if (actor == null)
        {
            _logger.LogWarning("Actor {ActorId} was not found", id);
            return NotFound();
        }

        return actor;
    }

    /// <summary>Creates a new actor.</summary>
    /// <param name="input">The data for the new actor.</param>
    /// <returns>The created actor.</returns>
    /// <response code="201">The actor was created. The Location header points to the new actor.</response>
    /// <response code="400">The request body is invalid.</response>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto input)
    {
        _logger.LogDebug("Creating a new actor");

        var actor = await _services.Actors.CreateAsync(input);

        _logger.LogInformation("Actor {ActorId} was created", actor.Id);
        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actor);
    }

    /// <summary>Updates an existing actor.</summary>
    /// <param name="id">The ID of the actor to update.</param>
    /// <param name="input">The new values for the actor.</param>
    /// <returns>No content when the update succeeds.</returns>
    /// <response code="204">The actor was updated.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="404">No actor exists with the given ID.</response>
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto input)
    {
        _logger.LogDebug("Updating actor with ID {ActorId}", id);

        var updated = await _services.Actors.UpdateAsync(id, input);

        if (!updated)
        {
            _logger.LogWarning("Cannot update: actor {ActorId} was not found", id);
            return NotFound();
        }

        _logger.LogInformation("Actor {ActorId} was updated", id);
        return NoContent();
    }
}