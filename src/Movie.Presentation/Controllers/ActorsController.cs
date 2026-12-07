using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Core.Pagination;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
   public class ActorsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ActorsController(IServiceManager services)
    {
        _services = services;
    }

    [HttpGet]
public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    if (page < 1 || pageSize < 1)
    {
        return Problem(statusCode: 400, title: "Invalid pagination", detail: "Page and pageSize must be greater than zero.");
    }

    pageSize = Math.Min(pageSize, 100);

    var result = await _services.Actors.GetPageAsync(page, pageSize);
    return Ok(result);
}

    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _services.Actors.GetByIdAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        return actor;
    }

    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto input)
    {
        var actor = await _services.Actors.CreateAsync(input);
        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto input)
    {
        var updated = await _services.Actors.UpdateAsync(id, input);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}