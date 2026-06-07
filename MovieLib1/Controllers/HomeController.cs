using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MovieLib.Data;
using MovieLib1.Models;

namespace MovieLib1.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalMovies = _context.Movies.Count();
        ViewBag.TotalGenres = _context.Genres.Count();
        ViewBag.TotalWatchlistItems = _context.WatchlistItems.Count();
        ViewBag.TotalOrders = _context.Orders.Count();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}