using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieLib.Data;
using MovieLib.Models;

namespace MovieLib.Controllers;

public class WatchlistController : Controller
{
    private readonly ApplicationDbContext _context;

    public WatchlistController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();

        var items = await _context.WatchlistItems
            .Include(w => w.Movie)
            .ThenInclude(m => m.Genre)
            .ToListAsync();

        return View(items);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int movieId)
    {
        var item = await _context.WatchlistItems
            .FirstOrDefaultAsync(x => x.MovieId == movieId);

        if (item == null)
        {
            item = new WatchlistItem
            {
                MovieId = movieId,
                UserId = 1,
                Quantity = 1,
                Price = 0
            };

            _context.WatchlistItems.Add(item);
        }
        else
        {
            item.Quantity++;
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Movies");
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await _context.WatchlistItems.FindAsync(id);

        if (item != null)
        {
            _context.WatchlistItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}