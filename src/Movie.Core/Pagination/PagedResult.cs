using System.Text.Json.Serialization;

namespace MovieCatalog.Core.Pagination;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    [property: JsonPropertyName("currentPage")] int Page,
    int PageSize,
    [property: JsonPropertyName("totalItems")] int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}