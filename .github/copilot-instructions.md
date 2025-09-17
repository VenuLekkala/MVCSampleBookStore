# Copilot Instructions for MVCSample

## Project Overview
- **MVCSample** is an ASP.NET Core MVC web application targeting .NET 9.0.
- The project follows standard MVC structure: `Controllers/`, `Models/`, `Views/`, and `wwwroot/` for static assets.
- The entry point is `Program.cs`.

## Key Components
- **Controllers**: Handle HTTP requests. Example: `HomeController.cs`.
- **Models**: Data structures for business logic and view binding. Example: `BooksEntity.cs`.
- **Views**: Razor files in `Views/` (e.g., `Views/Home/Index.cshtml`).
- **Static Files**: Served from `wwwroot/` (CSS, JS, images).

## Developer Workflows
- **Build**: Use `dotnet build` from the `MVCSample` directory.
- **Run**: Use `dotnet run` to start the development server.
- **Debug**: Launch profiles are in `Properties/launchSettings.json`.
- **Configuration**: App settings in `appsettings.json` and `appsettings.Development.json`.
- **No custom test projects** detected; add tests in a `Tests/` folder if needed.

## Project-Specific Patterns
- **Views** are organized by controller name (e.g., `Views/Home/` for `HomeController`).
- **Partial views** and shared layouts are in `Views/Shared/`.
- **Static assets** are versioned and organized under `wwwroot/`.
- **No non-standard conventions** or custom build scripts detected.

## Integration Points
- **External Libraries**: Uses standard ASP.NET Core and NuGet dependencies (see `.csproj`).
- **No explicit API integrations** or microservices detected.

## Examples
- To add a new page: create a controller action, a corresponding Razor view, and update navigation in `_Layout.cshtml`.
- To add a model: define a class in `Models/` and use it in controllers/views.

## References
- `Program.cs`: Application startup and configuration.
- `Controllers/`: Request handling logic.
- `Models/`: Data and view models.
- `Views/`: UI templates.
- `wwwroot/`: Static files.

---

**Update this file if you introduce new conventions, workflows, or architectural changes.**
