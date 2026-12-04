namespace MovieApi.Dtos
{
    public class MovieActorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BirthYear { get; set; }
        public string? Role { get; set; }
    }
}