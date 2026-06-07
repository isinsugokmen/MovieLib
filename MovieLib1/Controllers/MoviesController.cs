using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieLib.Data;
using MovieLib.Models;

namespace MovieLib.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;

    public MoviesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? genreId, string? searchString)
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();
        ViewBag.FavoritesCount = _context.Favorites.Count();

        var movies = _context.Movies
            .Include(m => m.Genre)
            .AsQueryable();

        if (genreId.HasValue)
        {
            movies = movies.Where(m => m.GenreId == genreId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.ToLower();

            movies = movies.Where(m =>
                m.Title.ToLower().Contains(searchString));
        }

        return View(await movies.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();
        ViewBag.FavoritesCount = _context.Favorites.Count();

        var movie = await _context.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        return View(movie);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();
        ViewBag.FavoritesCount = _context.Favorites.Count();

        ViewBag.Genres = new SelectList(
            _context.Genres,
            "Id",
            "Name");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.WatchlistCount = _context.WatchlistItems.Count();
            ViewBag.FavoritesCount = _context.Favorites.Count();

            ViewBag.Genres = new SelectList(
                _context.Genres,
                "Id",
                "Name");

            return View(movie);
        }

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();
        ViewBag.FavoritesCount = _context.Favorites.Count();

        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound();

        ViewBag.Genres = new SelectList(
            _context.Genres,
            "Id",
            "Name",
            movie.GenreId);

        return View(movie);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.WatchlistCount = _context.WatchlistItems.Count();
            ViewBag.FavoritesCount = _context.Favorites.Count();

            ViewBag.Genres = new SelectList(
                _context.Genres,
                "Id",
                "Name",
                movie.GenreId);

            return View(movie);
        }

        _context.Movies.Update(movie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();
        ViewBag.FavoritesCount = _context.Favorites.Count();

        var movie = await _context.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}