using MovieApi.Models;
using MovieCatalog.Core.Pagination;

namespace MovieCatalog.Core.DomainContracts;

public interface IReviewRepository
{
    Task<PagedResult<Review>> GetPageByMovieIdAsync(int movieId, int page, int pageSize);
    Task<Review?> GetByIdAsync(int id);
    Task<int> CountByMovieIdAsync(int movieId);
    void Add(Review review);
    void Remove(Review review);
}
