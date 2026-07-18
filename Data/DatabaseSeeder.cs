using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineBookstore.Models;

namespace OnlineBookstore.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Programming", Description = "ASP.NET, C#, and software development books" },
                new Category { Name = "Databases", Description = "SQL Server, EF Core, and database design" },
                new Category { Name = "Networks", Description = "Computer networks and security" },
                new Category { Name = "Artificial Intelligence", Description = "AI, machine learning, and data science" }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Books.AnyAsync())
        {
            var programming = await db.Categories.FirstAsync(c => c.Name == "Programming");
            var databases = await db.Categories.FirstAsync(c => c.Name == "Databases");
            var networks = await db.Categories.FirstAsync(c => c.Name == "Networks");
            var ai = await db.Categories.FirstAsync(c => c.Name == "Artificial Intelligence");

            db.Books.AddRange(
                new Book
                {
                    Title = "ASP.NET Core MVC From Zero",
                    Author = "Academic Team",
                    Isbn = "978-100000001",
                    Price = 18.50m,
                    StockQuantity = 15,
                    PublishedYear = 2026,
                    Description = "A practical book for learning MVC, Controllers, Views, Models, and Razor Pages.",
                    CategoryId = programming.Id,
                    CoverImageUrl = "/images/books/aspnet-core.svg"
                },
                new Book
                {
                    Title = "Entity Framework Core Code First",
                    Author = "Database Lab",
                    Isbn = "978-100000002",
                    Price = 22.00m,
                    StockQuantity = 12,
                    PublishedYear = 2025,
                    Description = "Explains DbContext, DbSet, migrations, and relationships using EF Core.",
                    CategoryId = databases.Id,
                    CoverImageUrl = "/images/books/ef-core.svg"
                },
                new Book
                {
                    Title = "REST API with JSON",
                    Author = "Web API Group",
                    Isbn = "978-100000003",
                    Price = 16.75m,
                    StockQuantity = 20,
                    PublishedYear = 2026,
                    Description = "A simple guide to building API Controllers and testing endpoints with Postman.",
                    CategoryId = programming.Id,
                    CoverImageUrl = "/images/books/rest-api.svg"
                },
                new Book
                {
                    Title = "Computer Networks Essentials",
                    Author = "Network Department",
                    Isbn = "978-100000004",
                    Price = 19.25m,
                    StockQuantity = 8,
                    PublishedYear = 2024,
                    Description = "Basic concepts in networks, protocols, and network services.",
                    CategoryId = networks.Id,
                    CoverImageUrl = "/images/books/networks.svg"
                },
                new Book
                {
                    Title = "Artificial Intelligence Basics",
                    Author = "AI Research Unit",
                    Isbn = "978-100000005",
                    Price = 24.00m,
                    StockQuantity = 10,
                    PublishedYear = 2026,
                    Description = "Introduction to AI concepts and practical applications.",
                    CategoryId = ai.Id,
                    CoverImageUrl = "/images/books/ai-basics.svg"
                }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync(u => u.Email == "admin@bookstore.com"))
        {
            var admin = new ApplicationUser
            {
                FullName = "System Administrator",
                Email = "admin@bookstore.com",
                Role = "Admin",
                CreatedAt = DateTime.Now
            };

            var hasher = new PasswordHasher<ApplicationUser>();
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}
