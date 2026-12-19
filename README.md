# Movie Streaming Catalog

[![CI](https://github.com/Kirmct/movie-streaming-catalog/actions/workflows/ci.yml/badge.svg)](https://github.com/Kirmct/movie-streaming-catalog/actions/workflows/ci.yml)

Catalog API for a movie streaming platform, built with .NET 6 and Clean Architecture. It manages categories and genres and is covered by unit, integration and end-to-end tests.

## Stack

- C# and .NET 6, ASP.NET Core Web API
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
cp .env.example .env          # then set MYSQL_ROOT_PASSWORD in .env
docker network create service_catalog
docker compose up -d          # starts MySQL
export ConnectionStrings__CatalogDb="Server=catalogdb;Port=3306;Database=catalog;Uid=root;Pwd=<your password>;"
dotnet run --project src/MovieStreaming.Catalog.Api
```

Database passwords are not stored in the repository: the config files use the placeholder `YOUR_PASSWORD`, and Docker Compose reads `MYSQL_ROOT_PASSWORD` from `.env`.

Swagger is available at `https://localhost:7291/swagger`.

## Tests

```bash
dotnet test tests/MovieStreaming.Catalog.UnitTests
dotnet test tests/MovieStreaming.Catalog.IntegrationTests
# end-to-end tests use their own MySQL container
docker compose --env-file .env -f tests/MovieStreaming.Catalog.EndToEndTests/docker-compose.yml up -d
export ConnectionStrings__CatalogDb="Server=localhost;Port=33060;Database=catalog_e2e;Uid=root;Pwd=<your password>;"
dotnet test tests/MovieStreaming.Catalog.EndToEndTests
```
