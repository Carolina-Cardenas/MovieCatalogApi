using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Core.Pagination;

namespace MovieCatalog.Data.Repositories;

public sealed class ActorRepository : IActorRepository
{
    private readonly MovieContext _context;

    public ActorRepository(MovieContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Actor>> GetPageAsync(int page, int pageSize)
{
    var query = _context.Actors.AsNoTracking();
    var totalCount = await query.CountAsync();
    var offset = ((long)page - 1) * pageSize;

    if (offset >= totalCount)
    
    {
        return new PagedResult<Actor>(
            Array.Empty<Actor>(), page, pageSize, totalCount);
    }

    var actors = await query
        .OrderBy(actor => actor.ID)
        .Skip((int)offset)
        .Take(pageSize)
        .ToListAsync();

    return new PagedResult<Actor>(actors, page, pageSize, totalCount);
}

    public async Task<Actor?> GetByIdAsync(int id)
    {
        return await _context.Actors.FindAsync(id);
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Actors.AnyAsync(actor => actor.ID == id);
    }

    public void Add(Actor actor)
    {
        _context.Actors.Add(actor);
    }
}
