using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Dtos;
using MovieCatalog.Core.DomainContracts;
using MovieEntity = global::MovieApi.Models.Movie;
using MovieApi.Models;

namespace MovieCatalog.Data.Repositories;

public sealed class MovieRepository : IMovieRepository
{
    private readonly MovieContext _context;

    public MovieRepository(MovieContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MovieEntity>> GetAllAsync()
    {
        return await _context.Movies
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<MovieEntity?> GetByIdAsync(int id)
    {
        return await _context.Movies.FindAsync(id);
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
                Genre = movie.Genre,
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
}