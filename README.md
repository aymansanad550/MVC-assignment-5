# GymManagementSystemG02 - MVC Session 05

Route Academy MVC assignment, Session 05. ASP.NET Core MVC app for a gym: Session and Membership modules, AutoMapper profiles, generic repositories and image upload, on top of the Session 04 Member, Trainer and Plan modules.

| | |
|---|---|
| Framework | ASP.NET Core MVC on .NET 9 (`net9.0`) |
| Database | SQL Server through EF Core 9 (`Microsoft.EntityFrameworkCore.SqlServer`) |
| Solution file | `GymManagementSystemG02.sln` (repository root) |
| Project | `GymManagementSystemG02/GymManagementSystemG02.csproj` |
| Database name | `GymDb02` |

## Requirements

* .NET 9 SDK - https://dotnet.microsoft.com/download/dotnet/9.0
* SQL Server (Express, Developer or Standard) or SQL Server LocalDB, which installs with Visual Studio

## Open, build and run

Open `GymManagementSystemG02.sln` in Visual Studio or Rider and press F5, or from the repository root:

```
dotnet build
dotnet run --project GymManagementSystemG02
```

The console prints the URL the app listens on (http://localhost:5000 by default). The default route is the Plans list.

## Set the connection string

Edit `GymManagementSystemG02/appsettings.json`, key `ConnectionStrings:DefaultConnection`.

Shipped value (default local SQL Server instance, Windows authentication):

```
Server=.;Database=GymDb02;Trusted_Connection=True;TrustServerCertificate=True
```

LocalDB instead of a full instance:

```
Server=(localdb)\MSSQLLocalDB;Database=GymDb02;Trusted_Connection=True;TrustServerCertificate=True
```

SQL Server login instead of Windows authentication:

```
Server=localhost;Database=GymDb02;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True
```

You can also override it without editing the file: `set ConnectionStrings__DefaultConnection=...` on Windows, `export ConnectionStrings__DefaultConnection=...` on macOS/Linux.

You do not have to edit this at all if your machine only has LocalDB: the app falls back to it automatically and prints which connection it used.

## Create the database

Pick one of these:

1. **Automatic.** Just run the app. On startup `Program.cs` tries the connection string from `appsettings.json` first and, if that one fails, SQL Server LocalDB (`Server=(localdb)\MSSQLLocalDB`, which installs with Visual Studio). With the connection that worked it applies the EF Core migrations, so the `GymDb02` database and every table are created if they are missing, and it prints which connection it used, for example `[Startup] Database ready using the SQL Server LocalDB fallback (Server=(localdb)\MSSQLLocalDB;Database=GymDb02).` If both connections fail it prints the reason for each one and the app still starts.
2. **EF Core CLI.** Install the tool once with `dotnet tool install --global dotnet-ef`, then from the repository root:
   `dotnet ef database update --project GymManagementSystemG02`
3. **SQL script.** Open `database/GymManagementSystemG02.sql` in SQL Server Management Studio or Azure Data Studio and execute it. It creates the database and the full schema, and it is safe to run more than once.

The migrations that define the schema are in `GymManagementSystemG02/Migrations`. The tables start empty; add records from the app.
