# SMT.Web - Smart Task Management System

SMT.Web is an ASP.NET Core MVC application designed for smart task management. It helps users organize tasks, manage workflows, and collaborate effectively.

## Features

- **User Authentication & Authorization**: Secure login and registration using ASP.NET Core Identity. Role-based access control (RBAC).
- **Task Management**: Create, read, update, and delete (CRUD) tasks.
- **Dashboard**: Overview of task status and important metrics.
- **Data Persistence**: Uses SQL Server for reliable data storage.

## Technologies Used

- **Framework**: .NET 8 (ASP.NET Core MVC)
- **Database**: SQL Server (Entity Framework Core)
- **Frontend**: Razor Views, HTML, CSS, JavaScript (Bootstrap 5)
- **Identity**: Microsoft.AspNetCore.Identity

## Prerequisites

Before running the application, ensure you have the following installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express / LocalDB)
- Visual Studio 2022 or VS Code

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd SMT.Web
```

### 2. Configure the Database

Update the connection string in `appsettings.json` if your SQL Server instance is different from the default LocalDB.

```json
"ConnectionStrings": {
  "SMTConnection": "Server=(localdb)\\mssqllocaldb;Database=SMTDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3. Apply Migrations

Open a terminal in the project root and run the following commands to create the database and apply the latest schema:

```bash
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The application will start and listen on `https://localhost:7111` (or similar, check the terminal output).

### 5. Default Login (Seeding)

The application includes a `DbInitializer` that may seed default users and roles upon startup. Check `Data/DbInitializer.cs` for default credentials if applicable.

## Project Structure

- **Controllers**: MVC Controllers handling user requests.
- **Models**: Entity models representing the database schema.
- **Views**: Razor views for the user interface.
- **Data**: Entity Framework DbContext and migrations.
- **Services**: Business logic services (e.g., `ITaskService`).
- **wwwroot**: Static files (CSS, JS, Images).

## License

[License Name]
