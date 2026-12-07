# TradePilot AI — Development Roadmap

## Phase 1 — Foundation (Current)
- Inspect environment and create solution baseline.
- Create backend configuration, SQL/EF context and migrations.
- Configure Identity, JWT, refresh tokens and authorization policies.
- Configure Swagger, Serilog, CORS, health checks and central errors.
- Replace weather scaffold with versioned health/system endpoints.
- Scaffold React frontend and create environment configuration.
- Add foundation unit/integration tests.

## MVP Gate
Phase 1 is complete when backend builds/tests pass, database migrations are reproducible, authentication endpoints work, frontend renders an authenticated shell, and no weather scaffold remains.

## Subsequent Phases
Phase 2: premium dashboard/layout/watchlists.
Phase 3: provider abstraction, mock market data, history, indicators and scanner.
Phase 4: risk calculator, journal and portfolio.
Phase 5: structured mock/real AI, conversations and usage limits.
Phase 6: plans, payment abstraction, admin and notifications.
Phase 7: security review, test expansion, Docker, CI/CD and deployment docs.
