using MovieApi.Models;

namespace MovieApi.Dtos
{
    /// <summary>A movie with its details, reviews and actors.</summary>
    public class MovieDetailDto
    {
        /// <summary>Unique ID of the movie.</summary>
        public int Id { get; set; }
        /// <summary>Title of the movie.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Release year of the movie.</summary>
        public int Year { get; set; }
        /// <summary>Name of the genre of the movie.</summary>
        public string Genre { get; set; } = string.Empty;
        /// <summary>Duration of the movie in minutes.</summary>
        public int Duration { get; set; }

        /// <summary>Extra details about the movie, such as its budget.</summary>
        public MovieDetails? Details { get; set; }
        /// <summary>Reviews written for the movie.</summary>
        public List<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
       
       /// <summary>Actors in the movie, with their roles.</summary>
       public List<MovieActorDto> Actors { get; set; } = new List<MovieActorDto>();
    }
}