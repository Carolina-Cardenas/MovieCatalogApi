using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.Core.Exceptions;
using MovieCatalog.ServiceContracts;
using MovieEntity = global::MovieApi.Models.Movie;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _services;

    public MoviesController(IServiceManager services)
    {
        _services = services;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
    {
        var movies = await _services.Movies.GetAllAsync();
        return Ok(movies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieEntity>> GetMovie(int id)
    {
        var movie = await _services.Movies.GetByIdAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        return movie;
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var details = await _services.Movies.GetDetailsAsync(id);

        if (details == null)
        {
            return NotFound();
        }

        return details;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto input)
    {
        try
        {
            var updated = await _services.Movies.UpdateAsync(id, input);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (SaveConflictException)
        {
            if (!await _services.Movies.ExistsAsync(id))
            {
                return NotFound();
            }

            throw;
        }
    }

    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto input)
    {
        var result = await _services.Movies.CreateAsync(input);
        return CreatedAtAction(nameof(GetMovie), new { id = result.Id }, result);
    }

    [HttpPost("{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        var assigned = await _services.Movies.AddActorAsync(movieId, actorId);

        if (!assigned)
        {
            if (!await _services.Movies.ExistsAsync(movieId))
            {
                return NotFound("Movie not found.");
            }

            return NotFound("Actor not found.");
        }

        return NoContent();
    }

    [HttpPost("{movieId}/actors")]
    public async Task<IActionResult> SaveMovieActorRole(
        int movieId, MovieActorCreateDto input)
    {
        var result = await _services.Movies.SaveActorRoleAsync(movieId, input);

        return result switch
        {
            MovieActorRoleResult.MovieNotFound => NotFound("Movie not found."),
            MovieActorRoleResult.ActorNotFound => NotFound("Actor not found."),
            MovieActorRoleResult.Created => StatusCode(201),
            MovieActorRoleResult.Updated => NoContent(),
            _ => throw new System.InvalidOperationException("Unexpected actor role result.")
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var deleted = await _services.Movies.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}