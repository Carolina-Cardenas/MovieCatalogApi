using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.ServiceContracts;

namespace MovieApi.Controllers
{
    using Movie = global::MovieApi.Models.Movie;

    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceManager _services;

        public MoviesController(IUnitOfWork unitOfWork, IServiceManager services)
        {
            _unitOfWork = unitOfWork;
            _services = services;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
        {
            var movies = await _services.Movies.GetAllAsync();
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovie(int id)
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
    catch (DbUpdateConcurrencyException)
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
            var movie = new Movie
            {
                Title = input.Title,
                Year = input.Year,
                Genre = input.Genre,
                Duration = input.Duration
            };

            _unitOfWork.Movies.Add(movie);
            await _unitOfWork.CompleteAsync();

            var result = new MovieDto
            {
                Id = movie.ID,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration
            };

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
            if (!await _unitOfWork.Movies.ExistsAsync(movieId))
            {
                return NotFound("Movie not found.");
            }

            if (!await _unitOfWork.Actors.ExistsAsync(input.ActorId))
            {
                return NotFound("Actor not found.");
            }

            var link = await _unitOfWork.Movies.GetActorLinkAsync(movieId, input.ActorId);
            var role = input.Role.Trim();

            if (link == null)
            {
                _unitOfWork.Movies.AddActorLink(new MovieActor
                {
                    ActorId = input.ActorId,
                    MovieId = movieId,
                    Role = role
                });

                await _unitOfWork.CompleteAsync();
                return StatusCode(201);
            }

            link.Role = role;
            await _unitOfWork.CompleteAsync();

            return NoContent();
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
}