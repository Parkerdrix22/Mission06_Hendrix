using System.ComponentModel.DataAnnotations;

namespace Mission06_Hendrix.Models
{
    // Enum used for the Rating dropdown in the form
    public enum Rating
    {
        G,
        PG,
        PG13,
        R
    }

    // Movie model class
    // Represents one movie record in the database
    public class Movie
    {
        // Primary key for the Movies table
        public int MovieId { get; set; }

        // Required movie category (ex: Action, Comedy)
        [Required]
        public string Category { get; set; } = string.Empty;

        // Required movie title
        [Required]
        public string Title { get; set; } = string.Empty;

        // Required release year
        [Required]
        public int Year { get; set; }

        // Required director name
        [Required]
        public string Director { get; set; } = string.Empty;

        // Required movie rating (G, PG, PG13, R)
        [Required]
        public Rating Rating { get; set; }

        // Optional field indicating if the movie is edited
        public bool? Edited { get; set; }

        // Optional field for who the movie is lent to
        public string? LentTo { get; set; }

        // Optional notes field limited to 25 characters
        [StringLength(25)]
        public string? Notes { get; set; }
    }
}
