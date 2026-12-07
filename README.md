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

## Current Status
The Phase 1 foundation, premium dashboard shell, identity infrastructure, initial database migration and foundation tests are implemented. Docker and SQL Server availability are environment-dependent; mock market data is explicitly labelled as simulated.

## Run Anywhere with GitHub Codespaces

GitHub Codespaces provides the development machine and SQL Server container. Open this repository with **Code → Codespaces → Create codespace**, then the post-create setup will restore dependencies and apply EF migrations.

See `docs/CODESPACES_SQL.md` for database persistence and production guidance.

The Codespace SQL Server is development-only. A managed Azure SQL database should be used for production because GitHub/Codespaces storage is not a production database service.
