using System.Text.Json.Serialization;

namespace MovieApi.Dtos;

public sealed class MoviePatchDto
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("details")]
    public MovieDetailsPatchDto Details { get; set; } = new();
}

public sealed class MovieDetailsPatchDto
{
    [JsonPropertyName("budget")]
    public decimal? Budget { get; set; }
}