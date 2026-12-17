namespace MovieApi.Dtos
{
    /// <summary>An actor as listed inside a movie.</summary>
    public class MovieActorDto
    {
        /// <summary>Unique ID of the actor.</summary>
        public int Id { get; set; }
        /// <summary>Full name of the actor.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Year the actor was born.</summary>
        public int BirthYear { get; set; }
        /// <summary>Role the actor plays in the movie.</summary>
        public string? Role { get; set; }
    }
}