using MovieApi;
using MovieCatalog.Core.DomainContracts;

namespace MovieCatalog.Data.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly MovieContext _context;

    public UnitOfWork(MovieContext context)
    {
        _context = context;
        Movies = new MovieRepository(context);
    }

    public IMovieRepository Movies { get; }

    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}