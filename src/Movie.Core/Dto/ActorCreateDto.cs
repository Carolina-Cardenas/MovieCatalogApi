using System.ComponentModel.DataAnnotations;


namespace MovieApi.Dtos
{
    /// <summary>Data required to create an actor.</summary>
    public class ActorCreateDto
    {
        /// <summary>Full name of the actor. Required.</summary>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>Year the actor was born.</summary>
        public int BirthYear { get; set; }
    }
}