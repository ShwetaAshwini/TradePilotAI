# Development Status — 27 November 2026

## Completed
- Inspected environment: .NET 10.0.103, Node 22.21.0 and npm 10.9.4.
- Baseline and final Phase 1 backend builds succeed.
- React 19/Vite 8 frontend scaffold and premium dashboard shell added.
- Frontend production build succeeds.
- Clean architecture foundation and SQL Server EF Core context added.
- Initial EF Core migration and model snapshot generated.
- Identity, JWT, refresh-token rotation, password reset hooks and role infrastructure implemented.
- Versioned authentication and system status endpoints implemented.
- Central exception handling, Swagger, Serilog, CORS and health checks configured.
- Mock provider status endpoint returns an explicit `Simulated` mode.
- Foundation unit and integration tests pass: 3/3.
- Implemented owner-filtered watchlist CRUD service and JWT-authorized APIs.
- Implemented mock market overview, instrument search and historical candle provider responses.
- Added `Market Overview` and `Stock Explorer` React routes using the API client.
- Added market and instrument integration/unit coverage.
- Added 5 tests; solution now passes 7 tests total.
- Frontend and backend builds pass.
- Added mathematically structured SMA, EMA, RSI and Bollinger indicator calculations.
- Added insufficient-data handling and timeframe/source metadata.
- Added long/short risk and position sizing service with validation.
- Added `POST /api/v1/risk/calculate`.
- Added `POST /api/v1/instruments/{symbol}/indicators`.
- Added Risk Calculator React page and API client integration.
- Added SMA, insufficient-data, long-trade and invalid-risk unit tests.
- Backend suite now passes 12 tests.

## Database
- Initial migration: `20261127105708_InitialCreate`.
- SQL Server LocalDB was unavailable during validation, so migration application was not executed.

## API
- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/logout`
- `POST /api/v1/auth/forgot-password`
- `POST /api/v1/auth/reset-password`
- `GET /api/v1/system/status`
- `GET /health`
- `GET /api/v1/market/overview`
- `GET /api/v1/market/status`
- `GET /api/v1/instruments/search`
- `GET /api/v1/instruments/{symbol}/history`
- `GET|POST|DELETE /api/v1/watchlists`
- `POST|DELETE /api/v1/watchlists/{id}/items`
- `POST /api/v1/risk/calculate`
- `POST /api/v1/instruments/{symbol}/indicators`

## Resolved Environment Issues
- Local SQL Server is running and `TradePilotAI` database was created with 13 migrated tables.
- GitHub Codespaces SQL Server configuration added for database access from any machine.
- NuGet vulnerability audit reports no vulnerable packages.
- Password reset notifier abstraction and optional SMTP delivery implemented.
- Docker is only optional: Codespaces includes the container environment while local Windows can use SQL Server directly.

## External Configuration Pending
- Configure SMTP secrets only when real password-reset email delivery is required.
- Configure Azure SQL or another managed database for production; Codespaces SQL is development/storage-bound to the Codespace.

## Next Phase
1. Apply migrations to a reachable SQL Server instance.
2. Add watchlist entities and owner-filtered CRUD APIs.
3. Implement mocked market instruments and historical data APIs.
4. Add technical indicator calculation services and tests.
5. Extend the React shell into feature routes and stock data views.
6. Implement trading journal entities and owner-filtered APIs.
7. Implement portfolio entities and transaction/P&L calculations.
8. Add Technical Analysis frontend route.
9. Remediate package vulnerability warnings.

### Remaining Phase Work
- Add persisted seed instruments and migration seed process.
- Complete the Phase 5 AI assistant and usage-limit modules.
- Add frontend management for persisted watchlists.
- Remediate vulnerable package advisories.

## Phase 4 — Trading Journal and Portfolio
- Added owner-filtered trading journal entities, migration, DTOs, services and JWT-authorized CRUD APIs.
- Added portfolio transaction entities and owner-filtered BUY/SELL transaction APIs.
- Added calculated open holdings, average cost basis, invested value, realized P&L and fees.
- Added authenticated React journal and portfolio workflows.
- Added login and registration UI with access-token storage.

## GitHub Codespaces SQL — 27 November 2026
- Added `.devcontainer` configuration for .NET 10, Node and SQL Server 2022.
- SQL data is stored in a persistent Codespaces Docker volume.
- Post-create setup restores dependencies and applies EF migrations.
- Added GitHub Actions validation for backend tests and frontend build.
- Local SQL Server service is also running and available at `localhost` for Windows development.
- Codespaces SQL credentials are development-only; production requires Azure SQL or another managed database with secrets.
