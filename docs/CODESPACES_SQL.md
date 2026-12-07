# TradePilot AI in GitHub Codespaces

GitHub does not host an SQL Server database as a repository service. GitHub Codespaces provides an isolated cloud development machine and Docker; SQL Server runs in a Docker volume owned by that Codespace.

## Open from GitHub

1. Push this repository to GitHub.
2. Open the repository in GitHub.
3. Select **Code → Codespaces → Create codespace on main**.
4. Wait for `.devcontainer/docker-compose.yml` to start SQL Server and for the post-create migration command to finish.
5. Run the API:

```bash
cd /workspaces/TradePilotAI
dotnet run --project backend/TradePilot.API/TradePilot.API.csproj
```

6. In another terminal, run the frontend:

```bash
cd /workspaces/TradePilotAI/frontend
npm run dev -- --host 0.0.0.0
```

## SQL Server

- Host inside Codespaces: `sqlserver`
- Port: `1433`
- Database: `TradePilotAI`
- Authentication: development SA credentials from `.devcontainer/docker-compose.yml`
- Persistence: Docker volume `tradepilot-codespace-sql`

The database volume persists while the Codespace exists. Deleting the Codespace or its storage removes the development database. Export or migrate data before deleting it.

## Real shared or production database

A Codespace database is suitable for development, demos and shared source collaboration. It is not a production database because the Codespace can be stopped, recreated or deleted.

For a persistent database reachable from every machine, deploy a managed SQL Server service such as Azure SQL and provide its connection string through environment variables or GitHub Codespaces secrets. Never commit a real SQL password or Azure connection string.

## GitHub Codespaces secrets

Use GitHub repository or organization secrets for production credentials, for example:

- `ConnectionStrings__DefaultConnection`
- `Jwt__Secret`

Codespaces automatically exposes repository secrets as environment variables. The Codespaces SQL password in this repository is development-only.
