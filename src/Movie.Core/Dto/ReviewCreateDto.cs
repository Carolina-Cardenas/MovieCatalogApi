using System.ComponentModel.DataAnnotations;

namespace MovieApi.Dtos
{
    /// <summary>Data required to create a review.</summary>
    public class ReviewCreateDto
    {
        /// <summary>Name of the person who wrote the review. Required.</summary>
        [Required]
        public string ReviewerName { get; set; } = string.Empty;

        /// <summary>Text of the review. Required.</summary>
        [Required]
        public string Comment { get; set; } = string.Empty;

        /// <summary>Rating from 1 to 5.</summary>
        [Range(1, 5)]
        public int Rating { get; set; }
    }
}