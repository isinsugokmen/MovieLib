namespace MovieLib.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public int UserId { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public Movie Movie { get; set; }
    }
}