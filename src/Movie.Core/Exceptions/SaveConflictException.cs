namespace MovieCatalog.Core.Exceptions;

public sealed class SaveConflictException : Exception
{
    public SaveConflictException(Exception innerException)
        : base("A conflict occurred while saving changes.", innerException)
    {
    }
}
