# API Documentation

All API routes are under `/api/v1`.

## Authentication
- `POST /auth/register` — create an account and assign `FreeUser`.
- `POST /auth/login` — verify credentials and issue access/refresh tokens.
- `POST /auth/refresh` — rotate a valid refresh token.
- `POST /auth/logout` — revoke a refresh token.
- `POST /auth/forgot-password` — generate an abstracted reset flow without account enumeration.
- `POST /auth/reset-password` — reset with an Identity password-reset token.

## System
- `GET /system/status` — application and market-data provider status.
- `GET /health` — EF-backed health check.

## Responses
Errors use consistent JSON `{ "error": "message" }` responses. Protected endpoints require bearer JWT authentication. User-owned resources must always be filtered by authenticated subject in application services.
