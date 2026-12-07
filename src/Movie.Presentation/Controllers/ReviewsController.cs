using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Core.Pagination;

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
public async Task<ActionResult<PagedResult<ReviewDto>>> GetMovieReviews(
    int movieId,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    if (page < 1 || pageSize < 1)
    {
        return Problem(statusCode: 400, title: "Invalid pagination", detail: "Page and pageSize must be greater than zero.");
    }

    pageSize = Math.Min(pageSize, 100);

    var result = await _services.Reviews
        .GetPageByMovieIdAsync(movieId, page, pageSize);

    if (result == null)
    {
        return NotFound();
    }

    return Ok(result);
}

    [HttpPost("movies/{movieId}/reviews")]
public async Task<ActionResult<ReviewDto>> PostMovieReview(
    int movieId, ReviewCreateDto input)
{
    var result = await _services.Reviews.CreateAsync(movieId, input);

    return result.Status switch
    {
        ReviewCreateStatus.Created => StatusCode(201, result.Review),
        ReviewCreateStatus.MovieNotFound => NotFound(),
        ReviewCreateStatus.ReviewLimitReached => Problem(
            statusCode: 409,
            title: "Review limit reached",
            detail: $"This movie can have at most {result.Limit} reviews."),
        _ => throw new InvalidOperationException("Unexpected review result.")
    };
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