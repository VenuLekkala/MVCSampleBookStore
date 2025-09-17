# MVCSample

## Overview
MVCSample is an ASP.NET Core MVC web application targeting .NET 9.0. It demonstrates CRUD operations for a Book entity using Entity Framework Core.

## Project Structure
- **Controllers/**: MVC controllers (e.g., `HomeController.cs`, `BookController.cs`)
- **Models/**: Data models (e.g., `BooksEntity.cs`) DB First Approch
- **Views/**: Razor views organized by controller (e.g., `Views/Book/Index.cshtml`)
- **wwwroot/**: Static files (CSS, JS, images)
- **appsettings.json**: Application configuration
- **Program.cs**: Application entry point

## Developer Workflows
- **Build**: `dotnet build`
- **Run**: `dotnet run`
- **Debug**: Use launch profiles in `Properties/launchSettings.json`
- **Database**: Uses Entity Framework Core; ensure the database is configured in `BooksDbContext`

## Book CRUD Features
- **Index**: Lists all books with action links for Details, Edit, and Delete
- **Create**: Form to add a new book with validation
- **Edit**: Form to update book details with validation
- **Delete**: Confirmation page to remove a book
- **Details**: View book details (if implemented)

## Conventions & Patterns
- Views use Bootstrap for styling
- Validation uses ASP.NET Core tag helpers and partials
- Controller and view names follow standard MVC conventions
- All DB operations in controllers are asynchronous

## How to Add a New Feature
1. Add a model in `Models/`
2. Add controller actions in `Controllers/`
3. Add corresponding Razor views in `Views/ControllerName/`
4. Update navigation in `_Layout.cshtml` if needed

## Getting Started
1. Restore dependencies: `dotnet restore`
2. Build: `dotnet build`
3. Run: `dotnet run`
4. Access the app at the URL shown in the terminal

---

For more details, see `.github/copilot-instructions.md` for AI agent guidance.
