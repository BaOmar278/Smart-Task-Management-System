SMT.Web – Smart Task Management System

SMT.Web is a smart task management system built with ASP.NET Core MVC.
It helps individuals and teams organize tasks, track progress, and manage workflows efficiently through a clean and user-friendly interface.

✨ Features

🔐 Authentication & Authorization

Secure login and registration using ASP.NET Core Identity

Role-Based Access Control (RBAC)

📝 Task Management

Create, view, update, and delete tasks (CRUD)

Organize tasks by status and priority

📊 Dashboard

Overview of task statuses

Key metrics for productivity tracking

💾 Data Persistence

Reliable data storage using SQL Server

Managed via Entity Framework Core

🛠️ Technologies Used

Framework: ASP.NET Core MVC (.NET 8)

Database: SQL Server, Entity Framework Core

Frontend: Razor Views, HTML, CSS, JavaScript

UI Framework: Bootstrap 5

Authentication: Microsoft.AspNetCore.Identity

📋 Prerequisites

Before running the project, make sure you have the following installed:

.NET 8 SDK

SQL Server / SQL Server Express / LocalDB

Visual Studio 2022 or VS Code

🚀 Getting Started
1️⃣ Clone the Repository
git clone <repository-url>
cd SMT.Web

2️⃣ Configure the Database

Update the connection string in appsettings.json if needed:

"ConnectionStrings": {
  "SMTConnection": "Server=(localdb)\\mssqllocaldb;Database=SMTDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}

3️⃣ Apply Migrations

Run the following command to create the database and apply migrations:

dotnet ef database update

4️⃣ Run the Application
dotnet run


The application will run on:
https://localhost:7111 (check the terminal for the exact port).

5️⃣ Default Users & Roles (Seeding)

The project includes a DbInitializer that may seed default roles and users on startup.
You can review or update this logic in:

Data/DbInitializer.cs

📁 Project Structure
SMT.Web
│
├── Controllers   # Handles HTTP requests
├── Models        # Entity and View models
├── Views         # Razor UI views
├── Data          # DbContext, Migrations, Seeders
├── Services      # Business logic (e.g. ITaskService)
├── wwwroot       # Static files (CSS, JS, Images)
└── Program.cs    # Application entry point

🎯 Purpose

This project was built to demonstrate:

ASP.NET Core MVC fundamentals

CRUD operations with Entity Framework Core

Authentication, authorization, and role management

Clean project structure suitable for real-world applications

📄 License

This project is for educational and demonstration purposes.
You are free to use and modify it as needed.