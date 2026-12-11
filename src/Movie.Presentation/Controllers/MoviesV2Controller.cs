using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieCatalog.ServiceContracts;

namespace MovieApi.Controllers;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/movies")]
public class MoviesV2Controller : ControllerBase
{
    private readonly IServiceManager _services;

    public MoviesV2Controller(IServiceManager services)
    {
        _services = services;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovie(int id)
    {
        var movie = await _services.Movies.GetByIdAsync(id);

        if (movie == null)
        {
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
