using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Core.Pagination;
using MovieCatalog.ServiceContracts;

namespace MovieCatalog.Services;

public sealed class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ReviewDto>?> GetPageByMovieIdAsync(
        int movieId, int page, int pageSize)
    {
        if (!await _unitOfWork.Movies.ExistsAsync(movieId))
        {
            return null;
        }

        var result = await _unitOfWork.Reviews
            .GetPageByMovieIdAsync(movieId, page, pageSize);

        var items = result.Items.Select(ToDto).ToList();

        return new PagedResult<ReviewDto>(
            items, result.Page, result.PageSize, result.TotalCount);
    }

   public async Task<ReviewCreateResult> CreateAsync(
    int movieId, ReviewCreateDto input)
{
    var movie = await _unitOfWork.Movies.GetByIdAsync(movieId);

    if (movie == null)
    {
        return new ReviewCreateResult(ReviewCreateStatus.MovieNotFound);
    }

    var limit = movie.Year < DateTime.UtcNow.Year - 20 ? 5 : 10;
    var reviewCount = await _unitOfWork.Reviews.CountByMovieIdAsync(movieId);

    if (reviewCount >= limit)
    {
        return new ReviewCreateResult(
            ReviewCreateStatus.ReviewLimitReached, Limit: limit);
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

    return new ReviewCreateResult(ReviewCreateStatus.Created, ToDto(review));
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