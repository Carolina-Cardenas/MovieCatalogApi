using Microsoft.AspNetCore.Mvc;
using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;

namespace MovieApi.Controllers;

[ApiController]
[Route("api")]
public class ReviewsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<List<ReviewDto>>> GetMovieReviews(int movieId)
    {
        if (!await _unitOfWork.Movies.ExistsAsync(movieId))
        {
            return NotFound();
        }

        var reviews = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId);
        return reviews.Select(ToDto).ToList();
    }

    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostMovieReview(
        int movieId, ReviewCreateDto input)
    {
        if (!await _unitOfWork.Movies.ExistsAsync(movieId))
        {
            return NotFound();
        }

        var review = new Review
        {
            MovieId = movieId,
            ReviewerName = input.ReviewerName,
            Comment = input.Comment,
            Rating = input.Rating
        };

        _unitOfWork.Reviews.Add(review);
        await _unitOfWork.CompleteAsync();

        return StatusCode(201, ToDto(review));
    }

    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(id);

        if (review == null)
        {
            return NotFound();
        }

        _unitOfWork.Reviews.Remove(review);
        await _unitOfWork.CompleteAsync();

        return NoContent();
    }

    private static ReviewDto ToDto(Review review)
    {
        return new ReviewDto
        {
            Id = review.ID,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        };
    }
}
