using MovieCatalog.ServiceContracts;

namespace MovieCatalog.Services;

public sealed class ServiceManager : IServiceManager
{
    public ServiceManager(
        IMovieService movies,
        IActorService actors,
        IReviewService reviews)
    {
        Movies = movies;
        Actors = actors;
        Reviews = reviews;
    }

    public IMovieService Movies { get; }
    public IActorService Actors { get; }
    public IReviewService Reviews { get; }
}