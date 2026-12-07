# TradePilot AI — Database Design

## Technology
SQL Server with Entity Framework Core Code First and migration-based changes.

## Financial Precision
Use `decimal(18,6)` for prices and P&L values, `decimal(18,4)` for rates and percentages, and `decimal(18,2)` for account balances where exchange/quote precision permits. Store timestamps in UTC. Store each exchange's IANA/timezone name separately.

## Initial Entities
Users and Identity tables, refresh tokens, user profiles/preferences, exchanges, instruments, market prices, watchlists/items, scanner configurations, trading strategies/parameters, journal entries/attachments, portfolios/holdings/transactions, AI conversations/messages/analysis/usage, price alerts, notifications, subscription plans/user subscriptions/payment transactions, news articles and audit logs.

## Key Ownership Rules
- A journal, portfolio, watchlist, conversation and price alert belongs to exactly one user.
- Queries for user-owned records require the authenticated user ID.
- Admin audit and usage data is separately authorized.

## Indexes
Unique indexes for normalized instrument symbol plus exchange and Identity refresh token hashes. Composite indexes for market price lookup, user watchlist ownership, journal owner/date and portfolio owner/date. Foreign keys use normal referential constraints; soft deletion is limited to records requiring audit/recovery semantics.

## Migration Strategy
Initial migrations create the schema. Each later change uses an EF migration and seed scripts remain idempotent. Financial multi-record updates use SQL transactions.
