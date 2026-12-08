# Voltage Monitoring

Imports transformer voltage readings from a JSON file into PostgreSQL and shows them in a web page:
a searchable, filterable table of transformers and a chart of their voltage over time.

- **Backend:** ASP.NET Core Web API (.NET 10), EF Core 10 + Npgsql
- **Import:** .NET console app 
- **Frontend:** Vue 3 + TypeScript, Element Plus, ECharts
- **Database:** PostgreSQL 17

## Quick start

Prerequisite: [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker Engine with Compose).

1. Put the sample file in `Data/sampledata.json` (the file is not in the repository).
2. From the repository root run:

   ```
   docker compose up --build
   ```

3. Open **http://localhost:8080**.

Start-up order: the database starts, then the importer applies the migrations, imports the file and exits,
then the API and the frontend start. The import report (accepted, skipped and reported data problems) is in the
importer's log:

```
docker compose logs importer
```

URLs
Web app: http://localhost:8080
API: http://localhost:5000 (health check: `/health`)
PostgreSQL: `localhost:5432`, database `voltage_monitoring`, user and password `voltage`
API docs (Swagger): http://localhost:5000/swagger 

Data is kept in the `pgdata` volume between runs. Running the import again does not duplicate anything.
To start from an empty database: `docker compose down -v`.

### Importing a different file

The file is read from the configuration setting `Import:FilePath`. With Docker it is set with two variables:

`IMPORT_FILE` | file name | `sampledata.json` |
`DATA_DIR` | folder on your machine that contains the file | `./Data` |

PowerShell:

```powershell
$env:IMPORT_FILE = "other.json"; docker compose up --build
```

bash:

```bash
DATA_DIR=~/Downloads/voltage IMPORT_FILE=other.json docker compose up --build
```

## API

Base URL: `http://localhost:5000` with Docker, `https://localhost:7257` when run locally.
Invalid requests return `400` with a [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) body that names the problem.
Times are UTC.

Example requests for all endpoints are in `VoltageMonitoringApi/VoltageMonitoringApi.http`.

Interactive documentation: /swagger; OpenAPI document: /openapi/v1.json.

## Local development (without Docker for the apps)

Prerequisites: .NET 10 SDK, Node.js 22.18+ or 24.12+, Docker (for the database).

```
docker compose up -d db
dotnet run --project VoltageMonitoringImporter
dotnet run --project VoltageMonitoringApi
```

The importer reads `Data/sampledata.json` relative to the current folder; another file:
`dotnet run --project VoltageMonitoringImporter -- --Import:FilePath=Data/other.json`.

Frontend (http://localhost:5173, proxies `/api` to the API on https://localhost:7257):

```
cd VoltageMonitoringApp
npm install
npm run dev
```

## Tests

```
dotnet test --project VoltageMonitoringImporter.Tests
```

- Unit tests for the import rules.
- One integration test imports the same file twice into a real PostgreSQL (Testcontainers) and needs Docker running.


## Repository layout

| Folder | Contents |
|---|---|
| `VoltageMonitoringData` | EF Core entities, configurations, migrations (shared by API and importer) |
| `VoltageMonitoringImporter` | console app that imports the JSON file |
| `VoltageMonitoringImporter.Tests` | importer unit and integration tests |
| `VoltageMonitoringApi` | Web API |
| `VoltageMonitoringApp` | Vue frontend (served by nginx in Docker, which also proxies `/api`) |
| `Data` | place for the input file (git-ignored) |
