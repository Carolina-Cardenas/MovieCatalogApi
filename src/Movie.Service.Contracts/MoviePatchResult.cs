namespace MovieCatalog.ServiceContracts;

public enum MoviePatchResult
{
    MovieNotFound,
    DetailsNotFound,
    NegativeBudget,
    DocumentaryBudgetLimitExceeded,
    Updated
}
