using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Core.Pagination;

namespace MovieApi.Controllers;

/// <summary>Manages movie reviews.</summary>
[ApiController]
[Route("api")]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _services;
    private readonly ILogger<ReviewsController> _logger;

    public ReviewsController(IServiceManager services, ILogger<ReviewsController> logger)
    {
        _services = services;
        _logger = logger;
    }

   /// <summary>Retrieves a paginated list of reviews for a movie.</summary>
   /// <param name="movieId">The ID of the movie.</param>
   /// <param name="page">Page number, starting at 1. Defaults to 1.</param>
   /// <param name="pageSize">Number of reviews per page. Defaults to 10; the maximum is 100.</param>
   /// <returns>A paged list of reviews for the movie.</returns>
   /// <response code="200">The page of reviews was returned.</response>
   /// <response code="400">Page or pageSize is less than 1.</response>
   /// <response code="404">No movie exists with the given ID.</response>
   [ProducesResponseType(200)]
   [ProducesResponseType(400)]
   [ProducesResponseType(404)]
   [HttpGet("movies/{movieId}/reviews")]
public async Task<ActionResult<PagedResult<ReviewDto>>> GetMovieReviews(
    int movieId,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    _logger.LogDebug("Getting reviews for movie {MovieId}, page {Page}, page size {PageSize}", movieId, page, pageSize);

    if (page < 1 || pageSize < 1)
    {
        _logger.LogWarning("Invalid pagination: page {Page}, page size {PageSize}", page, pageSize);
        return Problem(statusCode: 400, title: "Invalid pagination", detail: "Page and pageSize must be greater than zero.");
    }

    pageSize = Math.Min(pageSize, 100);

    var result = await _services.Reviews
        .GetPageByMovieIdAsync(movieId, page, pageSize);

    if (result == null)
    {
        _logger.LogWarning("Movie {MovieId} was not found", movieId);
        return NotFound();
    }

    return Ok(result);
}

    /// <summary>Adds a review to a movie.</summary>
    /// <param name="movieId">The ID of the movie to review.</param>
    /// <param name="input">The review to add.</param>
    /// <returns>The created review.</returns>
    /// <remarks>A movie can have a limited number of reviews. When the limit is reached, 409 is returned.</remarks>
    /// <response code="201">The review was created.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="404">No movie exists with the given ID.</response>
    /// <response code="409">The movie has reached its review limit.</response>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [HttpPost("movies/{movieId}/reviews")]
public async Task<ActionResult<ReviewDto>> PostMovieReview(
    int movieId, ReviewCreateDto input)
{
    _logger.LogDebug("Adding a review to movie {MovieId}", movieId);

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

    /// <summary>Deletes a review.</summary>
    /// <param name="id">The ID of the review to delete.</param>
    /// <returns>No content when the review is deleted.</returns>
    /// <response code="204">The review was deleted.</response>
    /// <response code="404">No review exists with the given ID.</response>
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        _logger.LogDebug("Deleting review {ReviewId}", id);

        var deleted = await _services.Reviews.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogWarning("Cannot delete: review {ReviewId} was not found", id);
            return NotFound();
        }

        return NoContent();
    }
}