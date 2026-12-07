using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Core.Pagination;

namespace MovieCatalog.Data.Repositories;

public sealed class ReviewRepository : IReviewRepository
{
    private readonly MovieContext _context;

    public ReviewRepository(MovieContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Review>> GetPageByMovieIdAsync(
    int movieId, int page, int pageSize)
{
    var query = _context.Reviews
        .AsNoTracking()
        .Where(review => review.MovieId == movieId);

    var totalCount = await query.CountAsync();
    var offset = ((long)page - 1) * pageSize;

    if (offset >= totalCount)
    {
        return new PagedResult<Review>(
            Array.Empty<Review>(), page, pageSize, totalCount);
    }

    var reviews = await query
        .OrderBy(review => review.ID)
        .Skip((int)offset)
        .Take(pageSize)
        .ToListAsync();

    return new PagedResult<Review>(reviews, page, pageSize, totalCount);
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

    public Task<int> CountByMovieIdAsync(int movieId)
{
    return _context.Reviews.CountAsync(review => review.MovieId == movieId);
}
}
