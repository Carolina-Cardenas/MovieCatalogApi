namespace MovieCatalog.ServiceContracts;

public enum MovieUpdateResult
{
    MovieNotFound,
    InvalidGenre,
    DocumentaryBudgetLimitExceeded,
    DocumentaryActorLimitExceeded,
    Updated
}