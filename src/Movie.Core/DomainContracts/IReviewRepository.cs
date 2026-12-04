using MovieApi.Models;

namespace MovieCatalog.Core.DomainContracts;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieIdAsync(int movieId);
    Task<Review?> GetByIdAsync(int id);
    void Add(Review review);
    void Remove(Review review);
}
