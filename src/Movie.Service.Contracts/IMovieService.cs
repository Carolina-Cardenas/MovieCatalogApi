using MovieApi.Dtos;
using MovieEntity = global::MovieApi.Models.Movie;

namespace MovieCatalog.ServiceContracts;

public interface IMovieService
{
    Task<List<MovieDto>> GetAllAsync();
    Task<MovieEntity?> GetByIdAsync(int id);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
    Task<MovieDto> CreateAsync(MovieCreateDto input);
    Task<MovieActorRoleResult> SaveActorRoleAsync(int movieId, MovieActorCreateDto input);
    Task<bool> DeleteAsync(int id);
    Task<bool> UpdateAsync(int id, MovieUpdateDto input);
    Task<bool> ExistsAsync(int id);

    Task<bool> AddActorAsync(int movieId, int actorId);

}