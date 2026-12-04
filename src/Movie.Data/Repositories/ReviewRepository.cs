using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;

namespace MovieCatalog.Data.Repositories;

public sealed class ReviewRepository : IReviewRepository
{
    private readonly MovieContext _context;

    public ReviewRepository(MovieContext context)
    {
        _context = context;
    }

    public Task<List<Review>> GetByMovieIdAsync(int movieId)
    {
        return _context.Reviews
            .AsNoTracking()
            .Where(review => review.MovieId == movieId)
            .ToListAsync();
    }

    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _context.Reviews.FindAsync(id);
    }

    public void Add(Review review)
    {
        _context.Reviews.Add(review);
    }

    public void Remove(Review review)
    {
        _context.Reviews.Remove(review);
    }
}
