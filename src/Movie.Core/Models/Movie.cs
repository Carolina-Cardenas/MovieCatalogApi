using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MovieApi.Models;

public class Movie
{
    public int ID { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }

    public int GenreId { get; set; }

    [JsonIgnore]
    public Genre? GenreInfo { get; set; }

    [NotMapped]
    public string Genre => GenreInfo?.Name ?? string.Empty;

    public int Duration { get; set; }

    public MovieDetails? Details { get; set; }

    public List<Review> Reviews { get; set; } = new List<Review>();

    public List<Actor> Actors { get; set; } = new List<Actor>();

    public List<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}