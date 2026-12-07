using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Core.Pagination;

namespace MovieCatalog.Services;

public sealed class ActorService : IActorService
{
    private readonly IUnitOfWork _unitOfWork;

    public ActorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ActorDto>> GetPageAsync(int page, int pageSize)
{
    var result = await _unitOfWork.Actors.GetPageAsync(page, pageSize);
    var items = result.Items.Select(ToDto).ToList();

    return new PagedResult<ActorDto>(
        items, result.Page, result.PageSize, result.TotalCount);
}

    public async Task<ActorDto?> GetByIdAsync(int id)
    {
        var actor = await _unitOfWork.Actors.GetByIdAsync(id);
        return actor == null ? null : ToDto(actor);
    }

    public async Task<ActorDto> CreateAsync(ActorCreateDto input)
    {
        var actor = new Actor
        {
            Name = input.Name,
            BirthYear = input.BirthYear
        };

        _unitOfWork.Actors.Add(actor);
        await _unitOfWork.CompleteAsync();

        return ToDto(actor);
    }

    public async Task<bool> UpdateAsync(int id, ActorUpdateDto input)
    {
        var actor = await _unitOfWork.Actors.GetByIdAsync(id);

        if (actor == null)
        {
            return false;
        }

        actor.Name = input.Name;
        actor.BirthYear = input.BirthYear;

        await _unitOfWork.CompleteAsync();
        return true;
    }

    private static ActorDto ToDto(Actor actor)
    {
        return new ActorDto
        {
            Id = actor.ID,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };
    }
}
