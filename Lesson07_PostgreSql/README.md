# Lesson 07 - PostgreSQL with Entity Framework

CRUD REST API that stores its data in PostgreSQL.

## Setup (once per computer)

```
dotnet tool install --global dotnet-ef --version 11.0.1
```

## Setup (once per project)

1. Install the NuGet packages:
   - Npgsql.EntityFrameworkCore.PostgreSQL
   - Microsoft.EntityFrameworkCore.Design
2. Save the connection string in User Secrets, never in appsettings.json:
   `Host=localhost;Port=5432;Database=filament_db;Username=postgres;Password=<your password>`

## Migrations (run inside the project folder, with the API stopped)

| Command | What it does |
|---|---|
| `dotnet ef migrations add <Name>` | creates a migration from the classes |
| `dotnet ef database update` | applies the migrations to the database |
| `dotnet ef migrations list` | shows the migrations |
| `dotnet ef migrations remove` | deletes the last one, if it was not applied |
