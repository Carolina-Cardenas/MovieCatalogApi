using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    public class MovieUpdateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        [Required]
       public int GenreId { get; set; }

        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
    }
}