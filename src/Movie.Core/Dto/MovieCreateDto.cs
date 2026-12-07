using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    public class MovieCreateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        public int GenreId { get; set; }

        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
    }
}