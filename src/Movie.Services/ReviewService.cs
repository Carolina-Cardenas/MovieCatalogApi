using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.ServiceContracts;

namespace MovieCatalog.Services;

public sealed class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ReviewDto>?> GetByMovieIdAsync(int movieId)
    {
        if (!await _unitOfWork.Movies.ExistsAsync(movieId))
        {
            return null;
        }

        var reviews = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId);
        return reviews.Select(ToDto).ToList();
    }

    public async Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto input)
    {
        if (!await _unitOfWork.Movies.ExistsAsync(movieId))
        {
            return null;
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

        return ToDto(review);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(id);

        if (review == null)
        {
            return false;
        }

        _unitOfWork.Reviews.Remove(review);
        await _unitOfWork.CompleteAsync();

        return true;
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
