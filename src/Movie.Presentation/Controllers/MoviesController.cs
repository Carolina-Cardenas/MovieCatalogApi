using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.Core.Exceptions;
using MovieCatalog.ServiceContracts;
using MovieEntity = global::MovieApi.Models.Movie;
using MovieCatalog.Core.Pagination;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

namespace MovieApi.Controllers;

/// <summary>
/// Provides operations for managing movies.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _services;
    private readonly ILogger<MoviesController> _logger;

    public MoviesController(IServiceManager services, ILogger<MoviesController> logger)
    {
        _services = services;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves a paginated list of movies.
    /// </summary>
    /// <param name="page">Page number starting from 1.</param>
    /// <param name="pageSize">Number of movies returned per page, maximum 100.</param>
    /// <returns>A paginated list of movies.</returns>
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        _logger.LogDebug("Getting movies, page {Page}, page size {PageSize}", page, pageSize);

        if (page < 1 || pageSize < 1)
        {
            _logger.LogWarning("Invalid pagination: page {Page}, page size {PageSize}", page, pageSize);
            return Problem(
                statusCode: 400,
                title: "Invalid pagination",
                detail: "Page and pageSize must be greater than zero.");
        }

        pageSize = Math.Min(pageSize, 100);

        var result = await _services.Movies.GetPageAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a movie by its identifier.
    /// </summary>
    /// <param name="id">Movie identifier.</param>
    /// <returns>The requested movie.</returns>
    [HttpGet("{id}")]
    [HttpGet("~/api/v{version:apiVersion}/movies/{id}", Order = 1)]
    public async Task<ActionResult<MovieEntity>> GetMovie(int id)
    {
        _logger.LogDebug("Getting movie with ID {MovieId}", id);

        var movie = await _services.Movies.GetByIdAsync(id);

        if (movie == null)
        {
            _logger.LogWarning("Movie {MovieId} was not found", id);
            return NotFound();
        }

        return movie;
    }

    /// <summary>
    /// Retrieves detailed information about a movie.
    /// </summary>
    /// <param name="id">Movie identifier.</param>
    /// <returns>Movie details including reviews and actors.</returns>
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        _logger.LogDebug("Getting details for movie {MovieId}", id);

        var details = await _services.Movies.GetDetailsAsync(id);

        if (details == null)
        {
            _logger.LogWarning("Details for movie {MovieId} were not found", id);
            return NotFound();
        }

        return details;
    }

    /// <summary>
    /// Updates an existing movie.
    /// </summary>
    /// <param name="id">Movie identifier.</param>
    /// <param name="input">Updated movie information.</param>
    /// <returns>No content when the update succeeds.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto input)
    {
        _logger.LogDebug("Updating movie {MovieId}", id);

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

                _ => throw new InvalidOperationException(
                    "Unexpected movie update result.")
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
            _logger.LogWarning("Rejected: a movie with this title already exists");
            return Problem(
                statusCode: 409,
                title: "Duplicate movie title",
                detail: "A movie with this title already exists.");
        }
    }

    /// <summary>
    /// Partially updates a movie.
    /// </summary>
    /// <param name="id">Movie identifier.</param>
    /// <param name="patch">Patch operations to apply.</param>
    /// <returns>No content when the update succeeds.</returns>
    /// <remarks>
    /// Supports replace operations for /title and /details/budget.
    /// </remarks>
    [HttpPatch("{id}")]
    [Consumes("application/json-patch+json")]
    public async Task<IActionResult> PatchMovie(
        int id,
        [FromBody] JsonPatchDocument<MoviePatchDto> patch)
    {
        _logger.LogDebug("Patching movie {MovieId}", id);

        if (patch.Operations.Count == 0 ||
            patch.Operations.Any(operation =>
                operation.op != "replace" ||
                (operation.path != "/title" &&
                 operation.path != "/details/budget")))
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

        if (patch.Operations.Any(operation =>
                operation.path == "/title") &&
            string.IsNullOrWhiteSpace(changes.Title))
        {
            return Problem(
                statusCode: 400,
                title: "Title cannot be empty.");
        }

        if (patch.Operations.Any(operation =>
                operation.path == "/details/budget") &&
            changes.Details.Budget == null)
        {
            return Problem(
                statusCode: 400,
                title: "Budget must be a number.");
        }

        try
        {
            var result = await _services.Movies.PatchAsync(id, changes);

            return result switch
            {
                MoviePatchResult.MovieNotFound => NotFound(),

                MoviePatchResult.DetailsNotFound => Problem(
                    statusCode: 404,
                    title: "Movie details not found"),

                MoviePatchResult.NegativeBudget => Problem(
                    statusCode: 400,
                    title: "Budget cannot be negative"),

                MoviePatchResult.DocumentaryBudgetLimitExceeded => Problem(
                    statusCode: 400,
                    title: "Documentary budget limit exceeded",
                    detail: "A documentary can have a budget of at most 1,000,000."),

                MoviePatchResult.Updated => NoContent(),

                _ => throw new InvalidOperationException(
                    "Unexpected movie patch result.")
            };
        }
        catch (DuplicateMovieTitleException)
        {
            _logger.LogWarning("Rejected: a movie with this title already exists");
            return Problem(
                statusCode: 409,
                title: "Duplicate movie title",
                detail: "A movie with this title already exists.");
        }
    }

    /// <summary>
    /// Creates a new movie.
    /// </summary>
    /// <param name="input">Movie information.</param>
    /// <returns>The created movie.</returns>
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(
        MovieCreateDto input)
    {
        _logger.LogDebug("Creating a new movie");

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

            return CreatedAtAction(
                nameof(GetMovie),
                new { id = result.Id },
                result);
        }
        catch (DuplicateMovieTitleException)
        {
            _logger.LogWarning("Rejected: a movie with this title already exists");
            return Problem(
                statusCode: 409,
                title: "Duplicate movie title",
                detail: "A movie with this title already exists.");
        }
    }

    /// <summary>
    /// Assigns an actor to a movie.
    /// </summary>
    /// <param name="movieId">Movie identifier.</param>
    /// <param name="actorId">Actor identifier.</param>
    /// <returns>No content when the actor is successfully assigned.</returns>
    [HttpPost("{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(
        int movieId,
        int actorId)
    {
        _logger.LogDebug("Adding actor {ActorId} to movie {MovieId}", actorId, movieId);

        try
        {
            var assigned = await _services.Movies.AddActorAsync(
                movieId, actorId);

            if (assigned)
            {
                return NoContent();
            }

            if (!await _services.Movies.ExistsAsync(movieId))
            {
                return Problem(
                    statusCode: 404,
                    title: "Movie not found");
            }

            return Problem(
                statusCode: 404,
                title: "Actor not found");
        }
        catch (DocumentaryActorLimitException)
        {
            return DocumentaryActorLimitProblem();
        }
    }

    /// <summary>
    /// Creates or updates an actor role in a movie.
    /// </summary>
    /// <param name="movieId">Movie identifier.</param>
    /// <param name="input">Actor role information.</param>
    /// <returns>Status information about the operation.</returns>
    [HttpPost("{movieId}/actors")]
    public async Task<IActionResult> SaveMovieActorRole(
        int movieId,
        MovieActorCreateDto input)
    {
        _logger.LogDebug("Saving actor role for movie {MovieId}", movieId);

        try
        {
            var result = await _services.Movies.SaveActorRoleAsync(
                movieId, input);

            return result switch
            {
                MovieActorRoleResult.MovieNotFound => Problem(
                    statusCode: 404,
                    title: "Movie not found"),

                MovieActorRoleResult.ActorNotFound => Problem(
                    statusCode: 404,
                    title: "Actor not found"),

                MovieActorRoleResult.Created => StatusCode(201),

                MovieActorRoleResult.Updated => NoContent(),

                _ => throw new InvalidOperationException(
                    "Unexpected actor role result.")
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

    /// <summary>
    /// Deletes a movie.
    /// </summary>
    /// <param name="id">Movie identifier.</param>
    /// <returns>No content when the movie is successfully deleted.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        _logger.LogDebug("Deleting movie {MovieId}", id);

        var deleted = await _services.Movies.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogWarning("Cannot delete: movie {MovieId} was not found", id);
            return NotFound();
        }

        return NoContent();
    }
}
