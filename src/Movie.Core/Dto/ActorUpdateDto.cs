using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    /// <summary>Data used to update an existing actor.</summary>
    public class ActorUpdateDto
    {
        /// <summary>Full name of the actor. Required.</summary>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>Year the actor was born.</summary>
        public int BirthYear { get; set; }
    }
}