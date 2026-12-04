using MovieApi.Dtos;

namespace MovieCatalog.ServiceContracts;

public interface IReviewService
{
    Task<List<ReviewDto>?> GetByMovieIdAsync(int movieId);
    Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto input);
    Task<bool> DeleteAsync(int id);
}
