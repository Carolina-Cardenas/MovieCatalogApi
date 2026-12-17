namespace MovieApi.Dtos
{
    /// <summary>A movie returned by the API.</summary>
    public class MovieDto
    {
        /// <summary>Unique ID of the movie.</summary>
        public int Id { get; set; }
        /// <summary>Title of the movie.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Release year of the movie.</summary>
        public int Year { get; set; }
        /// <summary>Name of the genre of the movie.</summary>
        public string Genre { get; set; } = string.Empty;
        /// <summary>Duration of the movie in minutes.</summary>
        public int Duration { get; set; }
    }
}