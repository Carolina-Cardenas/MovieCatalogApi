using MovieApi.Dtos;
using MovieEntity = global::MovieApi.Models.Movie;

namespace MovieCatalog.Core.DomainContracts;

public interface IMovieRepository
{
    Task<IEnumerable<MovieEntity>> GetAllAsync();
    Task<MovieEntity?> GetByIdAsync(int id);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
    Task<bool> ExistsAsync(int id);
    void Add(MovieEntity movie);
    void Remove(MovieEntity movie);
}