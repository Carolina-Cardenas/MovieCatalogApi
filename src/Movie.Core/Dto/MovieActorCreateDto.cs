using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    /// <summary>Data used to add an actor to a movie, or to change the actor's role.</summary>
    public class MovieActorCreateDto
    {
        /// <summary>ID of an existing actor. Must be 1 or greater.</summary>
        [Range(1, int.MaxValue)]
        public int ActorId { get; set; }

        /// <summary>Role the actor plays in the movie. Required.</summary>
        [Required]
        public string Role { get; set; } = string.Empty;
    }
}