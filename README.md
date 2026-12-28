# BasicDataManagementApp

ASP.NET Core MVC web application to manage student records using Microsoft SQL Server and ADO.NET (`Microsoft.Data.SqlClient`).

## Tech Stack
- ASP.NET Core MVC (.NET 10)
- C# and Razor Views (`.cshtml`)
- Microsoft SQL Server Express
- ADO.NET (`Microsoft.Data.SqlClient`)

## Current Progress
- Set up the ASP.NET Core project and Git repository
- Added the `Student` model (`Id`, `Name`, `Email`, `Course`, `EnrollmentDate`)
- Configured the SQL Server connection string in `appsettings.json`
- Added `Database/schema.sql` and created the `BasicDataManagementDb` database with the `Students` table
- Added `Data/StudentRepository.cs` using ADO.NET for SQL Server CRUD queries (`SELECT`, `INSERT`, `UPDATE`, `DELETE`)
- Configured `Program.cs` for ASP.NET Core MVC

## Database Setup
1. Open SQL Server (e.g., `localhost\SQLEXPRESS`).
2. Run the script in `Database/schema.sql` to create the `BasicDataManagementDb` database and `Students` table.
3. Update the `DefaultConnection` string in `appsettings.json` if your SQL Server instance name is different:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BasicDataManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
