using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.ServiceContracts;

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
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
    {
        var actors = await _services.Actors.GetAllAsync();
        return Ok(actors);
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