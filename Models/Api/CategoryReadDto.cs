namespace OnlineBookstore.Models.Api;

public class CategoryReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int BooksCount { get; set; }
}
