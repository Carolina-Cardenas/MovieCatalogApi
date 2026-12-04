using MovieApi.Dtos;
using MovieEntity = global::MovieApi.Models.Movie;
using MovieApi.Models;

namespace MovieCatalog.Core.DomainContracts;

public interface IMovieRepository
{
    Task<IEnumerable<MovieEntity>> GetAllAsync();
    Task<MovieEntity?> GetByIdAsync(int id);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
    Task<bool> ExistsAsync(int id);

    Task<MovieEntity?> GetWithActorsAsync(int movieId);
Task<MovieActor?> GetActorLinkAsync(int movieId, int actorId);
void AddActorLink(MovieActor link);
    void Add(MovieEntity movie);
    void Remove(MovieEntity movie);
}