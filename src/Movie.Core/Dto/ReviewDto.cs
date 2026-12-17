namespace MovieApi.Dtos
{
    /// <summary>A review returned by the API.</summary>
    public class ReviewDto
    {
        /// <summary>Unique ID of the review.</summary>
        public int Id { get; set; }
        /// <summary>Name of the person who wrote the review.</summary>
        public string ReviewerName { get; set; } = string.Empty;
        /// <summary>Text of the review.</summary>
        public string Comment { get; set; } = string.Empty;
        /// <summary>Rating from 1 to 5.</summary>
        public int Rating { get; set; }
    }
}