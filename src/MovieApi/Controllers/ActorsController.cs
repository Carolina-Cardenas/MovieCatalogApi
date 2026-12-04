using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ActorsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
    {
        var actors = await _unitOfWork.Actors.GetAllAsync();
        return actors.Select(ToDto).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _unitOfWork.Actors.GetByIdAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        return ToDto(actor);
    }

    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto input)
    {
        var actor = new Actor
        {
            Name = input.Name,
            BirthYear = input.BirthYear
        };

        _unitOfWork.Actors.Add(actor);
        await _unitOfWork.CompleteAsync();

        var result = ToDto(actor);
        return CreatedAtAction(nameof(GetActor), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto input)
    {
        var actor = await _unitOfWork.Actors.GetByIdAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        actor.Name = input.Name;
        actor.BirthYear = input.BirthYear;

        await _unitOfWork.CompleteAsync();
        return NoContent();
    }

    private static ActorDto ToDto(Actor actor)
    {
        return new ActorDto
        {
            Id = actor.ID,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };
    }
}
