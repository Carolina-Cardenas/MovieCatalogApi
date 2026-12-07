using MovieApi.Dtos;

namespace MovieCatalog.ServiceContracts;

public enum ReviewCreateStatus
{
    Created,
    MovieNotFound,
    ReviewLimitReached
}

public sealed record ReviewCreateResult(
    ReviewCreateStatus Status,
    ReviewDto? Review = null,
    int? Limit = null);
