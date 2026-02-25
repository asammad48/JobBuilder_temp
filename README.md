# JobBuilder (.NET 10) - Clean Architecture

## Build & Run (local)
```bash
dotnet restore
dotnet build
dotnet run --project src/JobBuilder.Api
dotnet run --project src/JobBuilder.WorkerService
```

## Docker
```bash
docker compose build
docker compose up
```

- API: http://localhost:8080/swagger
- Health: http://localhost:8080/api/health
