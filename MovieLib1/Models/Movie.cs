using System.ComponentModel.DataAnnotations;

namespace MovieLib.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Director { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }

        public int DurationMinutes { get; set; }

        public bool IsSerials { get; set; }

        public string PosterPath { get; set; } = string.Empty;

        [Range(0, 10)]
        public double Rating { get; set; }

        public int GenreId { get; set; }

        public Genre? Genre { get; set; }
    }
}