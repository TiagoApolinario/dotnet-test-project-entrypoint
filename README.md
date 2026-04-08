# Staff Management Application

This repository is the reference project for the article series [Using a Test Project to Run and Debug a .NET
Application](https://tsrc.dev/blog/using-a-test-project-to-run-and-debug-a-dotnet-application-part1)
on [tsrc.dev](https://tsrc.dev). The series
walks through building a test project from scratch and using it as the application's entry point — covering CQRS with
Entity Framework Core,
PostgreSQL via Testcontainers, and integration testing patterns. A [Part
2](https://tsrc.dev/blog/using-a-test-project-to-run-and-debug-a-dotnet-application-part2) extends the setup with xUnit
fixtures and shared DI.

## Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (required for integration tests)

## Getting Started

Restore dependencies:

```bash
dotnet restore
```

## Running Tests

```bash
make test
```

Or directly:

```bash
dotnet test
```

Tests spin up a PostgreSQL container via Testcontainers, apply EF Core migrations, and run against a real database.

## Code Coverage

Generate an HTML coverage report:

```bash
make coverage
```

The report is output to `Tsrc.Tests/TestResults/CoverageReport/`.

## Database Migrations

Add a new migration:

```bash
cd Tsrc.Tests
./add-migration.sh <MigrationName>
```

## License

[MIT](LICENSE)
