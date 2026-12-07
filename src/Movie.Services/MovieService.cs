using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Core.Exceptions;
using MovieCatalog.Core.Pagination;
using MovieCatalog.ServiceContracts;
using MovieEntity = global::MovieApi.Models.Movie;

namespace MovieCatalog.Services;

public sealed class MovieService : IMovieService
{
    private readonly IUnitOfWork _unitOfWork;

    public MovieService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<MovieDto>> GetPageAsync(int page, int pageSize)
    {
        var result = await _unitOfWork.Movies.GetPageAsync(page, pageSize);

        var items = result.Items.Select(movie => new MovieDto
        {
            Id = movie.ID,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration
        }).ToList();

        return new PagedResult<MovieDto>(
            items, result.Page, result.PageSize, result.TotalCount);
    }

    public Task<MovieEntity?> GetByIdAsync(int id)
    {
        return _unitOfWork.Movies.GetByIdAsync(id);
    }

    public Task<MovieDetailDto?> GetDetailsAsync(int id)
    {
        return _unitOfWork.Movies.GetDetailsAsync(id);
    }

    public async Task<MovieDto?> CreateAsync(MovieCreateDto input)
    {
        var genre = await _unitOfWork.Movies.GetGenreByIdAsync(input.GenreId);

        if (genre == null)
        {
            return null;
        }

        var movie = new MovieEntity
        {
            Title = input.Title,
            Year = input.Year,
            GenreId = genre.ID,
            Duration = input.Duration
        };

        _unitOfWork.Movies.Add(movie);
        await _unitOfWork.CompleteAsync();

        return new MovieDto
        {
            Id = movie.ID,
            Title = movie.Title,
            Year = movie.Year,
            Genre = genre.Name,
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

    public async Task<MovieUpdateResult> UpdateAsync(int id, MovieUpdateDto input)
    {
        var movie = await _unitOfWork.Movies.GetForPatchAsync(id);

        if (movie == null)
        {
            return MovieUpdateResult.MovieNotFound;
        }

        var genre = await _unitOfWork.Movies.GetGenreByIdAsync(input.GenreId);

        if (genre == null)
        {
            return MovieUpdateResult.InvalidGenre;
        }

        if (genre.Name == "Documentary")
        {
            if (movie.Details is { } details && details.budget > 1_000_000m)
            {
                return MovieUpdateResult.DocumentaryBudgetLimitExceeded;
            }

            if (movie.Actors.Count > 10)
            {
                return MovieUpdateResult.DocumentaryActorLimitExceeded;
            }
        }

        movie.Title = input.Title;
        movie.Year = input.Year;
        movie.GenreId = genre.ID;
        movie.Duration = input.Duration;

        await _unitOfWork.CompleteAsync();

        return MovieUpdateResult.Updated;
    }

    public async Task<MoviePatchResult> PatchAsync(int id, MoviePatchDto changes)
    {
        var movie = await _unitOfWork.Movies.GetForPatchAsync(id);

        if (movie == null)
        {
            return MoviePatchResult.MovieNotFound;
        }

        var details = movie.Details;

        if (changes.Details.Budget is decimal budget)
        {
            if (details == null)
            {
                return MoviePatchResult.DetailsNotFound;
            }

            if (budget < 0)
            {
                return MoviePatchResult.NegativeBudget;
            }

            if (movie.GenreInfo?.Name == "Documentary" && budget > 1_000_000m)
            {
                return MoviePatchResult.DocumentaryBudgetLimitExceeded;
            }

            details.budget = budget;
        }

        if (changes.Title is string title)
        {
            movie.Title = title;
        }

        await _unitOfWork.CompleteAsync();

        return MoviePatchResult.Updated;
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

        EnsureDocumentaryCanAddActor(movie);

        movie.Actors.Add(actor);
        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<MovieActorRoleResult> SaveActorRoleAsync(
        int movieId, MovieActorCreateDto input)
    {
        var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId);

        if (movie == null)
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
            EnsureDocumentaryCanAddActor(movie);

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

    private static void EnsureDocumentaryCanAddActor(MovieEntity movie)
    {
        if (movie.GenreInfo?.Name == "Documentary" && movie.Actors.Count >= 10)
        {
            throw new DocumentaryActorLimitException();
        }
    }
}