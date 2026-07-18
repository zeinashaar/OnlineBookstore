using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookstore.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Book title is required")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author name is required")]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Isbn { get; set; }

    [Required]
    [Range(0.01, 10000, ErrorMessage = "Price must be greater than zero")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required]
    [Range(0, 100000)]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    [Range(1900, 2100)]
    [Display(Name = "Published Year")]
    public int PublishedYear { get; set; } = DateTime.Now.Year;

    [StringLength(700)]
    public string? Description { get; set; }

    [Display(Name = "Cover Image URL")]
    [StringLength(500)]
    public string? CoverImageUrl { get; set; }

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
