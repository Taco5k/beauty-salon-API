# Stage API: salon and clinic management backend

ASP.NET Core 8 + PostgreSQL API for a beauty salon and skin clinic in Baghdad: bookings, a point-of-sale cart, invoices with partial and delayed payments, customer wallets, staff, reports, and an Arabic AI assistant that answers questions about the business data.

## Live demo

- API and Swagger: https://salon-api.taco5k.site
- Dashboard: https://salon.taco5k.site

| Role | Email | Password |
| --- | --- | --- |
| Owner (super admin) | owner@demo.com | Demo@1234 |
| Admin | admin@demo.com | Demo@1234 |
| Reception | reception@demo.com | Demo@1234 |
| Department | department@demo.com | Demo@1234 |
| Doctor | doctor@demo.com | Demo@1234 |

The demo data is made up (160 customers, about eight months of bookings and invoices, prices in IQD) and is wiped and seeded again every night. Demo accounts can't change their password, and uploads are off.

## Where this project came from

Stage ran in production for a real salon and clinic. It was built by a small team:

- **Mohammed Thaier** started the project in September 2024 and wrote the core: the entity model, auth, reservations, carts, items, employees, the code generator in `Gen/` and most of the architecture (about 390 commits).
- **I (Taco5k)** joined in March 2025 and built the money and reporting side: wallet deposits and advance payments, partial and delayed payments, the transaction log and transaction statistics, the doctor role, Excel export of invoices, and the Gemini AI assistant (about 190 commits).
- The dashboard was written by another teammate on a commercial template, so its repository is private.

For this public version I removed secrets from the git history (with `git filter-repo`, checked with gitleaks), and made a small set of fixes, listed under "Key decisions". The rest is left as the team wrote it.

## Features

- **Reservations**: per employee calendar, states from pending to done, a log of every change, QR codes for customers.
- **POS cart and invoices**: services and products per employee, item and cart discounts, invoice now and pay later, partial payments, delayed payment tracking.
- **Customer wallet**: deposits and advance payments, pay an invoice from the wallet, full wallet history.
- **Reports**: income by cash, wallet and deposits, split by salon and clinic, invoice and reservation reports, Excel export.
- **AI assistant**: ask in Arabic ("كم فاتورة غير مدفوعة هذا الشهر؟"), Gemini writes a SQL query from the live database schema, the API runs it and Gemini answers in Arabic with the numbers. Conversations are saved.
- **Roles**: super admin, admin, reception, department, doctor.
- **Localization**: English, Arabic and Kurdish messages.

## Architecture

```mermaid
flowchart LR
    Dash["Dashboard (Nuxt 3 SPA)"] -->|JWT| API
    subgraph API["Stage API (ASP.NET Core 8)"]
        C[Controllers] --> S[Services]
        S --> EF[EF Core DbContext]
        S --> AI[DataChatService]
        H[SignalR hub]
    end
    EF --> PG[(PostgreSQL)]
    AI -->|question + schema| Gemini[Google Gemini]
    AI -->|read-only SQL| PG
    S -.->|optional| SMS[SMS / WhatsApp gateway]
```

One ASP.NET Core project with controllers, services and EF Core. No extra layers: the app serves one business with one database, so a service per feature is enough.

## Tech stack

.NET 8, ASP.NET Core, EF Core 8 + Npgsql, PostgreSQL 16, AutoMapper, FluentValidation, SignalR, Swagger, ClosedXML, Google Gemini API, xUnit, Docker, GitHub Actions.

## Key decisions and trade-offs

- **AI SQL runs in a read-only session.** The assistant used to accept any query that started with `SELECT`, so `SELECT 1; DROP TABLE ...` would have run. Now the query runs on its own connection pool with `READ ONLY` transactions and a 5 second `statement_timeout`, so PostgreSQL itself refuses writes, whatever the model writes.
- **Every endpoint needs a login by default.** The `[Authorize]` attributes had been commented out. A fallback authorization policy now protects everything except login, enums and the ERP webhook (which has its own token).
- **Money values are stored with the invoice.** `PriceTotal` and `PricePaid` are saved on the cart when it becomes an invoice, so later price changes don't rewrite old invoices. Every payment is also written to `AllTransactionsLogs`, which the reports read.
- **Secrets come from environment variables.** `appsettings.json` holds empty keys only; `.env.example` lists what to set.
- **Demo mode** (`Seed:Demo=true`) seeds an empty database, resets it nightly, and blocks password changes, edits of demo users and uploads.

## Quick start

Needs Docker.

```bash
git clone https://github.com/Taco5k/beauty-salon-API.git
cd beauty-salon-API
cp .env.example .env   # set POSTGRES_PASSWORD and JWT_SECRET (64+ characters)
docker compose up --build
```

Swagger opens at http://localhost:6969 and the demo data is seeded on first start.

Without Docker: run PostgreSQL locally, then `dotnet run --project Stage.Core` (the Development settings point to `localhost` with user `postgres`, password `postgres`).

## Tests

```bash
dotnet test
```

Unit tests cover the pricing and payment rules: discounts, cart totals, and how a payment moves an invoice to completed or partially paid.

## What I would improve next

- Wrap the invoice and payment flow in one database transaction with a concurrency token on the cart and wallet, so two cashiers can't pay the same invoice at the same time.
- Integration tests with Testcontainers for booking, invoicing and paying.
- Replace the hand-written `ErrResponse` with ProblemDetails, and add rate limiting on login.
- Move timestamps to `timestamptz` and drop the legacy Npgsql timestamp switch.
