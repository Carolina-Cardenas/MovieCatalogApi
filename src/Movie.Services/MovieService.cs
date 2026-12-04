using MovieApi.Dtos;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.ServiceContracts;
using MovieEntity = global::MovieApi.Models.Movie;
using MovieApi.Models;

namespace MovieCatalog.Services;

public sealed class MovieService : IMovieService
{
    private readonly IUnitOfWork _unitOfWork;

    public MovieService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<MovieDto>> GetAllAsync()
    {
        var movies = await _unitOfWork.Movies.GetAllAsync();

        return movies.Select(movie => new MovieDto
        {
            Id = movie.ID,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration
        }).ToList();
    }

    public Task<MovieEntity?> GetByIdAsync(int id)
    {
        return _unitOfWork.Movies.GetByIdAsync(id);
    }

    public Task<MovieDetailDto?> GetDetailsAsync(int id)
    {
        return _unitOfWork.Movies.GetDetailsAsync(id);
    }

    public async Task<MovieDto> CreateAsync(MovieCreateDto input)
    {
        var movie = new MovieEntity
        {
            Title = input.Title,
            Year = input.Year,
            Genre = input.Genre,
            Duration = input.Duration
        };

        _unitOfWork.Movies.Add(movie);
        await _unitOfWork.CompleteAsync();

        return new MovieDto
        {
            Id = movie.ID,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration
        };
    }

    public async Task<bool> DeleteAsync(int id)
{
    var movie = await _unitOfWork.Movies.GetByIdAsync(id);

    if (movie == null)
    {
        return false;
    }

    _unitOfWork.Movies.Remove(movie);
    await _unitOfWork.CompleteAsync();

    return true;
}
public async Task<bool> UpdateAsync(int id, MovieUpdateDto input)
{
    var movie = await _unitOfWork.Movies.GetByIdAsync(id);

    if (movie == null)
    {
        return false;
    }

    movie.Title = input.Title;
    movie.Year = input.Year;
    movie.Genre = input.Genre;
    movie.Duration = input.Duration;

    await _unitOfWork.CompleteAsync();

    return true;
}

public Task<bool> ExistsAsync(int id)
{
    return _unitOfWork.Movies.ExistsAsync(id);
}

public async Task<bool> AddActorAsync(int movieId, int actorId)
{
    var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId);

    if (movie == null)
    {
        return false;
    }

    var actor = await _unitOfWork.Actors.GetByIdAsync(actorId);

    if (actor == null)
    {
        return false;
    }

    if (movie.Actors.Any(existingActor => existingActor.ID == actorId))
    {
        return true;
    }

    movie.Actors.Add(actor);
    await _unitOfWork.CompleteAsync();

    return true;
}
public async Task<MovieActorRoleResult> SaveActorRoleAsync(
    int movieId, MovieActorCreateDto input)
{
    if (!await _unitOfWork.Movies.ExistsAsync(movieId))
    {
        return MovieActorRoleResult.MovieNotFound;
    }

    if (!await _unitOfWork.Actors.ExistsAsync(input.ActorId))
    {
        return MovieActorRoleResult.ActorNotFound;
    }

    var link = await _unitOfWork.Movies.GetActorLinkAsync(movieId, input.ActorId);
    var role = input.Role.Trim();

    if (link == null)
    {
        _unitOfWork.Movies.AddActorLink(new MovieActor
        {
            MovieId = movieId,
            ActorId = input.ActorId,
            Role = role
        });

        await _unitOfWork.CompleteAsync();
        return MovieActorRoleResult.Created;
    }

    link.Role = role;
    await _unitOfWork.CompleteAsync();

    return MovieActorRoleResult.Updated;
}
}