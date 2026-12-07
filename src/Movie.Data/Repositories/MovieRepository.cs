using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Core.Pagination;
using MovieEntity = global::MovieApi.Models.Movie;

namespace MovieCatalog.Data.Repositories;

public sealed class MovieRepository : IMovieRepository
{
    private readonly MovieContext _context;

    public MovieRepository(MovieContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<MovieEntity>> GetPageAsync(int page, int pageSize)
    {
        var query = _context.Movies
            .AsNoTracking()
            .Include(movie => movie.GenreInfo);

        var totalCount = await query.CountAsync();
        var offset = ((long)page - 1) * pageSize;

        if (offset >= totalCount)
        {
            return new PagedResult<MovieEntity>(
                Array.Empty<MovieEntity>(), page, pageSize, totalCount);
        }

        var movies = await query
            .OrderBy(movie => movie.ID)
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<MovieEntity>(movies, page, pageSize, totalCount);
    }

    public async Task<MovieEntity?> GetByIdAsync(int id)
    {
        return await _context.Movies
            .Include(movie => movie.GenreInfo)
            .FirstOrDefaultAsync(movie => movie.ID == id);
    }

public Task<MovieEntity?> GetForPatchAsync(int id)
{
    return _context.Movies
        .Include(movie => movie.Details)
        .Include(movie => movie.GenreInfo)
        .Include(movie => movie.Actors)
        .FirstOrDefaultAsync(movie => movie.ID == id);
}
    public async Task<MovieDetailDto?> GetDetailsAsync(int id)
    {
        return await _context.Movies
            .Where(movie => movie.ID == id)
            .Select(movie => new MovieDetailDto
            {
                Id = movie.ID,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.GenreInfo == null ? string.Empty : movie.GenreInfo.Name,
                Duration = movie.Duration,
                Details = movie.Details,
                Reviews = movie.Reviews.Select(review => new ReviewDto
                {
                    Id = review.ID,
                    ReviewerName = review.ReviewerName,
                    Comment = review.Comment,
                    Rating = review.Rating
                }).ToList(),
                Actors = movie.MovieActors.Select(link => new MovieActorDto
                {
                    Id = link.ActorId,
                    Name = link.Actor.Name,
                    BirthYear = link.Actor.BirthYear,
                    Role = link.Role
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public void Add(MovieEntity movie)
    {
        _context.Movies.Add(movie);
    }

    public void Remove(MovieEntity movie)
    {
        _context.Movies.Remove(movie);
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Movies.AnyAsync(movie => movie.ID == id);
    }

    public Task<MovieEntity?> GetWithActorsAsync(int movieId)
{
    return _context.Movies
        .Include(movie => movie.GenreInfo)
        .Include(movie => movie.Actors)
        .FirstOrDefaultAsync(movie => movie.ID == movieId);
}
    public async Task<MovieActor?> GetActorLinkAsync(int movieId, int actorId)
    {
        return await _context.Set<MovieActor>().FindAsync(actorId, movieId);
    }

    public void AddActorLink(MovieActor link)
    {
        _context.Set<MovieActor>().Add(link);
    }

    public async Task<Genre?> GetGenreByIdAsync(int genreId)
    {
        return await _context.Genres.FindAsync(genreId);
    }
}