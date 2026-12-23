# Architecture

## Current implementation
- `Ordering.Api` is an independently hosted ASP.NET Core service.
- Orders are held in memory for demonstration; they are not durable.
- The service exposes health and order-creation endpoints.

## Target event-driven design
1. The Ordering service validates and persists an order.
2. It publishes an `OrderCreated` integration event through a broker adapter.
3. A consumer handles the event idempotently.
4. Retries and dead-letter handling isolate transient and poison-message failures.
5. OpenTelemetry traces requests and message processing.

## Local run
```bash
dotnet run --project src/Ordering.Api/Ordering.Api.csproj
```

This repository currently demonstrates the service boundary. A broker adapter and container orchestration are planned, not yet implemented.
