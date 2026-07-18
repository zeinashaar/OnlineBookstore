using System.ComponentModel.DataAnnotations;

namespace OnlineBookstore.Models.Api;

public class BookCreateDto
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Isbn { get; set; }

    [Range(0.01, 10000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [Range(1900, 2100)]
    public int PublishedYear { get; set; } = DateTime.Now.Year;

    [StringLength(700)]
    public string? Description { get; set; }

    [StringLength(500)]
    public string? CoverImageUrl { get; set; }

    [Required]
    public int CategoryId { get; set; }
}
