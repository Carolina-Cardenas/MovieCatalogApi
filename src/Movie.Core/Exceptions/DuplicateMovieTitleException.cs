namespace MovieCatalog.Core.Exceptions;

public sealed class DuplicateMovieTitleException : Exception
{
    public DuplicateMovieTitleException(Exception innerException)
        : base("A movie with this title already exists.", innerException)
    {
    }
}
