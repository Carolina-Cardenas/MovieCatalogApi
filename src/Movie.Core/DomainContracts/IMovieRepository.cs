using MovieApi.Dtos;
using MovieEntity = global::MovieApi.Models.Movie;
using MovieApi.Models;
using MovieCatalog.Core.Pagination;


namespace MovieCatalog.Core.DomainContracts;

public interface IMovieRepository
{
    Task<PagedResult<MovieEntity>> GetPageAsync(int page, int pageSize);
    Task<MovieEntity?> GetByIdAsync(int id);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
    Task<bool> ExistsAsync(int id);

    Task<MovieEntity?> GetWithActorsAsync(int movieId);
    Task<MovieActor?> GetActorLinkAsync(int movieId, int actorId);
    Task<Genre?> GetGenreByIdAsync(int genreId);

    Task<MovieEntity?> GetForPatchAsync(int id);
    void AddActorLink(MovieActor link);
    void Add(MovieEntity movie);
    void Remove(MovieEntity movie);
}