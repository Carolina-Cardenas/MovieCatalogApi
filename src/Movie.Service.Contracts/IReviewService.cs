using MovieApi.Dtos;
using MovieCatalog.Core.Pagination;




namespace MovieCatalog.ServiceContracts;

public interface IReviewService
{
    Task<PagedResult<ReviewDto>?> GetPageByMovieIdAsync(
    int movieId, int page, int pageSize);
    Task<ReviewCreateResult> CreateAsync(int movieId, ReviewCreateDto input);
    Task<bool> DeleteAsync(int id);
}
