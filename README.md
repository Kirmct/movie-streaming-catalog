# Movie Streaming Catalog

Catalog API for a movie streaming platform, built with .NET 8 and Clean Architecture. It manages categories and genres and is covered by unit, integration and end-to-end tests.

## Stack

- C# and .NET 8, ASP.NET Core Web API
- Entity Framework Core with MySQL 8
- Docker and Docker Compose
- xUnit, FluentAssertions, Moq and Bogus

## Architecture

```
src/
  MovieStreaming.Catalog.Domain         entities, validation and domain rules
  MovieStreaming.Catalog.Application    use cases (create, get, list, update, delete)
  MovieStreaming.Catalog.Infra.Data.EF  EF Core context, repositories and unit of work
  MovieStreaming.Catalog.Api            controllers and configuration
tests/
  MovieStreaming.Catalog.UnitTests
  MovieStreaming.Catalog.IntegrationTests
  MovieStreaming.Catalog.EndToEndTests
```

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | /categories | List categories with paging and search |
| GET | /categories/{id} | Get a category |
| POST | /categories | Create a category |
| PUT | /categories/{id} | Update a category |
| DELETE | /categories/{id} | Delete a category |

## How to run

```bash
docker network create service_catalog
docker compose up -d          # starts MySQL
dotnet run --project src/MovieStreaming.Catalog.Api
```

Swagger is available at `https://localhost:7291/swagger`.

## Tests

```bash
dotnet test tests/MovieStreaming.Catalog.UnitTests
dotnet test tests/MovieStreaming.Catalog.IntegrationTests
# end-to-end tests use their own MySQL container
docker compose -f tests/MovieStreaming.Catalog.EndToEndTests/docker-compose.yml up -d
dotnet test tests/MovieStreaming.Catalog.EndToEndTests
```
