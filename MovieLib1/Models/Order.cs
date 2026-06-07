namespace MovieLib.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int MovieId { get; set; }

        public DateTime PurchasedAt { get; set; }

        public decimal TotalPrice { get; set; }

        public Movie Movie { get; set; }
    }
}