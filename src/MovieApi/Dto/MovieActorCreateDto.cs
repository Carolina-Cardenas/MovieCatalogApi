using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    public class MovieActorCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ActorId { get; set; }

        [Required]
        public string Role { get; set; } = string.Empty;
    }
}