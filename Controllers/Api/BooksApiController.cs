using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookstore.Data;
using OnlineBookstore.Models;
using OnlineBookstore.Models.Api;

namespace OnlineBookstore.Controllers.Api;

[ApiController]
[Route("api/books")]
[Produces("application/json")]
public class BooksApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BooksApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BookReadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookReadDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] bool? inStock,
        [FromQuery] string sortBy = "title",
        [FromQuery] string sortDirection = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Author.Contains(term) ||
                (b.Isbn != null && b.Isbn.Contains(term)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(b => b.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(b => b.Price <= maxPrice.Value);
        }

        if (inStock == true)
        {
            query = query.Where(b => b.StockQuantity > 0);
        }
        else if (inStock == false)
        {
            query = query.Where(b => b.StockQuantity == 0);
        }

        var descending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);
        query = sortBy.ToLowerInvariant() switch
        {
            "price" => descending ? query.OrderByDescending(b => b.Price) : query.OrderBy(b => b.Price),
            "author" => descending ? query.OrderByDescending(b => b.Author) : query.OrderBy(b => b.Author),
            "year" => descending ? query.OrderByDescending(b => b.PublishedYear) : query.OrderBy(b => b.PublishedYear),
            "stock" => descending ? query.OrderByDescending(b => b.StockQuantity) : query.OrderBy(b => b.StockQuantity),
            "created" => descending ? query.OrderByDescending(b => b.CreatedAt) : query.OrderBy(b => b.CreatedAt),
            _ => descending ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title)
        };

        var totalItems = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookReadDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Isbn = b.Isbn,
                Price = b.Price,
                StockQuantity = b.StockQuantity,
                PublishedYear = b.PublishedYear,
                Description = b.Description,
                CoverImageUrl = b.CoverImageUrl,
                CategoryId = b.CategoryId,
                CategoryName = b.Category != null ? b.Category.Name : string.Empty
            })
            .ToListAsync();

        return Ok(new PagedResult<BookReadDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
        });
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookReadDto>> GetById(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);

        return book is null
            ? NotFound(new { message = "Book not found" })
            : Ok(ToReadDto(book));
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookReadDto>> Create(BookCreateDto dto)
    {
        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            return BadRequest(new { message = "Invalid category id" });
        }

        if (!string.IsNullOrWhiteSpace(dto.Isbn) &&
            await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn.Trim()))
        {
            return Conflict(new { message = "A book with the same ISBN already exists" });
        }

        var book = new Book
        {
            Title = dto.Title.Trim(),
            Author = dto.Author.Trim(),
            Isbn = dto.Isbn?.Trim(),
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            PublishedYear = dto.PublishedYear,
            Description = dto.Description?.Trim(),
            CoverImageUrl = dto.CoverImageUrl?.Trim(),
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var created = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .FirstAsync(b => b.Id == book.Id);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToReadDto(created));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(BookReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookReadDto>> Update(int id, BookUpdateDto dto)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null)
        {
            return NotFound(new { message = "Book not found" });
        }

        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            return BadRequest(new { message = "Invalid category id" });
        }

        if (!string.IsNullOrWhiteSpace(dto.Isbn) &&
            await _context.Books.AnyAsync(b => b.Id != id && b.Isbn == dto.Isbn.Trim()))
        {
            return Conflict(new { message = "A book with the same ISBN already exists" });
        }

        book.Title = dto.Title.Trim();
        book.Author = dto.Author.Trim();
        book.Isbn = dto.Isbn?.Trim();
        book.Price = dto.Price;
        book.StockQuantity = dto.StockQuantity;
        book.PublishedYear = dto.PublishedYear;
        book.Description = dto.Description?.Trim();
        book.CoverImageUrl = dto.CoverImageUrl?.Trim();
        book.CategoryId = dto.CategoryId;

        await _context.SaveChangesAsync();

        var updated = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .FirstAsync(b => b.Id == book.Id);

        return Ok(ToReadDto(updated));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null)
        {
            return NotFound(new { message = "Book not found" });
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static BookReadDto ToReadDto(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Author = book.Author,
        Isbn = book.Isbn,
        Price = book.Price,
        StockQuantity = book.StockQuantity,
        PublishedYear = book.PublishedYear,
        Description = book.Description,
        CoverImageUrl = book.CoverImageUrl,
        CategoryId = book.CategoryId,
        CategoryName = book.Category?.Name ?? string.Empty
    };
}
