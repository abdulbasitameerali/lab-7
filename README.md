# Books Management System (ASP.NET Core Razor Pages + SQL Server)

A straightforward CRUD web application for managing book records using **ASP.NET Core Razor Pages**, **Entity Framework Core**, and **SQL Server**.

## Features
- **Home Page (`/`)**: Displays catalog summary stats (total titles, stock copies, genres) and recently added books.
- **Books List (`/Books`)**: Browse all books with search (title, author, genre, ISBN) and genre filtering.
- **Book Details (`/Books/Details/{id}`)**: View full details for a single book.
- **Create Book (`/Books/Create`)**: Add a new book with client-side and server-side validation.
- **Edit Book (`/Books/Edit/{id}`)**: Update an existing book record while preserving `CreatedAt`.
- **Delete Book (`/Books/Delete/{id}`)**: Confirmation screen before permanently deleting a book.

## Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or .NET 8 SDK if you update `TargetFramework` to `net8.0` and `Microsoft.EntityFrameworkCore.SqlServer` to `8.0.10` in `BookManagementSystem.csproj`)
- SQL Server LocalDB (included with Visual Studio) or SQL Server / SQL Server Express

## Setup & Running Locally
1. **Create the SQL Server database & table** by running `sql/CreateBooksDb.sql` in SQL Server Management Studio (SSMS), Azure Data Studio, or `sqlcmd`:
   ```powershell
   sqlcmd -S "(localdb)\mssqllocaldb" -i sql\CreateBooksDb.sql
   ```
2. **Check the connection string** in `appsettings.json`:
   - Default (LocalDB):
     `Server=(localdb)\mssqllocaldb;Database=BooksManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
   - For SQL Server Express, change `Server=(localdb)\mssqllocaldb` to `Server=.\SQLEXPRESS`.
3. **Restore and run the app**:
   ```powershell
   dotnet restore
   dotnet run
   ```
4. Open the local URL shown in the terminal (for example `http://localhost:5154`).
