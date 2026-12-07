using MovieApi;
using MovieCatalog.Core.DomainContracts;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Core.Exceptions;
using Npgsql;

namespace MovieCatalog.Data.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly MovieContext _context;

    public UnitOfWork(MovieContext context)
    {
        _context = context;
        Movies = new MovieRepository(context);
        Actors = new ActorRepository(context);
        Reviews = new ReviewRepository(context);
    }

    public IMovieRepository Movies { get; }
    public IActorRepository Actors { get; }
    public IReviewRepository Reviews { get; }

   public async Task CompleteAsync()
{
    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException exception)
    {
        throw new SaveConflictException(exception);
    }
    catch (DbUpdateException exception)
        when (exception.InnerException is PostgresException postgres
              && postgres.SqlState == PostgresErrorCodes.UniqueViolation
              && postgres.ConstraintName == "UX_Movies_Title")
    {
        throw new DuplicateMovieTitleException(exception);
    }
}}
