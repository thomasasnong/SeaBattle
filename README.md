[README.md](https://github.com/user-attachments/files/35623927/README.md)
# SeaBattle

A Battleship-inspired web application developed as part of my Associate Degree in Computer Programming at UCLL.

## Description

SeaBattle allows players to create games, locate hidden boats and track their results through a web interface. The application uses ASP.NET Core MVC, with Entity Framework Core for database access and ASP.NET Core Identity for authentication and authorization.

## Features

- User registration, login and account confirmation
- Role-based authorization for players and administrators
- Create, view and play personal SeaBattle games
- Random boat placement using an external API
- Coordinate validation, hit and miss detection
- Shot counters, game results and persistent game logs
- Administrative management of games, boats, locations and game logs
- Asynchronous database operations and external API requests

## Game Rules

- Each game contains three boats at distinct locations on a 6 × 6 playing field (A1–F6).
- Players enter coordinates to fire a shot.
- A hit sinks a boat; a miss increases the shot counter.
- Invalid coordinates and attempts to hit an already sunken boat do not consume a shot.
- The player wins by sinking all three boats within ten shots.
- The player loses if ten shots have been fired without sinking all three boats.

## Technologies

- C# and .NET 9
- ASP.NET Core MVC
- Entity Framework Core 9
- ASP.NET Core Identity
- Microsoft SQL Server / Azure SQL Database
- LINQ
- Razor Views, HTML, CSS and Bootstrap

## Project Structure

```text
PRG.EVA01.SeaBattle/
├── Areas/          # Identity and account management
├── Controllers/    # HTTP requests and application navigation
├── Models/         # Domain entities and database context
├── ViewModels/     # Data presented in views
├── Views/          # Razor user interface
├── Services/       # Game-specific business logic
├── Repositories/   # Data access for gameplay
├── Migrations/     # Entity Framework Core database migrations
├── wwwroot/        # Static assets
└── Program.cs      # Application configuration and startup
```

The gameplay functionality uses service and repository interfaces, dependency injection and asynchronous programming to separate business logic from data access and presentation. Other management controllers access the Entity Framework Core context directly.

## Installation

### Requirements

- .NET 9 SDK
- Microsoft SQL Server or an Azure SQL database
- Entity Framework Core CLI tools (9.x)
- Visual Studio or another compatible IDE (optional)

### 1. Restore dependencies

From the repository root:

```bash
cd PRG.EVA01.SeaBattle
dotnet restore
```

If the EF Core CLI tools are not installed:

```bash
dotnet tool install --global dotnet-ef --version 9.0.15
```

### 2. Configure the database

Set the `ConnectionStrings__DefaultConnection` environment variable to a connection string for your own database. For example, on Windows with PowerShell and a local SQL Server instance using Windows authentication:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=SeaBattle;Integrated Security=True;TrustServerCertificate=True"
```

Adjust the server and authentication settings for your environment. This example is intended for local development only. Do not commit real database credentials to the repository.

### 3. Apply database migrations

```bash
dotnet ef database update
```

### 4. Initialize Identity roles

The application requires the `Player` and `Administrator` roles. These are not automatically seeded at startup. After applying migrations, run the following SQL against your own SeaBattle database to create any missing roles:

```sql
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE NormalizedName = 'PLAYER')
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'Player', 'PLAYER', NEWID());

IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE NormalizedName = 'ADMINISTRATOR')
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'Administrator', 'ADMINISTRATOR', NEWID());
```

Newly registered users are assigned the `Player` role. Administrator access must be configured separately through Identity role assignment.

### 5. Start the application

```bash
dotnet run --launch-profile https
```

Open <https://localhost:7148> (or the address printed in the terminal). If needed, trust the local HTTPS development certificate with `dotnet dev-certs https --trust`.

Register an account and confirm it using the confirmation link displayed by the application. This is a development convenience, not a production email confirmation service.

## External API

The application uses an external random location API to generate boat positions. Creating a game requires this service to be available. The project currently has no retry limit or local fallback for unsuccessful location responses.

## About

Academic project developed at UCLL as part of the Advanced Programming course in the Associate Degree in Computer Programming.

This project is intended for educational and portfolio purposes, not production deployment.
