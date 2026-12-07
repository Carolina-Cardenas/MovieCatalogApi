using MovieApi.Dtos;
using MovieCatalog.Core.Pagination;
using MovieEntity = global::MovieApi.Models.Movie;

namespace MovieCatalog.ServiceContracts;

public interface IMovieService
{
    Task<PagedResult<MovieDto>> GetPageAsync(int page, int pageSize);
    Task<MovieEntity?> GetByIdAsync(int id);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
    Task<MovieDto?> CreateAsync(MovieCreateDto input);
    Task<MovieActorRoleResult> SaveActorRoleAsync(int movieId, MovieActorCreateDto input);
    Task<MovieUpdateResult> UpdateAsync(int id, MovieUpdateDto input);
    Task<MoviePatchResult> PatchAsync(int id, MoviePatchDto changes);


    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> AddActorAsync(int movieId, int actorId);
}