namespace MovieCatalog.Core.Exceptions;

public sealed class DocumentaryActorLimitException : Exception
{
    public DocumentaryActorLimitException()
        : base("A documentary can have at most 10 actors.")
    {
    }
}
