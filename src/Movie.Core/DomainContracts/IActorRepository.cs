using MovieApi.Models;
using MovieCatalog.Core.Pagination;

namespace MovieCatalog.Core.DomainContracts;

public interface IActorRepository
{
    Task<PagedResult<Actor>> GetPageAsync(int page, int pageSize);
    Task<Actor?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    void Add(Actor actor);
}
