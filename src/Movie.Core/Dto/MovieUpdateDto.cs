using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    /// <summary>Data used to update an existing movie.</summary>
    public class MovieUpdateDto
    {
        /// <summary>Title of the movie. Required and must be unique.</summary>
        [Required]
        public string Title { get; set; } = string.Empty;

        /// <summary>Release year of the movie.</summary>
        public int Year { get; set; }

       /// <summary>ID of an existing genre. Required.</summary>
        [Required]
       public int GenreId { get; set; }

        /// <summary>Duration of the movie in minutes. Must be 1 or greater.</summary>
        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
    }
}