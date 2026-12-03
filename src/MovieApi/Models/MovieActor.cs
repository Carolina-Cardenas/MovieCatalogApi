namespace MovieApi.Models
{
    public class MovieActor
    {
        public int ActorId { get; set; }
        public int MovieId { get; set; }
        public string? Role { get; set; }

        public Actor Actor { get; set; } = null!;
    }
}