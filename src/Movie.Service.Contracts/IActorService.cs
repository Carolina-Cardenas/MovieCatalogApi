using MovieApi.Dtos;
using MovieCatalog.Core.Pagination;

namespace MovieCatalog.ServiceContracts;

public interface IActorService
{
    Task<PagedResult<ActorDto>> GetPageAsync(int page, int pageSize);
    Task<ActorDto?> GetByIdAsync(int id);
    Task<ActorDto> CreateAsync(ActorCreateDto input);
    Task<bool> UpdateAsync(int id, ActorUpdateDto input);
}