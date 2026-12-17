using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    /// <summary>Data required to create a movie.</summary>
    public class MovieCreateDto
    {
        /// <summary>Title of the movie. Required and must be unique.</summary>
        [Required]
        public string Title { get; set; } = string.Empty;

        /// <summary>Release year of the movie.</summary>
        public int Year { get; set; }

        /// <summary>ID of an existing genre.</summary>
        public int GenreId { get; set; }

        /// <summary>Duration of the movie in minutes. Must be 1 or greater.</summary>
        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
    }
}