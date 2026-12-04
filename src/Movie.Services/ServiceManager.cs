using MovieCatalog.ServiceContracts;

namespace MovieCatalog.Services;

public sealed class ServiceManager : IServiceManager
{
    public ServiceManager(IMovieService movies)
    {
        Movies = movies;
    }

    public IMovieService Movies { get; }
}
