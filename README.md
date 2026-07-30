# BallastTest

A full-stack .NET Aspire + Angular application for managing **Ballast Records** — a simple domain entity representing a numeric value range with an optional contact email.

---

## Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
  - [Backend](#backend)
  - [Frontend](#frontend)
  - [Orchestration](#orchestration)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Domain Model](#domain-model)
- [API Endpoints](#api-endpoints)
- [Getting Started](#getting-started)
- [Testing](#testing)
- [Dark Mode Toggle](#dark-mode-toggle)

---

## Overview

BallastTest is a cloud-native application built with **.NET Aspire** and **Angular**. It demonstrates:

- **Clean Architecture / Domain-Driven Design (DDD)** with clear separation of concerns.
- **CQRS with MediatR** for handling commands and queries.
- **Signal-based state management** in Angular.
- **Angular Material 3** theming with a Cyan & Orange color palette.
- **Dark mode** with user preference persistence.
- **Full CRUD operations** (create, read, update, delete) across the stack.
- **Comprehensive test coverage** on both backend and frontend.

---

## Architecture

### Backend

The backend follows a **Clean Architecture** layered approach:

```
┌─────────────────────────────────────┐
│  BallastTest.ApiService             │  ← Minimal API endpoints (HTTP layer)
│  BallastTest.ServiceDefaults          │  ← Aspire shared defaults
├─────────────────────────────────────┤
│  BallastTest.Contracts               │  ← Shared DTOs / Request-Response records
├─────────────────────────────────────┤
│  BallastTest.Application             │  ← Commands, Queries, DTOs, MediatR handlers
│  BallastTest.Domain                  │  ← Entities, Value Objects, Repository interfaces
│  BallastTest.Infrastructure          │  ← EF Core, SQL Server, Repository implementations
└─────────────────────────────────────┘
```

#### Dependency Rules
- **Domain** has zero external dependencies. It defines entities, value objects, events, and repository contracts.
- **Application** depends only on **Domain**. It contains the business logic orchestration via MediatR commands/queries.
- **Infrastructure** depends on **Domain** and **Application**. It provides concrete implementations (EF Core, SQL Server).
- **ApiService** depends on all other layers and exposes HTTP endpoints.
- **Contracts** is a thin shared library with API DTOs.

#### Key Backend Patterns

| Pattern | Implementation |
|---------|----------------|
| **CQRS** | Separate `Commands` and `Queries` in the Application layer |
| **Mediator** | MediatR `IRequest<T>` / `IRequestHandler<T,R>` |
| **Repository** | `IBallastRecordRepository` abstracted behind Domain; implemented in Infrastructure with EF Core |
| **Result Type** | `Result<T>` and `Result` for explicit success/failure without exceptions |
| **Domain Events** | `AggregateRoot` base class with event collection; published after EF Core `SaveChangesAsync` |
| **Value Objects** | `EmailAddress`, `ValueRange` — immutable, validated on construction |

#### Database Schema

The Aspire AppHost bootstraps a **SQL Server** container with a creation script that:
- Creates the database if it doesn't exist.
- Creates the `BallastRecords` table with identity primary key.
- Enforces domain invariants at the DB level via `CHECK` constraints:
  - `LesserValue <= 0`
  - `UpperValue >= 0`
  - Unique constraint on `ContactEmail`.

### Frontend

The frontend is a **standalone Angular** application using modern patterns:

```
src/app/
├── app.ts                    ← Root shell component (toolbar + router-outlet)
├── app.html
├── app.css
├── app.config.ts             ← Application config (router, HttpClient)
├── app.routes.ts             ← Lazy-loaded routes
├── ballast-list/
│   ├── ballast-list.ts       ← List view component (signals, table, dialog triggers)
│   ├── ballast-list.html
│   ├── ballast-list.css
│   └── ballast-list.spec.ts  ← Integration tests
├── ballast-form/
│   ├── ballast-form.ts       ← Reusable create/edit dialog component
│   ├── ballast-form.html
│   ├── ballast-form.css
│   └── ballast-form.spec.ts  ← Integration tests
├── models/
│   └── ballast-record.ts     ← TypeScript interface matching backend DTO
├── services/
│   ├── ballast.service.ts     ← HTTP service (GET/POST/PUT/DELETE)
│   ├── ballast.service.spec.ts
│   ├── theme.service.ts       ← Dark-mode state + localStorage persistence
│   └── theme.service.spec.ts
```

#### Frontend Patterns

| Pattern | Implementation |
|---------|----------------|
| **Standalone Components** | No NgModules; `imports` array in `@Component` |
| **Signals** | `signal()`, `computed()` for reactive state |
| **Lazy Loading** | `loadComponent` in route definitions |
| **Reactive Forms** | `FormBuilder` with custom validators |
| **Dependency Injection** | `inject()` function instead of constructor injection |
| **Material Dialog** | `MatDialog` for create/edit; browser `confirm()` for delete |

---

## Orchestration

**.NET Aspire** (`BallastTest.AppHost`) orchestrates the entire stack:

1. **SQL Server** container (persistent lifetime) with a custom creation script.
2. **ApiService** project reference to the database, receiving SQL connection details via environment variables.
3. **Angular Frontend** (`BallastFront`) added as an NPM app, referencing the API service. The proxy configuration reads `APISERVICE_HTTPS` from the environment to forward `/api` requests to the backend.

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐
│   Angular (4200)│────▶│   Proxy (/api)   │────▶│  ApiService     │
│   BallastFront  │     │   APISERVICE_HTTPS│    │  (HTTP endpoints)│
└─────────────────┘     └──────────────────┘     └────────┬────────┘
                                                           │
                                                           ▼
                                                  ┌─────────────────┐
                                                  │  SQL Server     │
                                                  │  (container)    │
                                                  └─────────────────┘
```

---

## Technology Stack

| Layer | Technology |
|-------|------------|
| **Runtime** | .NET 10 |
| **Web API** | ASP.NET Core Minimal APIs |
| **Orchestration** | .NET Aspire |
| **Database** | SQL Server (containerized) |
| **ORM** | Entity Framework Core |
| **Mediator** | MediatR |
| **Frontend Framework** | Angular 22 |
| **UI Library** | Angular Material 3 |
| **Styling** | SCSS / CSS Variables (Material system tokens) |
| **Testing (Frontend)** | Vitest + jsdom + Angular TestBed |
| **Testing (Backend)** | xUnit + Moq / CustomWebApplicationFactory |

---

## Project Structure

```
BallastTest/
├── BallastTest.AppHost/              ← Aspire orchestrator
│   └── AppHost.cs
├── BallastTest.ApiService/           ← HTTP API layer
│   └── Endpoints/
│       └── BallastEndpoints.cs
├── BallastTest.Application/          ← Use cases (CQRS)
│   └── Ballast/
│       ├── Commands/
│       │   ├── CreateBallastRecord.cs
│       │   ├── UpdateBallastRecord.cs
│       │   └── DeleteBallastRecord.cs
│       ├── Queries/
│       │   ├── GetBallastRecordById.cs
│       │   └── ListBallastRecords.cs
│       └── Dtos/
│           └── BallastRecordDto.cs
├── BallastTest.Domain/             ← Core business rules
│   └── Ballast/
│       ├── BallastRecord.cs
│       ├── BallastRecordId.cs
│       ├── EmailAddress.cs
│       ├── ValueRange.cs
│       ├── IBallastRecordRepository.cs
│       └── Events/
│           └── BallastRecordCreated.cs
├── BallastTest.Infrastructure/     ← Persistence
│   └── Persistence/
│       ├── AppDbContext.cs
│       ├── Configurations/
│       │   └── BallastRecordConfiguration.cs
│       └── Repositories/
│           └── BallastRecordRepository.cs
├── BallastTest.Contracts/          ← Shared API contracts
│   └── Ballast/
│       ├── BallastRecordResponse.cs
│       └── CreateBallastRecordRequest.cs
├── BallastTest.ServiceDefaults/    ← Aspire service defaults
├── *.Tests/                        ← Unit & integration test projects

BallastFront/                         ← Angular frontend
├── src/
│   ├── app/
│   │   ├── ballast-list/
│   │   ├── ballast-form/
│   │   ├── services/
│   │   ├── models/
│   │   └── app.*
│   ├── test-setup.ts
│   └── material-theme.scss
├── proxy.conf.js
└── vitest.config.ts
```

---

## Domain Model

### BallastRecord (Aggregate Root)

| Property | Type | Rules |
|----------|------|-------|
| `Id` | `BallastRecordId` | Auto-incremented identity |
| `Range` | `ValueRange` | `LesserValue <= 0`, `UpperValue >= 0` |
| `ContactEmail` | `EmailAddress?` | Valid email format or null |
| `RecordedAt` | `DateTimeOffset` | UTC timestamp at creation |

### Value Objects

- **ValueRange**: Validates `lesser <= 0` and `upper >= 0` on construction.
- **EmailAddress**: Wraps a validated email string; can be null on the record.

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/ballast` | List all records |
| `GET` | `/ballast/{id}` | Get record by ID |
| `POST` | `/ballast` | Create new record |
| `PUT` | `/ballast/{id}` | Update existing record |
| `DELETE` | `/ballast/{id}` | Delete existing record |

All responses use `BallastRecordResponse` (or `Result<T>` wrapped internally).

---

## Getting Started

### Prerequisites
- .NET 10 SDK
- Node.js + npm
- Docker (for SQL Server container)

### Run the entire stack

```bash
cd BallastTest/BallastTest.AppHost
dotnet run
```

Aspire will:
1. Start SQL Server in a container.
2. Run database creation scripts.
3. Launch the API service.
4. Start the Angular dev server on `http://localhost:4200`.

The Angular dev proxy forwards `/api/*` to the backend using the `APISERVICE_HTTPS` environment variable injected by Aspire.

### Run frontend standalone (dev mode)

```bash
cd BallastFront
npm install
npm run start
```

### Build frontend for production

```bash
cd BallastFront
npm run build
```

---

## Testing

### Backend

```bash
# Run all backend tests
dotnet test BallastTest/BallastTest.slnx
```

Test projects include:
- `Domain.Tests` — pure domain logic, no dependencies.
- `Application.Tests` — command/query handler logic.
- `Infrastructure.Tests` — repository & EF Core tests.
- `ApiService.Tests` — endpoint-level unit tests.
- `IntegrationTests` — full HTTP pipeline with `CustomWebApplicationFactory`.

### Frontend

```bash
cd BallastFront
npx vitest run
```

| Test File | Tests | Coverage |
|-----------|-------|----------|
| `app.spec.ts` | 1 | App placeholder |
| `theme.service.spec.ts` | 6 | System preference, localStorage, toggle, DOM class |
| `ballast.service.spec.ts` | 6 | GET, POST, PUT, DELETE via mocked HTTP client |
| `ballast-form.spec.ts` | 10 | Create/edit mode, validators, submit, cancel |
| `ballast-list.spec.ts` | 10 | Loading, fetch, empty/error states, dialogs, delete with confirm |

**Total: 33 passing tests.**

Test infrastructure:
- `vitest.config.ts` — Vitest + jsdom environment.
- `src/test-setup.ts` — Angular `TestBed` initialization.

---

## Dark Mode Toggle

The application includes a **theme toggle** in the top toolbar:

- ☀️ / 🌙 icon switches between **light** and **dark** mode.
- Preference is persisted in `localStorage` (`ballast-theme`).
- On first visit, it defaults to the system's `prefers-color-scheme`.
- The `html` element toggles the `.dark-theme` class, which switches the Material 3 `color-scheme` CSS property.

---

## Use of Generative AI

Generative AI (GenAI) tools were used in the **backend** development to accelerate design, implementation, and quality assurance. The following areas benefited from AI assistance:

### Architecture & Design
- **Clean Architecture / DDD scaffolding**: The initial project structure, layer separation (`Domain`, `Application`, `Infrastructure`, `ApiService`), and dependency rules were drafted with GenAI guidance to ensure alignment with .NET Aspire and modern backend patterns.
- **CQRS + MediatR setup**: Command and query handler templates, `IRequest<T>` patterns, and the `Result<T>` monad were generated and refined using AI suggestions.

### Domain Model & Business Logic
- **Entity design**: The `BallastRecord` aggregate root, `ValueRange`, and `EmailAddress` value objects were drafted with GenAI assistance, including validation rules (`LesserValue <= 0`, `UpperValue >= 0`) and immutability patterns.
- **Domain events**: The `AggregateRoot` base class and event collection mechanism (published after `SaveChangesAsync`) were prototyped with AI-generated code, then reviewed and adjusted by developers.

### Persistence & Infrastructure
- **EF Core configuration**: `AppDbContext`, entity configurations (`BallastRecordConfiguration`), and the SQL Server creation script with `CHECK` constraints were generated with GenAI help.
- **Repository pattern**: The `IBallastRecordRepository` interface and its EF Core implementation were scaffolded using AI tools, ensuring proper abstraction between Domain and Infrastructure layers.

### API Layer
- **Minimal API endpoints**: The `BallastEndpoints.cs` route definitions and HTTP method mappings (`GET`, `POST`, `PUT`, `DELETE`) were drafted with GenAI, including `Result<T>` response unwrapping.
- **DTOs / Contracts**: Shared request/response records (`BallastRecordResponse`, `CreateBallastRecordRequest`) were generated to match frontend TypeScript interfaces.

### Testing
- **Test scaffolding**: xUnit test projects, `CustomWebApplicationFactory` setup, and Moq-based mock configurations were generated with AI assistance.
- **Test cases**: Unit and integration test scenarios for command handlers, repository logic, and endpoint behavior were drafted using GenAI, then validated and refined by developers.

> **Note**: All AI-generated backend code was reviewed, tested, and validated by human developers before integration into the codebase.

---

## License

**(c) 2026 Ulises Ruz Puga Under GPL2**

This project is free software; you can redistribute it and/or modify it under the terms of the GNU General Public License version 2 as published by the Free Software Foundation.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.
