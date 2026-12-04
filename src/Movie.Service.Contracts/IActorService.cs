using MovieApi.Dtos;

namespace MovieCatalog.ServiceContracts;

public interface IActorService
{
    Task<List<ActorDto>> GetAllAsync();
    Task<ActorDto?> GetByIdAsync(int id);
    Task<ActorDto> CreateAsync(ActorCreateDto input);
    Task<bool> UpdateAsync(int id, ActorUpdateDto input);
}
