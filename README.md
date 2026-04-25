# CakeryStore

A cake store management system — built in stages.

## Stage 1 – API

REST API for managing a cake store — built with ASP.NET Core Minimal APIs and SQLite.
Intended to power a website storefront.

## Tech Stack

- .NET 10 / ASP.NET Core Minimal API
- Entity Framework Core
- SQLite

## Endpoints

### Cakes

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/cakes` | List all cakes |
| GET | `/cakes/{id}` | Get cake details |
| POST | `/cakes` | Create a new cake |
| PUT | `/cakes/{id}` | Update a cake |
| DELETE | `/cakes/{id}` | Delete a cake |

### Cake Types

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/caketypes` | List all cake types |

### Health

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/health` | Health check |

## Getting Started

```bash
cd CakeStore.Api
dotnet run
```

The database is created and migrated automatically on startup.

## Project Structure

```
CakeStore.Api/
├── Endpoints/      # Minimal API route handlers
├── Models/         # EF Core entity models
├── Dtos/           # Request/response DTOs
└── Data/           # DbContext and migrations
```
