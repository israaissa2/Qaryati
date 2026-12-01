# Qaryati — Palestinian Villages Knowledge Platform

Advanced Software Engineering · Fall 2026

## Starter baseline

This is an AI-assisted starter scaffold for incremental implementation and study.
The six-project solution contains the project references and initial package choices;
no village domain, persistence, authentication or other business features are implemented yet.
Each subsequent change should be implemented, reviewed and tested before committing.

## Stack

C# / .NET 8 / ASP.NET Core Web API, with planned EF Core and SQL Server.
The final backend will include versioned REST APIs, source provenance, authorization,
external geocoding, Docker, automated tests, k6 measurements and engineering documentation.

## Run the starter

Requires the .NET 8 SDK and access to NuGet package feeds. Docker is not needed for this baseline.

```powershell
dotnet restore Qaryati.sln
dotnet build Qaryati.sln
dotnet run --project src/Qaryati.API/Qaryati.API.csproj -- --urls http://localhost:5080
```

In a second terminal:

```powershell
Invoke-RestMethod http://localhost:5080/health/live
```

Expected response: `{"status":"alive"}`. This is a bootstrap check, not a full system test.
The starter has not been compiled in the generating environment because the .NET SDK is unavailable there.
