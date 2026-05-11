# Trackr Notes

## Slides

URL:
```text
http://localhost:3030
```

Start (w/ Docker), Stop, Stop & Reset

```bash
docker compose -f presentation/docker-compose.yml up
docker compose -f presentation/docker-compose.yml down
docker compose -f presentation/docker-compose.yml down -v
```

## Demo Flow

1. Slides
2. Run the tests.
3. Start the API with Docker Compose.
4. Open Swagger UI.
5. Create a deployment.
6. List/filter deployments.
7. Update deployment status.
8. Delete deployment.
9. Show `/health`.
10. Briefly show the code structure in VS Code.

## Core Commands

Run tests:

```bash
dotnet test trackr.sln
```

Start the API:

```bash
docker compose up --build
```

Start the API in the background:

```bash
docker compose up --build -d
```

Stop the API:

```bash
docker compose down
```

Swagger and health check:

```text
http://localhost:5000/swagger
http://localhost:5000/health
```

Local .NET run, if needed:

```bash
dotnet run --project src/Trackr.Api/Trackr.Api.csproj
```

HTTPS dev certificate, if needed:

```bash
dotnet dev-certs https --trust
```

## API Commands

List deployments:

```bash
curl http://localhost:5000/api/deployments | jq
```

Filter deployments:

```bash
curl "http://localhost:5000/api/deployments?environment=prod" | jq
curl "http://localhost:5000/api/deployments?serviceName=trackr-api&status=Succeeded" | jq
```

Create deployment:

```bash
curl -i -X POST http://localhost:5000/api/deployments \
  -H "Content-Type: application/json" \
  -d '{
    "serviceName": "trackr-api",
    "environment": "dev",
    "version": "1.0.1",
    "status": "Queued",
    "deployedBy": "manuela",
    "commitSha": "abc123",
    "notes": "Testing from curl"
  }'
```

Update status:

```bash
curl -i -X PUT http://localhost:5000/api/deployments/YOUR-ID-HERE/status \
  -H "Content-Type: application/json" \
  -d '{
    "status": "Succeeded",
    "notes": "Deployment completed"
  }'
```

Delete deployment:

```bash
curl -i -X DELETE http://localhost:5000/api/deployments/YOUR-ID-HERE
```

## Talking Points

Why this domain:

- Deployment tracking fits CI/CD and DevOps better than a generic todo example.
- It is small enough for the assignment but realistic enough to discuss design choices.

Why in-memory storage:

- The task allows simple storage.
- It keeps the demo easy to run.
- The repository interface keeps storage replaceable later.

Why tests:

- Repository tests cover core behavior.
- API integration tests cover routing, validation, JSON options, DI, and controller behavior.

Why Swagger:

- It makes the API easy to explore during the demo.
- It also acts as lightweight API documentation.

## Production Next Steps

- Replace in-memory storage with SQLite or PostgreSQL.
- Add migrations and persistence-focused tests.
- Add authentication/authorization.
- Add pagination and sorting for list endpoints.
- Use consistent `ProblemDetails` error responses.
- Add structured logging, metrics, tracing, and correlation IDs.
- Extend health checks to cover dependencies.
- Add CI/CD for build, tests, Docker image build, and scans.
- Handle configuration and secrets through environment variables or a secret store.
- Harden the container image, for example non-root user and resource limits.

## Quick Recovery

Check running containers:

```bash
docker ps
```

Check what uses port `5000`:

```bash
lsof -i :5000
```

Kill a local process:

```bash
kill <PID>
```

Git status:

```bash
git status --short
```
