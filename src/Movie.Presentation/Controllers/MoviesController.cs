using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.Core.Exceptions;
using MovieCatalog.ServiceContracts;
using MovieEntity = global::MovieApi.Models.Movie;
using MovieCatalog.Core.Pagination;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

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
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    if (page < 1 || pageSize < 1)
    {
        return Problem(statusCode: 400, title: "Invalid pagination", detail: "Page and pageSize must be greater than zero.");
    }

    pageSize = Math.Min(pageSize, 100);

    var result = await _services.Movies.GetPageAsync(page, pageSize);
    return Ok(result);
}

    [HttpGet("{id}")]
    [HttpGet("~/api/v{version:apiVersion}/movies/{id}", Order = 1)]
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
        var result = await _services.Movies.UpdateAsync(id, input);

        return result switch
        {
            MovieUpdateResult.MovieNotFound => NotFound(),
            MovieUpdateResult.InvalidGenre => Problem(
                statusCode: 400,
                title: "Invalid genre",
                detail: $"Genre with ID {input.GenreId} does not exist."),
            MovieUpdateResult.DocumentaryBudgetLimitExceeded => Problem(
                statusCode: 400,
                title: "Documentary budget limit exceeded",
                detail: "A documentary can have a budget of at most 1,000,000."),
            MovieUpdateResult.DocumentaryActorLimitExceeded => Problem(
                statusCode: 409,
                title: "Documentary actor limit exceeded",
                detail: "A documentary can have at most 10 actors."),
            MovieUpdateResult.Updated => NoContent(),
            _ => throw new InvalidOperationException("Unexpected movie update result.")
        };
    }
    catch (SaveConflictException)
    {
        if (!await _services.Movies.ExistsAsync(id))
        {
            return NotFound();
        }

        throw;
    }
    catch (DuplicateMovieTitleException)
    {
        return Problem(
            statusCode: 409,
            title: "Duplicate movie title",
            detail: "A movie with this title already exists.");
    }
}

[HttpPatch("{id}")]
[Consumes("application/json-patch+json")]
public async Task<IActionResult> PatchMovie(
    int id, [FromBody] JsonPatchDocument<MoviePatchDto> patch)
{
    if (patch.Operations.Count == 0 || patch.Operations.Any(operation =>
            operation.op != "replace" ||
            (operation.path != "/title" && operation.path != "/details/budget")))
    {
        return Problem(
            statusCode: 400,
            title: "Invalid patch",
            detail: "Use replace with /title or /details/budget.");
    }

    var changes = new MoviePatchDto();

    patch.ApplyTo(changes, error =>
        ModelState.AddModelError("patch", error.ErrorMessage));

    if (!ModelState.IsValid)
    {
        return ValidationProblem(ModelState);
    }

    if (patch.Operations.Any(operation => operation.path == "/title") &&
        string.IsNullOrWhiteSpace(changes.Title))
    {
        return Problem(statusCode: 400, title: "Title cannot be empty.");
    }

    if (patch.Operations.Any(operation => operation.path == "/details/budget") &&
        changes.Details.Budget == null)
    {
        return Problem(statusCode: 400, title: "Budget must be a number.");
    }

    try
    {
        var result = await _services.Movies.PatchAsync(id, changes);

        return result switch
        {
            MoviePatchResult.MovieNotFound => NotFound(),
            MoviePatchResult.DetailsNotFound => Problem(
                statusCode: 404, title: "Movie details not found"),
            MoviePatchResult.NegativeBudget => Problem(
                statusCode: 400, title: "Budget cannot be negative"),
            MoviePatchResult.DocumentaryBudgetLimitExceeded => Problem(
                statusCode: 400,
                title: "Documentary budget limit exceeded",
                detail: "A documentary can have a budget of at most 1,000,000."),
            MoviePatchResult.Updated => NoContent(),
            _ => throw new InvalidOperationException("Unexpected movie patch result.")
        };
    }
    catch (DuplicateMovieTitleException)
    {
        return Problem(
            statusCode: 409,
            title: "Duplicate movie title",
            detail: "A movie with this title already exists.");
    }
}

    [HttpPost]
public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto input)
{
    try
    {
        var result = await _services.Movies.CreateAsync(input);

        if (result == null)
        {
            return Problem(
                statusCode: 400,
                title: "Invalid genre",
                detail: $"Genre with ID {input.GenreId} does not exist.");
        }

        return CreatedAtAction(nameof(GetMovie), new { id = result.Id }, result);
    }
    catch (DuplicateMovieTitleException)
    {
        return Problem(
            statusCode: 409,
            title: "Duplicate movie title",
            detail: "A movie with this title already exists.");
    }
}

    [HttpPost("{movieId}/actors/{actorId}")]
public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
{
    try
    {
        var assigned = await _services.Movies.AddActorAsync(movieId, actorId);

        if (assigned)
        {
            return NoContent();
        }

        if (!await _services.Movies.ExistsAsync(movieId))
        {
            return Problem(statusCode: 404, title: "Movie not found");
        }

        return Problem(statusCode: 404, title: "Actor not found");
    }
    catch (DocumentaryActorLimitException)
    {
        return DocumentaryActorLimitProblem();
    }
}

[HttpPost("{movieId}/actors")]
public async Task<IActionResult> SaveMovieActorRole(
    int movieId, MovieActorCreateDto input)
{
    try
    {
        var result = await _services.Movies.SaveActorRoleAsync(movieId, input);

        return result switch
        {
            MovieActorRoleResult.MovieNotFound => Problem(statusCode: 404, title: "Movie not found"),
            MovieActorRoleResult.ActorNotFound => Problem(statusCode: 404, title: "Actor not found"),
            MovieActorRoleResult.Created => StatusCode(201),
            MovieActorRoleResult.Updated => NoContent(),
            _ => throw new InvalidOperationException("Unexpected actor role result.")
        };
    }
    catch (DocumentaryActorLimitException)
    {
        return DocumentaryActorLimitProblem();
    }
}

private ObjectResult DocumentaryActorLimitProblem()
{
    return Problem(
        statusCode: 409,
        title: "Documentary actor limit reached",
        detail: "A documentary can have at most 10 actors.");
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