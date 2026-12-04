using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;

namespace MovieCatalog.Data.Repositories;

public sealed class ActorRepository : IActorRepository
{
    private readonly MovieContext _context;

    public ActorRepository(MovieContext context)
    {
        _context = context;
    }

    public Task<List<Actor>> GetAllAsync()
    {
        return _context.Actors.AsNoTracking().ToListAsync();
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
