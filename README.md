# BulkyBook

BulkyBook is an e-commerce application project built with **ASP.NET Core MVC .NET 11** for learning and development purposes.

This project is used to learn how to build an MVC web application, manage data with Entity Framework Core, use PostgreSQL, and organize an application in a maintainable and extensible structure.

> This project is still under development and is not intended for production use.

## Learning Goals

- Understand the ASP.NET Core MVC structure.
- Learn how to create controllers, models, views, and routes.
- Understand dependency injection and application configuration.
- Use Entity Framework Core to access a database.
- Connect an ASP.NET Core application to PostgreSQL.
- Apply convention-over-configuration, including snake_case naming conventions.
- Build e-commerce features incrementally.

## Technologies

- .NET 11
- ASP.NET Core MVC
- C#
- Entity Framework Core
- PostgreSQL
- Npgsql
- EF Core Naming Conventions
- Razor Views
- Bootstrap/CSS from the default MVC template

## Project Structure

```text
BookStore/
├── BulkyBookWeb/              # ASP.NET Core MVC entry point and presentation layer
│   ├── Controllers/           # Handles HTTP requests
│   ├── Views/                 # Razor views
│   ├── wwwroot/               # Static CSS, JavaScript, and images
│   ├── appsettings.json       # Application and database configuration
│   └── Program.cs             # Service registration and application startup
├── BulkyBook.Business/        # Application/business logic layer
├── BulkyBook.DataAccess/      # EF Core DbContext, migrations, and seeding
│   ├── Data/                  # AppDbContext and DbSeeder
│   └── Migrations/            # EF Core migration files
├── BulkyBook.Models/          # Shared domain/entity models
└── BulkyBook.Utility/         # Shared helper and utility code
```

The application currently has a separate web entry point and reusable class libraries. The intended dependency flow is:

```text
BulkyBookWeb
  ├── BulkyBook.Business
  │     ├── BulkyBook.DataAccess
  │     │     ├── BulkyBook.Models
  │     │     └── BulkyBook.Utility
  │     ├── BulkyBook.Models
  │     └── BulkyBook.Utility
  └── BulkyBook.DataAccess
        ├── BulkyBook.Models
        └── BulkyBook.Utility
```

The arrows represent project references: a project may use public types from projects listed below it, but lower-level projects should not reference the web project.

### Project Responsibilities

| Project | Responsibility |
|---|---|
| `BulkyBookWeb` | ASP.NET Core MVC host; configures dependency injection, PostgreSQL, routing, middleware, controllers, and Razor views. |
| `BulkyBook.Business` | Intended location for application services and business rules. It can depend on data-access, model, and utility projects. |
| `BulkyBook.DataAccess` | Owns `AppDbContext`, EF Core migrations, database queries/persistence code, and `DbSeeder`. |
| `BulkyBook.Models` | Stores shared domain/entity classes such as `Category`. |
| `BulkyBook.Utility` | Stores shared helpers and reusable cross-project utilities. |

### Project Reference Flow

The project references are declared in each `.csproj` file:

- `BulkyBookWeb` references `BulkyBook.Business` and `BulkyBook.DataAccess`.
- `BulkyBook.Business` references `BulkyBook.Models`, `BulkyBook.Utility`, and `BulkyBook.DataAccess`.
- `BulkyBook.DataAccess` references `BulkyBook.Models` and `BulkyBook.Utility`.
- `BulkyBook.Models` and `BulkyBook.Utility` have no project references.

Keeping references this way prevents presentation concerns from leaking into the data-access or domain layers. If the business layer grows, controllers should delegate to business services rather than directly accessing EF Core whenever practical.

### Application Flow

1. `BulkyBookWeb/Program.cs` creates the ASP.NET Core application builder.
2. MVC controllers and routing are registered.
3. `AppDbContext` is registered for dependency injection and configured with PostgreSQL and the snake_case naming convention.
4. The application is built and middleware is configured.
5. Requests are mapped to a controller action through conventional MVC routing.
6. The controller uses injected services or `AppDbContext` and works with shared types from `BulkyBook.Models`.
7. The response is rendered through a Razor view or returned as another HTTP result.

The normal route pattern is:

```text
Browser
  -> BulkyBookWeb middleware/routing
  -> Controller
  -> Business/DataAccess service (as implemented)
  -> AppDbContext / PostgreSQL
  -> Controller
  -> Razor view
  -> Browser
```

For seeding, `Program.cs` checks for `--seed`, creates an application service scope, resolves `AppDbContext`, and calls `DbSeeder.SeedAsync`. The seeder adds initial category records only when they do not already exist. It exits after seeding instead of starting the web server.

## Development Requirements

Make sure your development environment has:

- .NET SDK 11
- PostgreSQL
- An editor such as Visual Studio Code or Visual Studio
- C# Dev Kit or a suitable C# extension when using VS Code

## Database Configuration

The PostgreSQL connection is configured through `ConnectionStrings:Postgres`. For local development, use `appsettings.Development.json` or User Secrets so credentials are not written directly to source control.

Example development values:

```json
{
  "ConnectionStrings": {
    "Postgres": "Host=localhost;Port=5432;Database=bulkybooknet;Username=postgres;Password=your_password"
  }
}
```

Do not commit development credentials containing real passwords to the repository. For sensitive credentials, use environment variables or `dotnet user-secrets`.

Example User Secrets setup:

```bash
cd BulkyBookWeb
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=5432;Database=bulkybooknet;Username=postgres;Password=your_password"
```

## Running the Project

From the project root:

```bash
dotnet restore BulkyBookWeb/BulkyBookWeb.csproj
dotnet build BulkyBookWeb/BulkyBookWeb.csproj --no-restore
dotnet run --project BulkyBookWeb/BulkyBookWeb.csproj
```

Then open the HTTPS URL displayed by ASP.NET Core in the terminal.

## Database Migrations

If model changes require database schema changes, create and apply migrations with the EF Core CLI:

```bash
dotnet ef migrations add NamaMigration --project BulkyBook.DataAccess --startup-project BulkyBookWeb
dotnet ef database update --project BulkyBook.DataAccess --startup-project BulkyBookWeb
```

Make sure PostgreSQL is running and that the connection string is correct before running these commands.

The project also supports seeding through the `--seed` argument:

```bash
dotnet run --project BulkyBookWeb/BulkyBookWeb.csproj -- --seed
```

The seeder adds initial category data if that data does not already exist.

## Development

Recommended development workflow:

1. Create or update a model.
2. Add or adjust `DbSet` properties and `AppDbContext` configuration.
3. Create a migration if the database schema changes.
4. Add business logic/services in `BulkyBook.Business` when appropriate.
5. Add an action to a controller.
6. Create or update a Razor view.
7. Test the application behavior locally.
8. Commit changes in small, understandable sections.

Possible areas for further development:

- Category CRUD.
- User registration and login.
- Product catalog and product details.
- Shopping cart.
- Checkout and orders.
- Payment processing.
- Inventory management.
- Admin dashboard.
- Validation, pagination, searching, and filtering.
- Unit testing and integration testing.
- Secure production configuration.

## Notes

- The project was created for learning and development purposes.
- The API, database schema, UI, and features may change at any time.
- The example data and credentials are not for production use.
- Before deploying to production, review security, secret configuration, error handling, authorization, and deployment.

## License

No license has been specified. Add a suitable license before distributing or publishing the project.