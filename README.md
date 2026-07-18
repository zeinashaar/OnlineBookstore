# Online Bookstore

ASP.NET Core MVC university project with EF Core Code First, SQL Server LocalDB, authentication, roles, CRUD, and Web API.

## Requirements Covered

- Register with validation
- Password hashing
- Role assignment: Admin / User
- Login / Logout using Cookie Authentication
- Protected pages with `[Authorize(Roles = "Admin")]`
- MVC architecture: Models, Controllers, Views
- EF Core Code First database
- CRUD operations for Books
- One-to-many relationship: Category -> Books
- LINQ: Where, Include, OrderBy, Count, Any, FirstOrDefault
- REST API with full CRUD returning JSON
- Postman-testable endpoints
- Optional features: search, filter, sorting, and admin dashboard

## Demo Admin

Email: `admin@bookstore.com`
Password: `Admin123!`

## Run

Open `OnlineBookstore.csproj` in Visual Studio 2022 and run.

Default URLs:

- `https://localhost:7166`
- `http://localhost:5166`

## API

- `GET /api/books`
- `GET /api/books/1`
- `POST /api/books`
- `PUT /api/books/1`
- `DELETE /api/books/1`

## Updated API

Swagger UI:

- `https://localhost:7166/swagger`
- `http://localhost:5166/swagger`

Books:

- `GET /api/books` supports search, category, price, stock, sorting, and pagination query parameters.
- `GET /api/books/{id}`
- `POST /api/books`
- `PUT /api/books/{id}`
- `DELETE /api/books/{id}`

Categories:

- `GET /api/categories`
- `GET /api/categories/{id}`
- `POST /api/categories`
- `PUT /api/categories/{id}`
- `DELETE /api/categories/{id}`
