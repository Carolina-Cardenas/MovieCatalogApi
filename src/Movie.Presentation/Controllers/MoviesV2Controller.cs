using Microsoft.Extensions.Logging;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieCatalog.ServiceContracts;

namespace MovieApi.Controllers;

/// <summary>Movie endpoints for API version 2.</summary>
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/movies")]
public class MoviesV2Controller : ControllerBase
{
    private readonly IServiceManager _services;
    private readonly ILogger<MoviesV2Controller> _logger;

    public MoviesV2Controller(IServiceManager services, ILogger<MoviesV2Controller> logger)
    {
        _services = services;
        _logger = logger;
    }

    /// <summary>Gets a movie by ID (version 2).</summary>
    /// <remarks>Version 2 returns a simplified movie and states the duration unit explicitly (minutes).</remarks>
    /// <param name="id">The ID of the movie.</param>
    /// <returns>The movie with the given ID.</returns>
    /// <response code="200">The movie was found.</response>
    /// <response code="404">No movie exists with the given ID.</response>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovie(int id)
    {
        _logger.LogDebug("Getting movie {MovieId} (version 2)", id);

        var movie = await _services.Movies.GetByIdAsync(id);

        if (movie == null)
        {
            _logger.LogWarning("Movie {MovieId} was not found", id);
            return NotFound();
        }

        return Ok(new
        {
            id = movie.ID,
            title = movie.Title,
            year = movie.Year,
            genre = movie.Genre,
            duration = movie.Duration,
            durationUnit = "minutes"
        });
    }
}
