using Microsoft.EntityFrameworkCore;
using MovieLib.Models;

namespace MovieLib.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<WatchlistItem> WatchlistItems { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<Favorite> Favorites { get; set; }
    }
}