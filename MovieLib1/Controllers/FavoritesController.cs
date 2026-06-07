using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieLib.Data;
using MovieLib.Models;

namespace MovieLib.Controllers;

public class FavoritesController : Controller
{
    private readonly ApplicationDbContext _context;

    public FavoritesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();
        ViewBag.FavoritesCount = _context.Favorites.Count();

        var favorites = await _context.Favorites
            .Include(f => f.Movie)
            .ToListAsync();

        return View(favorites);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int movieId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.MovieId == movieId);

        if (favorite == null)
        {
            favorite = new Favorite
            {
                MovieId = movieId,
                UserId = 1
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index", "Movies");
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var favorite = await _context.Favorites.FindAsync(id);

        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}