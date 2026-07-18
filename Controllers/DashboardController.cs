using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookstore.Data;

namespace OnlineBookstore.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalBooks = await _context.Books.CountAsync();
        ViewBag.TotalCategories = await _context.Categories.CountAsync();
        ViewBag.TotalUsers = await _context.Users.CountAsync();
        ViewBag.HasLowStock = await _context.Books.AnyAsync(b => b.StockQuantity < 5);
        ViewBag.AveragePrice = await _context.Books.AnyAsync()
            ? await _context.Books.AverageAsync(b => b.Price)
            : 0m;

        var latestBooks = await _context.Books
            .Include(b => b.Category)
            .OrderByDescending(b => b.CreatedAt)
            .Take(5)
            .ToListAsync();

        return View(latestBooks);
    }
}
