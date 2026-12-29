# BasicDataManagementApp

A basic ASP.NET Core MVC web application to manage student records using Microsoft SQL Server and ADO.NET (`Microsoft.Data.SqlClient`).

## Tech Stack
- ASP.NET Core MVC (.NET 10)
- C# and Razor Views (`.cshtml`)
- Microsoft SQL Server Express
- ADO.NET (`Microsoft.Data.SqlClient`)
- Bootstrap 5 (default template styling)

## Features
- **Create:** Add a new student (`Name`, `Email`, `Course`, `EnrollmentDate`) with basic form validation.
- **Read:** View all students stored in SQL Server in a table.
- **Update:** Edit an existing student's details.
- **Delete:** Delete a student after a confirmation step.

## Project Structure
```text
BasicDataManagementApp/
├── Controllers/
│   ├── HomeController.cs
│   └── StudentsController.cs
├── Data/
│   └── StudentRepository.cs      # Direct ADO.NET SQL Server CRUD queries
├── Database/
│   └── schema.sql                # SQL script to create DB and Students table
├── Models/
│   ├── ErrorViewModel.cs
│   └── Student.cs
├── Views/
│   ├── Home/
│   ├── Shared/
│   └── Students/                 # Index, Create, Edit, Delete (.cshtml)
├── appsettings.json              # SQL Server connection string
└── Program.cs                    # MVC startup and route configuration
```

## Setup Instructions

### Prerequisites
- .NET 10 SDK
- Microsoft SQL Server Express (e.g., `localhost\SQLEXPRESS`)

### 1. Clone the repository
```powershell
git clone https://github.com/anitta544/BasicDataManagementApp.git
cd BasicDataManagementApp
```

### 2. Create the database and table
Run `Database/schema.sql` on your SQL Server instance (using SQL Server Management Studio or the VS Code MSSQL extension). This creates:
- Database: `BasicDataManagementDb`
- Table: `Students` (`Id`, `Name`, `Email`, `Course`, `EnrollmentDate`)

### 3. Update the connection string (if needed)
Check `appsettings.json` and change `DefaultConnection` if your SQL Server instance name is different:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BasicDataManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 4. Run the application
```powershell
dotnet run
```
Open the URL shown in the terminal (e.g., `http://localhost:5xxx`) and click **Students** in the top menu.
