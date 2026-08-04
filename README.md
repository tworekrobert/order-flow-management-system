<div align="center">

# OrderFlow

**Order, inventory, payment and warehouse workflow system for an e-commerce fulfilment process.**

A portfolio-oriented **ASP.NET Core 8 / PostgreSQL** project focused on workflow, consistency and authorization rather than isolated CRUD. It combines a layered backend, transactional inventory, an Outbox worker, PostgreSQL integration tests and a bilingual role-aware demo interface.

<br />

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8-6D28D9?style=for-the-badge&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4C1D95?style=for-the-badge&logo=postgresql&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF_Core-8-7C3AED?style=for-the-badge)
![Docker](https://img.shields.io/badge/Docker-Compose-5B21B6?style=for-the-badge&logo=docker&logoColor=white)
![Automated tests](https://img.shields.io/badge/Tests-45_automated-8B5CF6?style=for-the-badge)
![MediatR](https://img.shields.io/badge/MediatR-CQRS-4C1D95?style=for-the-badge)
![Web UI](https://img.shields.io/badge/Web_UI-PL%2FEN-6D28D9?style=for-the-badge)

<br />

<a href="#main-features">Features</a> |
<a href="#screenshots">Screenshots</a> |
<a href="#architecture">Architecture</a> |
<a href="#api-surface">API</a> |
<a href="#running-locally">Running Locally</a> |
<a href="#tests-and-qa">Tests</a> |
<a href="#troubleshooting">Troubleshooting</a>

</div>

---

## Project Snapshot

<table>
  <tr>
    <td><strong>Context</strong><br />Portfolio project for C#/.NET backend and full-stack recruitment processes.</td>
    <td><strong>Backend</strong><br />ASP.NET Core 8 Web API with controllers, Swagger, JWT auth and centralized ProblemDetails error handling.</td>
    <td><strong>Database</strong><br />PostgreSQL 16 with EF Core migrations, constraints, indexes and optimistic concurrency via <code>xmin</code>.</td>
    <td><strong>Demo UI</strong><br />Responsive classic Mac OS-inspired workspace with movable, stackable and collapsible windows, local Jersey 10 font, English/Polish language switch and full order flow.</td>
  </tr>
</table>

## Screenshots

The screenshots below come from the running Docker Compose environment. Business controls use real API data, while desktop controls manage the workspace itself. Decorative charts and fake dashboard metrics are intentionally avoided.

### Desktop-style window management

On desktop, every application window can be moved by its striped title bar. The selected window comes to the front, the square control collapses it to the title bar, and **Arrange windows** restores the initial layout. Dragging is intentionally disabled below the desktop breakpoint so touch scrolling remains predictable.

![Movable OrderFlow windows with one collapsed panel](docs/screenshots/window-management.jpg)

### Warehouse operations

The warehouse workspace filters orders by their real status and exposes only the transition valid for the selected queue.

![Warehouse queue with orders ready to be shipped](docs/screenshots/warehouse-operations.jpg)

<details>
<summary><strong>Customer workflow and persisted status timeline</strong></summary>

![Customer catalog, order history and status timeline](docs/screenshots/customer-workflow.jpg)

</details>

<details>
<summary><strong>Administrator console, reports, stock and audit log</strong></summary>

![Administrator reports, catalogue, stock and audit log](docs/screenshots/admin-console.jpg)

</details>

## Author

- Robert Tworek

---

## What The Project Shows

This repository is designed as a CV-ready backend project: it is intentionally built around workflow, transactions and consistency rules instead of isolated CRUD endpoints.

<table>
  <tr>
    <td width="64"><strong>01</strong></td>
    <td><strong>Clean Architecture-style layering</strong><br />Domain rules are separated from API and Infrastructure details through Domain, Application, Infrastructure, API and Worker projects.</td>
  </tr>
  <tr>
    <td><strong>02</strong></td>
    <td><strong>Order lifecycle modeling</strong><br />The <code>Order</code> aggregate controls allowed status transitions and stores an append-only status history.</td>
  </tr>
  <tr>
    <td><strong>03</strong></td>
    <td><strong>Concurrency-aware inventory</strong><br />Stock reservation is transactional and protected with PostgreSQL optimistic concurrency so the last unit cannot be oversold.</td>
  </tr>
  <tr>
    <td><strong>04</strong></td>
    <td><strong>Reliable background processing</strong><br />Business events are written to an Outbox table in the same transaction and processed by a separate Worker service.</td>
  </tr>
</table>

---

## Main Features

| Area | Implemented Scope |
| --- | --- |
| Authentication | Register, login, BCrypt password hashing, JWT issuing, current-user profile and password change |
| Roles | `Customer`, `WarehouseEmployee`, `Manager`, `Administrator` |
| Products | Public product listing/search/filtering with available stock, product details, admin create/update/deactivate |
| Warehouses | Warehouse list, warehouse stock view and admin warehouse creation |
| Inventory | Available/reserved stock, low-stock threshold, stock adjustment and optimistic concurrency |
| Orders | Create order, list orders, get details, cancel, start processing, ship and complete |
| Order lifecycle | `Draft` → `PendingPayment` → `Paid` → `Processing` → `Shipped` → `Completed`, with cancel/refund paths |
| Payments | Create payment, succeed/fail/refund payment, ownership checks and idempotent state handling |
| Shipments | Tracking number generation and shipment status update |
| Reports | Orders by status, sales summary, top products, low-stock view and average fulfilment time |
| Outbox | Durable business events persisted in the same transaction as the related state change |
| Worker | Background polling, idempotent processed marking, retry accounting and dead-letter marking after five failures |
| Audit | Filterable administrative audit log for authentication and business operations |
| Errors | Central middleware returning HTTP ProblemDetails for validation, business rules, stock and concurrency failures; unexpected faults remain `500` |
| Database | EF Core mappings, real migration, indexes, check constraints and demo seed data |
| Tests | 21 domain unit tests, 13 integration tests with disposable Testcontainers PostgreSQL and 11 dependency-free frontend behavior tests |
| Web UI | Custom classic Mac OS-inspired frontend with movable/stackable/collapsible windows, layout reset, demo accounts, product catalog, cart, payment simulation, synchronized history/timeline, warehouse queue, reports, session-expiry recovery, local self-hosted Jersey 10 font with Polish glyph support and PL/EN switch |
| DevOps | Docker Compose, healthchecks, one-command macOS/Windows launchers and GitHub Actions workflow |

---

## Technologies

<table>
  <tr>
    <td><strong>Backend</strong></td>
    <td>ASP.NET Core 8, C#, controllers, Swagger / OpenAPI, Serilog</td>
  </tr>
  <tr>
    <td><strong>Application Layer</strong></td>
    <td>MediatR command handlers, FluentValidation pipeline, DTO contracts</td>
  </tr>
  <tr>
    <td><strong>Domain Layer</strong></td>
    <td>Entities, aggregates, value objects, enums and domain exceptions</td>
  </tr>
  <tr>
    <td><strong>Infrastructure</strong></td>
    <td>Entity Framework Core 8, Npgsql, JWT bearer auth, BCrypt password hashing</td>
  </tr>
  <tr>
    <td><strong>Database</strong></td>
    <td>PostgreSQL 16, migrations, constraints, indexes and <code>xmin</code> concurrency tokens</td>
  </tr>
  <tr>
    <td><strong>Background Processing</strong></td>
    <td>.NET Worker Service processing Outbox messages</td>
  </tr>
  <tr>
    <td><strong>Web UI</strong></td>
    <td>Static HTML/CSS/JavaScript served by Nginx, no npm install required, Pointer Events window manager, custom Mac OS 8/9 Platinum-inspired style, local Jersey 10 font with Latin Extended glyphs, English/Polish language toggle</td>
  </tr>
  <tr>
    <td><strong>Testing</strong></td>
    <td>xUnit, FluentAssertions, Microsoft.AspNetCore.Mvc.Testing, Testcontainers for PostgreSQL and Node.js built-in test runner</td>
  </tr>
  <tr>
    <td><strong>Tooling</strong></td>
    <td>Docker Compose, EF Core migrations, GitHub Actions</td>
  </tr>
</table>

---

## Window Interaction Design

The desktop behavior is implemented as a small framework-free module rather than a visual-only effect:

- dragging starts only with the primary pointer on the striped title bar, never on the collapse button;
- Pointer Capture keeps movement continuous when the cursor leaves the title bar during a drag ([MDN reference](https://developer.mozilla.org/en-US/docs/Web/API/Element/setPointerCapture));
- the window is clamped so its title bar cannot leave the workspace;
- clicking any window promotes it to the highest application layer, while the sticky product bar remains above the workspace;
- z-index values are reordered within a fixed range instead of increasing forever;
- collapse controls are native buttons with `aria-expanded`, `aria-controls` and localized accessible names, following the semantics of the [WAI-ARIA disclosure pattern](https://www.w3.org/WAI/ARIA/apg/patterns/disclosure/);
- CSS transforms preserve the original grid flow, and dragging is disabled at `900 px` and below to keep touch navigation and responsive stacking straightforward;
- **Arrange windows** cancels an active drag, restores all positions and expands every panel.

The geometry calculations live in `window-manager-core.js`, separate from DOM event wiring, so boundary behavior can be tested without a browser or npm dependencies.

---

## Architecture

```mermaid
flowchart LR
    Client["Swagger / HTTP client"] --> API["OrderFlow.Api"]
    Web["OrderFlow.Web demo UI"] --> API
    API --> Auth["JWT auth + role policies"]
    API --> Middleware["ProblemDetails middleware"]
    API --> MediatR["MediatR command handlers"]
    MediatR --> Domain["OrderFlow.Domain"]
    MediatR --> EF["OrderFlow.Infrastructure / EF Core"]
    EF --> DB[("PostgreSQL")]
    MediatR --> Outbox["Outbox messages"]
    Worker["OrderFlow.Worker"] --> DB
    Worker --> Outbox
```

| Project | Responsibility |
| --- | --- |
| `src/OrderFlow.Domain` | Business entities, value objects, enums, domain exceptions and lifecycle rules |
| `src/OrderFlow.Application` | Commands, handlers, validation behavior, DTOs and persistence abstractions |
| `src/OrderFlow.Infrastructure` | EF Core DbContext, entity mappings, migrations, seed data, JWT and current-user services |
| `src/OrderFlow.Api` | Controllers, Swagger, CORS, rate limiting, auth policies and exception middleware |
| `src/OrderFlow.Worker` | Background service for Outbox polling and message processing |
| `src/OrderFlow.Web` | Lightweight bilingual web UI for demonstrating the backend flow |
| `tests/OrderFlow.UnitTests` | Fast domain tests |
| `tests/OrderFlow.IntegrationTests` | API tests against real disposable PostgreSQL containers |
| `tests/OrderFlow.WebTests` | Dependency-free tests for window geometry, z-order, role guards and order-history reconciliation |

### Order Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> PendingPayment
    PendingPayment --> Paid
    PendingPayment --> Cancelled
    Paid --> Processing
    Paid --> Refunded
    Processing --> Shipped
    Processing --> Cancelled
    Shipped --> Completed
    Completed --> [*]
    Cancelled --> [*]
    Refunded --> [*]
```

All order status changes go through the `Order` aggregate. This prevents accidental flows such as shipping an unpaid order, completing an unshipped order or skipping the warehouse processing step.

### Stock Reservation Flow

```mermaid
flowchart TD
    Request["POST /api/orders"] --> Customer["Resolve current customer from JWT"]
    Customer --> Product["Load active products and prices"]
    Product --> Stock["Find stock item with enough available quantity"]
    Stock --> Reserve["Reserve stock inside DB transaction"]
    Reserve --> Order["Create order + order items"]
    Order --> Outbox["Write OrderCreated outbox message"]
    Outbox --> Commit["Commit transaction"]
    Commit --> Worker["Worker processes outbox later"]
```

The critical path is intentionally tested with two parallel requests racing for the last item in stock. One request receives `201 Created`, the other receives `409 Conflict`, and stock never becomes negative.

---

## Data Model Overview

| Entity | Purpose |
| --- | --- |
| `User` | Login identity, password hash, role and active flag |
| `Customer` | Customer profile linked to a user account |
| `Product` | Sellable product with SKU, category, description, price and active flag |
| `Warehouse` | Warehouse/location that stores inventory |
| `StockItem` | Product quantity available/reserved in a warehouse |
| `Order` | Aggregate root controlling lifecycle and status history |
| `OrderItem` | Product line with quantity and frozen unit price |
| `OrderStatusHistory` | Append-only transition history for each order |
| `Payment` | Payment amount, status, provider reference and confirmation timestamp |
| `Shipment` | Shipment/tracking information |
| `OutboxMessage` | Durable business event waiting for background processing |
| `AuditLog` | Filterable record of actor, action, entity, timestamp and optional details |

### Entity relationships

```mermaid
erDiagram
    USER ||--o| CUSTOMER : owns
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--|{ ORDER_ITEM : contains
    ORDER ||--o{ ORDER_STATUS_HISTORY : records
    ORDER ||--o| PAYMENT : has
    ORDER ||--o| SHIPMENT : has
    PRODUCT ||--o{ ORDER_ITEM : referenced_by
    PRODUCT ||--o{ STOCK_ITEM : stocked_as
    WAREHOUSE ||--o{ STOCK_ITEM : contains
    STOCK_ITEM ||--o{ ORDER_ITEM : reserves_from
```

---

## API Surface

The demo UI and Swagger are available after startup at:

```text
http://localhost:5173
http://localhost:8080/swagger
```

The Docker setup also allows the UI to be opened through `http://127.0.0.1:5173`, which is useful when a browser or tool prefers the loopback IP over `localhost`.

| Module | Endpoint | Access |
| --- | --- | --- |
| Health | `GET /health/live` | Public |
| Health | `GET /health/ready` | Public |
| Auth | `POST /api/auth/register` | Public |
| Auth | `POST /api/auth/login` | Public |
| Users | `GET /api/users/me` | Authenticated |
| Users | `PATCH /api/users/me/password` | Authenticated |
| Users | `GET /api/users` | Administrator |
| Users | `PATCH /api/users/{id}/role` | Administrator |
| Users | `PATCH /api/users/{id}/deactivate` | Administrator |
| Products | `GET /api/products?page=1&pageSize=20&search=&category=&sortBy=name&sortDirection=asc` | Public |
| Products | `GET /api/products/{id}` | Public |
| Products | `POST /api/products` | Administrator |
| Products | `PUT /api/products/{id}` | Administrator |
| Products | `DELETE /api/products/{id}` | Administrator |
| Warehouses | `GET /api/warehouses` | WarehouseEmployee / Administrator |
| Warehouses | `POST /api/warehouses` | Administrator |
| Warehouses | `GET /api/warehouses/{id}/stock` | WarehouseEmployee / Administrator |
| Stock | `GET /api/stock-items/{id}` | WarehouseEmployee / Administrator |
| Stock | `POST /api/stock-items` | WarehouseEmployee / Administrator |
| Stock | `PATCH /api/stock-items/{id}` | WarehouseEmployee / Administrator |
| Stock | `GET /api/stock-items/low-stock` | Manager / Administrator |
| Orders | `POST /api/orders` | Customer |
| Orders | `GET /api/orders` | Customer sees own orders; staff can filter |
| Orders | `GET /api/orders/{id}` | Owner or staff |
| Orders | `POST /api/orders/{id}/cancel` | Owner / WarehouseEmployee / Administrator |
| Orders | `POST /api/orders/{id}/processing` | WarehouseEmployee / Administrator |
| Orders | `POST /api/orders/{id}/ship` | WarehouseEmployee / Administrator |
| Orders | `POST /api/orders/{id}/complete` | WarehouseEmployee / Administrator |
| Payments | `POST /api/orders/{orderId}/payments` | Customer who owns the order |
| Payments | `GET /api/payments/{paymentId}` | Order owner or staff |
| Payments | `POST /api/payments/{paymentId}/succeed` | Customer who owns the order |
| Payments | `POST /api/payments/{paymentId}/fail` | Customer who owns the order |
| Payments | `POST /api/payments/{paymentId}/refund` | Manager / Administrator |
| Shipments | `GET /api/shipments/{shipmentId}` | Order owner or staff |
| Reports | `GET /api/reports/orders-by-status` | Manager / Administrator |
| Reports | `GET /api/reports/sales` | Manager / Administrator |
| Reports | `GET /api/reports/top-products` | Manager / Administrator |
| Reports | `GET /api/reports/average-fulfilment-time` | Manager / Administrator |
| Audit | `GET /api/audit-logs?page=1&pageSize=50&action=&entityType=&fromUtc=&toUtc=` | Administrator |

---

## Running Locally

### Prerequisites

- Docker Desktop installed and running;
- Git or a downloaded project folder;
- optional: .NET 8 SDK if you want to run backend tests directly on the host;
- optional: Node.js 20+ for the dependency-free frontend tests (not required to run the application).

If your terminal prints:

```text
zsh: command not found: docker
```

install Docker Desktop from [docker.com/products/docker-desktop](https://www.docker.com/products/docker-desktop/), open Docker Desktop once, wait until it says the engine is running, and reopen the terminal.

### One-command startup on macOS / Linux

From the project directory:

```bash
cd ~/Downloads/OrderFlow
chmod +x run.sh run.command
./run.sh
```

The launcher resolves the project directory itself, so it also works when invoked through an absolute path from another working directory.

On macOS you can also double-click:

```text
run.command
```

### One-command startup on Windows

From PowerShell:

```powershell
cd $env:USERPROFILE\Downloads\OrderFlow
.\run.ps1
```

Or double-click:

```text
run.bat
```

The script will:

- check Docker and Docker Compose;
- create `.env` from `.env.example` if it does not exist;
- build and start PostgreSQL, API, Worker and Web UI;
- print Web UI, Swagger URL and demo accounts.

`.env.example` contains local demo values, including `JWT_SECRET`. Keep them for portfolio/local review, but replace `JWT_SECRET` before using the project outside local development.

For a comfortable local review, Compose sets the demo JWT lifetime to eight hours through `JWT_EXPIRY_MINUTES=480`. The production-oriented application default remains shorter and the UI handles an expired token by clearing the invalid session, keeping the public history window available and returning focus to the access panel.

### Manual startup

```bash
cd ~/Downloads/OrderFlow
cp .env.example .env
docker compose up --build -d
```

Then open:

```text
http://localhost:5173
http://localhost:8080/swagger
```

Useful commands:

```bash
docker compose ps
docker compose logs -f api
docker compose logs -f worker
docker compose down
```

The API container applies EF Core migrations and seeds demo data automatically when running through Docker Compose:

```yaml
Database__ApplyMigrations: "true"
Database__SeedDemoData: "true"
```

---

## Demo Accounts

All seeded accounts use the same demo password:

```text
Pass123!
```

| Email | Role | Typical Use |
| --- | --- | --- |
| `customer@orderflow.local` | `Customer` | Create orders, pay for orders, view own order history |
| `warehouse@orderflow.local` | `WarehouseEmployee` | Start processing, ship and complete orders, inspect warehouse stock |
| `manager@orderflow.local` | `Manager` | View reports and refund payments |
| `admin@orderflow.local` | `Administrator` | Manage products, warehouses, users and privileged operations |

---

## Demo Flow

The easiest way to review the project is the Web UI:

1. Open `http://localhost:5173`.
2. On desktop, drag a window by the striped part of its title bar. Click the square control to collapse/expand it, or use **Arrange windows** to reset the workspace.
3. Switch between English and Polish with the `PL` / `EN` button in the access panel.
4. Click the Customer demo account.
5. Load products, add one to the cart and create an order.
6. Click "Simulate payment".
   The current-order card, history list and an already opened timeline update together; the payment action is then disabled.
7. Click the Warehouse demo account.
8. Load the `Paid` queue and start processing the order.
9. Select the `Processing` queue to ship it, then the `Shipped` queue to complete it.
10. Log in as Manager or Admin and load reports.

Swagger is also available for technical review:

1. Open `http://localhost:8080/swagger`.
2. Use `POST /api/auth/login` with `customer@orderflow.local` / `Pass123!`.
3. Copy the returned `token`.
4. Click `Authorize` in Swagger and paste the token value only. Swagger adds the `Bearer` prefix automatically:

```text
<token>
```

Then test the customer flow:

1. `GET /api/products`
2. `POST /api/orders`
3. `POST /api/orders/{orderId}/payments`
4. `POST /api/payments/{paymentId}/succeed`

After payment, log in as `warehouse@orderflow.local` and process the order:

1. `POST /api/orders/{orderId}/processing`
2. `POST /api/orders/{orderId}/ship`
3. `POST /api/orders/{orderId}/complete`
4. `GET /api/orders/{orderId}`

Expected final status:

```text
Completed
```

Expected history:

```text
PendingPayment -> Paid -> Processing -> Shipped -> Completed
```

Example create-order body:

```json
{
  "items": [
    {
      "productId": "paste-product-id-from-get-products",
      "quantity": 1
    }
  ]
}
```

Example create-payment body:

```json
{
  "providerReference": "demo-payment-001"
}
```

---

## Tests And QA

The project contains:

- 21 unit tests for money, order transitions, stock invariants and payment idempotency;
- 13 integration tests using `WebApplicationFactory` and real PostgreSQL through Testcontainers;
- 11 dependency-free frontend tests for drag deltas, clamping, translation bounds, z-order promotion, localized disclosure labels, payment guards and order-history reconciliation;
- a complete customer-to-warehouse happy path;
- a regression check proving that a successful payment is visible in both the order list and persisted status timeline before warehouse processing;
- two parallel orders racing for the last unit in stock;
- transaction rollback when one line of a multi-line order has insufficient stock;
- exact warehouse reservation release on cancellation, failed payment and refund;
- customer ownership and role authorization boundaries;
- registration/profile creation and warehouse read-model regression coverage;
- atomic administrator product and initial-stock creation;
- Outbox processed-once, retry and dead-letter behavior.

Run tests locally with .NET 8 SDK and Docker running:

```bash
dotnet test
node --test tests/OrderFlow.WebTests/*.test.js
```

Important: integration tests require Docker because Testcontainers starts a disposable PostgreSQL container.

Verified locally:

```text
Release build:      passed, 0 warnings / 0 errors
Unit tests:         21 passed
Integration tests:  13 passed against PostgreSQL/Testcontainers
Dependency audit:   no known vulnerable direct or transitive NuGet packages
Compose validation: passed
Compose build:      PostgreSQL, API, Worker and Web UI started successfully
Web UI smoke:       customer, warehouse, manager and administrator flows passed
Responsive check:   390 px viewport without horizontal overflow
Window interaction: drag, active z-order, collapse/expand and layout reset passed
Browser console:    0 errors after desktop and mobile interaction tests
```

If your machine only has a newer .NET SDK installed, the Docker application still runs normally because Compose uses .NET 8 images. For host-side `dotnet test`, install the .NET 8 SDK or run the checks through Docker/CI.

Unit tests through Docker:

```bash
docker run --rm -v "$PWD:/src" -w /src mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet test tests/OrderFlow.UnitTests/OrderFlow.UnitTests.csproj -c Release
```

On Docker Desktop for macOS, if you run Testcontainers from inside a .NET SDK container, you may need Docker Desktop-specific environment variables:

```bash
docker run --rm \
  -v /var/run/docker.sock:/var/run/docker.sock \
  -v "$PWD:/src" \
  -w /src \
  -e TESTCONTAINERS_RYUK_DISABLED=true \
  -e TESTCONTAINERS_HOST_OVERRIDE=host.docker.internal \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet test tests/OrderFlow.IntegrationTests/OrderFlow.IntegrationTests.csproj -c Release
```

---

## Project Structure

```text
OrderFlow/
|-- src/
|   |-- OrderFlow.Domain/          # entities, value objects, enums, domain exceptions
|   |-- OrderFlow.Application/     # commands, handlers, DTOs, validation, abstractions
|   |-- OrderFlow.Infrastructure/  # EF Core, migrations, seed data, auth services
|   |-- OrderFlow.Api/             # controllers, Swagger, middleware, startup
|   |-- OrderFlow.Worker/          # outbox background worker
|   |-- OrderFlow.Web/             # static PL/EN demo UI served by Nginx
|-- tests/
|   |-- OrderFlow.UnitTests/       # fast domain tests
|   |-- OrderFlow.IntegrationTests/# API + PostgreSQL integration tests
|   |-- OrderFlow.WebTests/        # dependency-free window and UI state tests
|-- docs/screenshots/              # screenshots captured from the running stack
|-- docker-compose.yml
|-- Directory.Packages.props       # central NuGet package versions
|-- run.sh
|-- run.command
|-- run.ps1
|-- run.bat
|-- .env.example
|-- global.json
|-- .github/workflows/ci.yml
|-- OrderFlow.sln
```

---

## Database And Consistency Notes

The database schema is managed through EF Core migrations under:

```text
src/OrderFlow.Infrastructure/Persistence/Migrations
```

Important consistency mechanisms:

- `StockItem` and `Order` use PostgreSQL `xmin` optimistic concurrency;
- `OrderItem` stores the exact `StockItemId` used for reservation, so cancellation and shipping release/fulfil the correct warehouse stock;
- stock reservation, order creation and outbox message creation happen in one transaction;
- payment success updates both payment and order state transactionally;
- order status history is append-only from the domain model perspective;
- check constraints protect non-negative prices and stock quantities;
- unique indexes protect product SKU, user email and payment provider reference.

---

## Security And API Quality

- the JWT signing secret is supplied through configuration and is not committed in `.env`;
- passwords are hashed with BCrypt and never returned by the API;
- role policies separate customer, warehouse, reporting and administration operations;
- customer ownership checks prevent reading or mutating another customer's order or payment;
- login and registration endpoints use per-IP fixed-window rate limiting;
- CORS accepts only configured frontend origins;
- FluentValidation and ASP.NET model validation reject malformed requests before business logic runs;
- domain and business-rule failures are translated to consistent ProblemDetails responses;
- unexpected programming errors stay `500 Internal Server Error` instead of being disguised as business conflicts;
- every response carries an `X-Correlation-ID`, reused when the caller supplies a valid value;
- privileged and workflow-changing operations write actor-aware audit entries.

---

## Engineering Decisions And Trade-offs

| Decision | Reason |
| --- | --- |
| Domain aggregate owns status transitions | Illegal order flows cannot be introduced accidentally by controllers or UI code. |
| PostgreSQL `xmin` is the concurrency token | The demo uses the same database behavior in development and integration tests, including the last-unit race. |
| Order items retain `StockItemId` and unit price | Cancellation/refund returns stock to the exact warehouse row, while historic totals remain stable after price changes. |
| Product and initial stock share one API write | The administrator form cannot leave a half-created catalogue entry if stock validation fails. |
| Outbox rows share the business transaction | A committed business change cannot lose its corresponding background message. |
| Static HTML/CSS/JavaScript frontend | The repository starts without Node/npm while still demonstrating every required role and workflow. |
| In-flow windows moved with bounded CSS transforms | Desktop windows can overlap like an OS while their original grid positions still provide a stable reset and responsive fallback. |
| Pointer drag only above `900 px` | Mouse interaction stays expressive on desktop without compromising touch scrolling or the single-column mobile layout. |
| Native disclosure buttons for collapse | Keyboard behavior and assistive-technology state are provided without recreating button semantics in custom JavaScript. |
| Local Jersey 10 font files | The interface has a distinct classic-system identity, works offline and includes Latin Extended glyphs for Polish text. |
| Public history window with guarded data loading | Signing out or expiring a JWT never removes the window from the workspace; protected data is cleared and the user receives a clear sign-in prompt. |
| Reconciled order references | Payment and warehouse transitions refresh the order list, current-order card and any open timeline from the same backend state. |
| Central package version management | All projects consume one reviewed set of NuGet versions. |

The difficult parts of the implementation are covered by regression tests: concurrent stock reservation, rollback of partially prepared orders, idempotent refunds, ownership boundaries and Outbox retries/dead-lettering.

### Deliberate project boundaries

- payment processing is simulated; there is no external gateway or webhook verification;
- the default Outbox dispatcher logs delivered events and is an extension point for email, invoices or messaging;
- the polling worker is designed for one local worker instance; a multi-replica deployment would need row leasing or distributed locking;
- seeded credentials and `.env.example` values are for local review only;
- the web UI is a demonstrator for backend capabilities, not a production storefront.

---

## Troubleshooting

### `zsh: command not found: docker`

Docker Desktop is missing or not running. Install Docker Desktop, start it, wait until the Docker engine is ready and reopen the terminal.

### `zsh: no matches found: 8.*`

This happens when zsh expands `8.*` as a file glob. You do not need EF CLI for normal Docker startup. Use:

```bash
./run.sh
```

If you install EF tools manually, quote the version:

```bash
dotnet tool install --global dotnet-ef --version "8.*"
```

### PowerShell blocks `run.ps1`

Use the included `run.bat`, or run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\run.ps1
```

### Port `8080` or `5432` is already in use

Another service is using the API or PostgreSQL port. Stop it or change the port mapping in `docker-compose.yml`.

### Reset local database

This removes the local Docker database volume and all local OrderFlow data:

```bash
docker compose down -v
docker compose up --build -d
```

Use it only when you intentionally want a fresh seeded database.

---

## Portfolio Description

### English

OrderFlow is a modular ASP.NET Core 8 order-fulfilment system with PostgreSQL, transactional inventory reservation, optimistic concurrency, role-based JWT authorization, payment and shipment workflows, audit logging and an Outbox worker. The project includes a bilingual role-aware UI, Docker Compose launchers and 45 automated tests (34 backend and 11 frontend), including real PostgreSQL concurrency, rollback and UI state-reconciliation scenarios.

Suggested CV bullet:

> Built a Dockerized ASP.NET Core 8 order-management system with PostgreSQL, Clean Architecture-style boundaries, concurrency-safe stock reservation, JWT/RBAC, an Outbox worker and 45 automated backend/frontend tests.

### Polski

OrderFlow to modułowy system obsługi zamówień w ASP.NET Core 8 i PostgreSQL, obejmujący transakcyjną rezerwację magazynową, optimistic concurrency, autoryzację JWT opartą na rolach, płatności, wysyłkę, audyt i wzorzec Outbox. Projekt zawiera dwujęzyczny interfejs zależny od roli, uruchamianie przez Docker Compose oraz 45 testów automatycznych (34 backendu i 11 frontendu), w tym testy współbieżności, rollbacku i synchronizacji stanu UI.

Proponowany punkt do CV:

> Zaprojektowałem i wdrożyłem konteneryzowany system zarządzania zamówieniami w ASP.NET Core 8 z PostgreSQL, podziałem warstwowym, bezpieczną współbieżnie rezerwacją stanów, JWT/RBAC, workerem Outbox i 45 testami backendu oraz frontendu.

---

## Roadmap

Potential next improvements:

- real payment-provider adapter with webhook signature verification;
- multi-instance Outbox claiming with `FOR UPDATE SKIP LOCKED` or an explicit lease;
- refresh-token rotation and account-recovery flow;
- OpenTelemetry traces, metrics and structured dashboards;
- downloadable CSV reports and date-range UI controls;
- contract tests generated from OpenAPI.
