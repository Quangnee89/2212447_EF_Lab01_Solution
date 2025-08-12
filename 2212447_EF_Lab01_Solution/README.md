# EF Lab Solution (VS Code + SQL Server, .NET 8, EF Core)

This solution covers **all tasks** in your EF Lab PDF:

- **Q1 – Code First to New Database** (`Q1_CodeFirstToNewDatabase`)
- **Q2 – Code First to Existing Database / Reverse engineer** (`Q2_CodeFirstToExistingDatabase`)
- **Q3 – Model First** (simulated with EF Core model + EnsureCreated) (`Q3_ModelFirst`)
- **Q4 – Database First** (`Q4_DatabaseFirst`)

> ✅ Works with Visual Studio Code + SQL Server (LocalDB or SQL Express).  
> EF Core packages included. Each project has a runnable `Program.cs` that **executes the required commands** (create DB, insert, query, update, delete, list, etc.).

---

## Prerequisites

1. **.NET 8 SDK** – https://dotnet.microsoft.com/download
2. **SQL Server** (LocalDB or Express) – on Windows, LocalDB comes with Visual Studio; or install SQL Server Express.
3. **EF Core CLI** (optional, for scaffolding yourself):  
   ```bash
   dotnet tool update --global dotnet-ef
   ```

> By default, projects connect to `Server=(localdb)\MSSQLLocalDB`. If you use another instance (e.g., `.\SQLEXPRESS`), set an environment variable so all projects pick it up:
>
> **Windows (PowerShell):**
> ```powershell
> $env:EF_LAB_CS = "Server=.\SQLEXPRESS;Database={DB};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
> ```
> Replace `.\SQLEXPRESS` with your server name. `{DB}` will be replaced per project (EF_Lab_Q1, EF_Lab_Q2, EF_Lab_Q3, EF_Lab_Q4).

---

## Project-by-project

### Q1 – Code First to New Database
- Path: `Q1_CodeFirstToNewDatabase/`
- What it does:
  - Builds the **model** (`Blog`, `Post`) and **context** (`BloggingContext`).
  - **Generates DB** from the model (Code First) using `EnsureCreated()`.
  - **Inserts** Blogs and Posts exactly as in the lab.
  - **Queries** Posts where Blog name = `"Xã hội"`.
  - **Deletes** PostId = 4 via `Attach + Remove`.
  - **Updates** PostId = 3 title to `"Tin không tự nhiên"` via `Attach + Modified`.
  - **Lists** all Blogs with their Posts.
- Run:
  ```bash
  dotnet run --project Q1_CodeFirstToNewDatabase
  ```

### Q2 – Code First to Existing Database (reverse/gieo mã nguồn)
- Path: `Q2_CodeFirstToExistingDatabase/`
- First, **create the database** from the SQL script:
  ```sql
  -- open in SSMS or Azure Data Studio
  :r Scripts/CreateQ2Database.sql
  ```
  Or run the file content manually.
- The project already includes **scaffolded-style** classes and mappings. To regenerate yourself with EF CLI:
  ```bash
  dotnet ef dbcontext scaffold "
    Server=(localdb)\MSSQLLocalDB;Database=EF_Lab_Q2;Trusted_Connection=True;TrustServerCertificate=True" 
    Microsoft.EntityFrameworkCore.SqlServer --context EfLabQ2Context --output-dir . --force
  ```
- **Add Student table** with:
  ```sql
  :r Scripts/AddStudent.sql
  ```
  Optionally re-run the scaffold command.
- Run:
  ```bash
  dotnet run --project Q2_CodeFirstToExistingDatabase
  ```

### Q3 – Model First (simulated on VS Code)
- Path: `Q3_ModelFirst/`
- EF Core (and VS Code) doesn’t ship a visual EDMX designer.  
  Here we **define the conceptual model in code** (Fluent API) and **generate the DB**.
- Run:
  ```bash
  dotnet run --project Q3_ModelFirst
  ```

### Q4 – Database First
- Path: `Q4_DatabaseFirst/`
- Create DB from script:
  ```sql
  :r Scripts/CreateQ4Database.sql
  ```
- The project includes typical scaffolded mappings. To scaffold yourself:
  ```bash
  dotnet ef dbcontext scaffold "
    Server=(localdb)\MSSQLLocalDB;Database=EF_Lab_Q4;Trusted_Connection=True;TrustServerCertificate=True"
    Microsoft.EntityFrameworkCore.SqlServer --context EfLabQ4Context --output-dir . --force
  ```
- Run:
  ```bash
  dotnet run --project Q4_DatabaseFirst
  ```

---

## Notes
- If LocalDB isn’t installed, configure `EF_LAB_CS` or edit `Conn.Get()` in each project to point to your SQL Server.
- You can open the folder in **VS Code** and use the integrated terminal to run commands.
- Everything prints to the console so you can verify each required step.
