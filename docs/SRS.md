# TradePilot AI — Software Requirements Specification

## 1. Purpose
TradePilot AI is an analytical and educational SaaS platform for NSE, BSE, NYSE and NASDAQ users. It provides market context, technical analysis, risk tools, journaling, portfolio analytics, AI explanations and subscription-ready functionality. MVP v1 does not execute orders or provide personalised investment recommendations.

## 2. MVP Scope
- Authenticated accounts with register, login, refresh, logout and password recovery.
- Market overview and instrument search using an explicitly labelled mock provider.
- Price history and technical indicator calculations.
- Watchlists with server-side API ownership checks.
- Risk/reward calculator.
- Trading journal, portfolio and journal analytics.
- Mock AI chat with structured analysis responses and usage tracking.
- Subscription plan and entitlement model.
- Responsive React dashboard and global navigation.

## 3. Core Roles
`SuperAdmin`, `Admin`, `FreeUser`, `ProUser`, `PremiumUser`. Entitlements are derived by the backend and never trusted from the client.

## 4. Functional Requirements
FR-01 User registration and secure login.
FR-02 Email verification and password reset workflows.
FR-03 JWT access and rotating refresh tokens.
FR-04 Instrument search and historical data retrieval.
FR-05 Clearly labelled simulated or live market data.
FR-06 SMA, EMA, RSI, MACD, Bollinger Bands, ATR, VWAP and volume calculations.
FR-07 Server-side market scanning and saved scan configurations.
FR-08 Risk calculator for long and short trades in INR/USD.
FR-09 User-owned journal and portfolio records with P&L analytics.
FR-10 Structured AI analysis based only on backend-retrieved data.
FR-11 Plan-based AI usage limits and subscription status.
FR-12 Notifications and price-alert architecture.
FR-13 Admin endpoints protected by role policies.

## 5. Non-Functional Requirements
- .NET 10 ASP.NET Core modular monolith and React TypeScript SPA.
- SQL Server persistence with EF Core migrations.
- HTTPS, CORS allow-list, rate limiting, validation and central error handling.
- UTC database timestamps and exchange timezone metadata.
- Decimal precision for financial values.
- Structured Serilog logs with secret and credential redaction.
- Responsive and accessible UI.
- Unit and integration coverage for financial calculations and ownership rules.

## 6. Safety and Compliance
- AI responses include informational disclaimers.
- Simulated data is prominently labelled.
- Live data is not silently substituted after provider failure.
- No trade execution or broker holdings in MVP.
- Legal review is required before licensed redistribution or advisory functionality.
