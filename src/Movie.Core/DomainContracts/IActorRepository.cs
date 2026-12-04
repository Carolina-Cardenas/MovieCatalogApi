using MovieApi.Models;

namespace MovieCatalog.Core.DomainContracts;

public interface IActorRepository
{
    Task<List<Actor>> GetAllAsync();
    Task<Actor?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    void Add(Actor actor);
}
