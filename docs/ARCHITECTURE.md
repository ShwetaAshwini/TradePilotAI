# TradePilot AI — Architecture

## Architectural Style
A modular monolith using clean boundaries:

- **Domain**: entities, enums, value objects and domain interfaces.
- **Application**: DTOs, use cases, validators and application interfaces.
- **Infrastructure**: EF Core, Identity, market providers, AI providers, caching and background jobs.
- **API**: controllers, middleware, configuration and authentication.
- **Frontend**: React SPA consuming versioned REST APIs.

## Runtime
React/Vite communicates with `/api/v1` over HTTPS. ASP.NET Core applies authentication, authorization, validation and exception middleware before feature services execute. EF Core persists tenant-owned records in SQL Server.

## Provider Abstraction
All market data flows through `IMarketDataProvider`, `IHistoricalDataProvider`, `IInstrumentProvider` and `IMarketNewsProvider`. The MVP explicitly registers mock implementations that return `DataMode = Simulated` and a visible source label.

## AI Pipeline
Question -> intent classification -> verified market retrieval -> indicator calculation -> rule analysis -> mock/real provider adaptation -> structured response. An AI provider receives only approved, normalized context and never directly invents prices or indicators.

## Security
ASP.NET Identity owns password hashing and account state. JWT access tokens are short lived. Refresh tokens are stored server-side and rotated. Role and subscription authorization are evaluated by the API. CORS uses a configured origin allow-list. No API secrets are shipped to the frontend.

## Observability and Resilience
Serilog writes structured logs and excludes secrets. Health checks cover API and SQL. External providers use timeout, retry and circuit-breaker policies once configured. Development remains usable when providers are absent through mock providers.

## Data Ownership
Watchlists, journal entries, portfolios, conversations and usage records include an owner/user ID and are filtered by the authenticated subject before database access.
