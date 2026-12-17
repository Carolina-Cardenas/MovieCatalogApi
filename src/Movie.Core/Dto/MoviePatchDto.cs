using System.Text.Json.Serialization;

namespace MovieApi.Dtos;

/// <summary>Values that can be changed with a JSON Patch request.</summary>
public sealed class MoviePatchDto
{
    /// <summary>New title of the movie. Patch path: /title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>Details to change.</summary>
    [JsonPropertyName("details")]
    public MovieDetailsPatchDto Details { get; set; } = new();
}

/// <summary>Movie details that can be changed with a JSON Patch request.</summary>
public sealed class MovieDetailsPatchDto
{
    /// <summary>New budget of the movie. Patch path: /details/budget.</summary>
    [JsonPropertyName("budget")]
    public decimal? Budget { get; set; }
}