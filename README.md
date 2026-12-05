# Student System

[![Build](https://github.com/eng-Youssef-sva/StudentSystem/actions/workflows/build.yml/badge.svg)](https://github.com/eng-Youssef-sva/StudentSystem/actions/workflows/build.yml)
[![GitHub stars](https://img.shields.io/github/stars/eng-Youssef-sva/StudentSystem?style=flat-square)](https://github.com/eng-Youssef-sva/StudentSystem/stargazers)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)

A small C# console application that records a student and a course with Entity Framework Core and SQL Server.

## Features

- Interactive prompts for student and course details
- EF Core models for students, courses, resources, homework, and enrollments
- SQL Server migrations

## Requirements

- .NET 10 SDK
- SQL Server (LocalDB, Express, or a full SQL Server instance)

## Run locally

```powershell
dotnet restore "StudentSystem.slnx"
dotnet build "StudentSystem.slnx" --configuration Release
dotnet run --project "StudentSystem.csproj"
```

The console app writes to SQL Server. The default connection string is in `DataAccess/ApplicationDbContext.cs`.

### Database

Run migrations against a local SQL Server instance before starting the app. Update the connection string in `DataAccess/ApplicationDbContext.cs` for your environment.

## Project structure

```text
DataAccess/
Migrations/
Models/
Program.cs
StudentSystem.csproj
StudentSystem.slnx
```

## Contributing

Issues and pull requests are welcome. Please describe the change and include steps to reproduce or verify it.


