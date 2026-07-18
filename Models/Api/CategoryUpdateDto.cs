using System.ComponentModel.DataAnnotations;

namespace OnlineBookstore.Models.Api;

public class CategoryUpdateDto
{
    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }
}
