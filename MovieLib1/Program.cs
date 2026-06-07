using Microsoft.EntityFrameworkCore;
using MovieLib.Data;
using MovieLib.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed Genres
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Genres.Any())
    {
        context.Genres.AddRange(
            new Genre { Name = "Action" },
            new Genre { Name = "Comedy" },
            new Genre { Name = "Drama" },
            new Genre { Name = "Sci-Fi" },
            new Genre { Name = "Horror" }
        );

        context.SaveChanges();
    }
}

app.Run();