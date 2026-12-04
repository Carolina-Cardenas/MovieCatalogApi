using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.ServiceContracts;

namespace MovieApi.Controllers;

[ApiController]
[Route("api")]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ReviewsController(IServiceManager services)
    {
        _services = services;
    }

    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<List<ReviewDto>>> GetMovieReviews(int movieId)
    {
        var reviews = await _services.Reviews.GetByMovieIdAsync(movieId);

        if (reviews == null)
        {
            return NotFound();
        }

        return reviews;
    }

    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostMovieReview(
        int movieId, ReviewCreateDto input)
    {
        var review = await _services.Reviews.CreateAsync(movieId, input);

        if (review == null)
        {
            return NotFound();
        }

        return StatusCode(201, review);
    }

    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var deleted = await _services.Reviews.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}