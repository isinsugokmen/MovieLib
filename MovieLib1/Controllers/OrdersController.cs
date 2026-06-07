using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieLib.Data;
using MovieLib.Models;

namespace MovieLib.Controllers;

public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Purchase(int movieId)
    {
        var order = new Order
        {
            MovieId = movieId,
            UserId = 1,
            PurchasedAt = DateTime.Now,
            TotalPrice = 0
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.WatchlistCount = _context.WatchlistItems.Count();

        var orders = await _context.Orders
            .Include(o => o.Movie)
            .ToListAsync();

        return View(orders);
    }
}