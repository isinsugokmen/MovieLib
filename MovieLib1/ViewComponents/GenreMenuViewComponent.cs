using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieLib.Data;

namespace MovieLib.ViewComponents;

public class GenreMenuViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;

    public GenreMenuViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var genres = await _context.Genres.ToListAsync();

        return View(genres);
    }
}