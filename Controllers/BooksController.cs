using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineBookstore.Data;
using OnlineBookstore.Models;

namespace OnlineBookstore.Controllers;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? searchTerm, int? categoryId, decimal? minPrice, decimal? maxPrice, string? sort)
    {
        var booksQuery = _context.Books
            .Include(b => b.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            booksQuery = booksQuery.Where(b =>
                b.Title.Contains(searchTerm) ||
                b.Author.Contains(searchTerm) ||
                (b.Isbn != null && b.Isbn.Contains(searchTerm)));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            booksQuery = booksQuery.Where(b => b.CategoryId == categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            booksQuery = booksQuery.Where(b => b.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            booksQuery = booksQuery.Where(b => b.Price <= maxPrice.Value);
        }

        booksQuery = sort switch
        {
            "price_asc" => booksQuery.OrderBy(b => b.Price),
            "price_desc" => booksQuery.OrderByDescending(b => b.Price),
            "newest" => booksQuery.OrderByDescending(b => b.CreatedAt),
            _ => booksQuery.OrderBy(b => b.Title)
        };

        await LoadCategoriesAsync(categoryId);
        ViewBag.SearchTerm = searchTerm;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.Sort = sort;

        return View(await booksQuery.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _context.Books
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new Book { PublishedYear = DateTime.Now.Year });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!await _context.Categories.AnyAsync(c => c.Id == book.CategoryId))
        {
            ModelState.AddModelError(nameof(book.CategoryId), "Please choose a valid category");
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(book.CategoryId);
            return View(book);
        }

        book.CreatedAt = DateTime.Now;
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Book created successfully";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync(book.CategoryId);
        return View(book);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
        {
            return BadRequest();
        }

        if (!await _context.Categories.AnyAsync(c => c.Id == book.CategoryId))
        {
            ModelState.AddModelError(nameof(book.CategoryId), "Please choose a valid category");
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(book.CategoryId);
            return View(book);
        }

        var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (existingBook == null)
        {
            return NotFound();
        }

        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.Isbn = book.Isbn;
        existingBook.Price = book.Price;
        existingBook.StockQuantity = book.StockQuantity;
        existingBook.PublishedYear = book.PublishedYear;
        existingBook.Description = book.Description;
        existingBook.CoverImageUrl = book.CoverImageUrl;
        existingBook.CategoryId = book.CategoryId;

        await _context.SaveChangesAsync();
        TempData["Success"] = "Book updated successfully";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Book deleted successfully";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selectedCategoryId = null)
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewBag.CategoryOptions = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }
}
