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

Main project structure:

```text
BulkyBook/
├── Controllers/       # Request handling and controller logic
├── Data/              # DbContext and database seeding
├── Models/            # Application/domain models
├── Views/             # Razor views
├── Migrations/        # Entity Framework Core migrations
├── wwwroot/           # Static files such as CSS, JavaScript, and images
├── appsettings.json   # General configuration
├── Program.cs         # Entry point and dependency configuration
└── BulkyBook.csproj   # Project and package references
```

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
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=5432;Database=bulkybooknet;Username=postgres;Password=your_password"
```

## Running the Project

From the project root:

```bash
dotnet restore
dotnet build
dotnet run
```

Then open the HTTPS URL displayed by ASP.NET Core in the terminal.

## Database Migrations

If model changes require database schema changes, create and apply migrations with the EF Core CLI:

```bash
dotnet ef migrations add NamaMigration
dotnet ef database update
```

Make sure PostgreSQL is running and that the connection string is correct before running these commands.

The project also supports seeding through the `--seed` argument:

```bash
dotnet run -- --seed
```

The seeder adds initial category data if that data does not already exist.

## Development

Recommended development workflow:

1. Create or update a model.
2. Add or adjust the DbContext.
3. Create a migration if the database schema changes.
4. Add an action to a controller.
5. Create or update a Razor view.
6. Test the application behavior locally.
7. Commit changes in small, understandable sections.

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