# TradePilot AI

TradePilot AI is an educational and analytical trading SaaS foundation for Indian and US markets. The MVP does not execute orders and must not be presented as guaranteed financial advice.

## Stack
- React 19, TypeScript, Vite, Tailwind CSS
- ASP.NET Core .NET 10 Web API
- SQL Server and Entity Framework Core
- ASP.NET Identity, JWT and rotating refresh tokens
- Recharts and TradingView Lightweight Charts

## Local Development

### Backend
```powershell
cd backend
dotnet restore
 dotnet ef database update --project TradePilot.Infrastructure --startup-project TradePilot.API
 dotnet run --project TradePilot.API
```

OpenAPI: `https://localhost:7122/swagger`
Health: `https://localhost:7122/health`

Configure SQL Server, JWT and CORS using environment variables or `appsettings.Development.json`. Never commit real secrets.

### Frontend
```powershell
cd frontend
npm install
npm run dev
```

Copy `.env.example` to `.env.local` and set `VITE_API_BASE_URL` if needed.

## Validation
```powershell
dotnet test .\backend\TradePilotAI.slnx
npm run build
```

## GitHub Pages and Railway deployment

1. Authenticate Git with an account that can push to `ShwetaAshwini/TradePilotAI`.
2. Push `main` to the configured origin.
3. In GitHub, open **Settings → Pages** and select **GitHub Actions** as the source.
4. In Railway, create a service from this GitHub repository. Railway will use the root `Dockerfile` and `railway.json`.
5. Add a persistent PostgreSQL database service in Railway and link its `DATABASE_URL` to the API service. The API accepts a Railway PostgreSQL URL and applies EF Core migrations at startup. Production startup fails if no persistent database is configured; it will not silently store accounts in memory.
   - `Jwt__Secret`
   - `AlphaVantage__ApiKey` (keep this as a Railway secret; do not commit it)
   - optionally `AlphaVantage__IntradayEntitlement=delayed` or `realtime`, matching the Alpha Vantage plan
   - `Cors__AllowedOrigins=https://shwetaashwini.github.io`
   - optionally `Jwt__Issuer` and `Jwt__Audience`
6. Add the Railway API base URL to the GitHub repository variable `VITE_API_BASE_URL`, including `/api/v1`, for example `https://your-api.up.railway.app/api/v1`.
7. Run the `Deploy TradePilot frontend` workflow.

Accounts created before persistent storage was configured may have been lost when the in-memory API restarted; those users need to register again after PostgreSQL is connected.

## Current Status
The API persists account and watchlist data in PostgreSQL and applies EF Core migrations at startup. Equity quotes and price history use Alpha Vantage and fail clearly when its key is missing or the provider rejects a request; the app does not substitute sample prices. Real-time or 15-minute-delayed quotes apply only to US markets when the key entitlement supports the configured mode. India quotes use the provider's latest available quote and must not be presented as real-time. Daily, weekly and monthly history is end-of-day data. The stock dropdown is a curated catalogue of frequently traded symbols; the Market Scanner checks one selected symbol per request. Market news remains simulated. The AI Assistant uses rules-based educational templates; it does not connect to a generative AI model or read personal portfolio data.

## Run Anywhere with GitHub Codespaces

GitHub Codespaces provides the development machine and SQL Server container. Open this repository with **Code → Codespaces → Create codespace**, then the post-create setup will restore dependencies and apply EF migrations.

See `docs/CODESPACES_SQL.md` for database persistence and production guidance.

The Codespace SQL Server is development-only. A managed Azure SQL database should be used for production because GitHub/Codespaces storage is not a production database service.
