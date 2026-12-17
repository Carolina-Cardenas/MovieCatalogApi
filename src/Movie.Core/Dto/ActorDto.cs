namespace MovieApi.Dtos
{
    /// <summary>An actor returned by the API.</summary>
    public class ActorDto
    {
        /// <summary>Unique ID of the actor.</summary>
        public int Id { get; set; }
        /// <summary>Full name of the actor.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Year the actor was born.</summary>
        public int BirthYear { get; set; }

         /// <summary>Role the actor plays in a movie. Only set when the actor is listed for a movie.</summary>
         public string? Role { get; set; }
    }
}