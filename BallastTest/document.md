# BallastTest DDD Implementation Plan

> **Date:** 2026-07-30  
> **Skill:** Domain-Driven Design (DDD) — dotnet-claude-kit  
> **Target Solution:** `C:\source\Cl.BallTest\BallastTest\BallastTest.slnx`

---

## 1. Executive Summary

This plan refactors the `BallastTest` .NET Aspire solution from a flat, SQL-driven structure into a **Domain-Driven Design (DDD)** architecture. The current `PLAYGROUND` table will be modeled as a proper aggregate with value objects, domain events, and invariant enforcement. The result will be a **clean, layered architecture** that separates domain concerns from infrastructure and presentation.

### Goals
- Replace primitive obsession with **value objects** (e.g., `EmailAddress`, `ValueRange`).
- Encapsulate business rules inside an **aggregate root** (e.g., `BallastRecord`).
- Decouple side effects via **domain events**.
- Introduce **strongly-typed IDs** to prevent GUID/integer mixing bugs.
- Follow **one repository per aggregate root**.
- Keep the Aspire orchestrator (`AppHost`) and service defaults untouched.

---

## 2. Current State Analysis

### 2.1 Existing Projects

| Project | Type | Purpose |
|---------|------|---------|
| `BallastTest.AppHost` | Aspire Orchestrator | Provisions SQL Server, runs DB creation scripts, wires `ApiService` |
| `BallastTest.ApiService` | ASP.NET Core Web API | Currently exposes `/weatherforecast`; will become the **Presentation / API** layer |
| `BallastTest.ServiceDefaults` | Class Library | Aspire shared defaults (OpenTelemetry, health checks, resilience) |

### 2.2 Existing Database Schema (`PLAYGROUND`)

```sql
CREATE TABLE PLAYGROUND (
    ID INT PRIMARY KEY IDENTITY (1,1),
    LESSER_VALUE INT NOT NULL,      -- CHECK (LESSER_VALUE >= 0)
    UPPER_VALUE INT NOT NULL,      -- CHECK (UPPER_VALUE <= 0)
    EMAIL_ADDRESSS NVARCHAR(200),  -- UNIQUE
    DATE_RECORDED DATETIME NOT NULL -- DEFAULT GETDATE()
);
```

**Observations:**
- `LESSER_VALUE >= 0` and `UPPER_VALUE <= 0` implies `lesser >= upper` always.
- `EMAIL_ADDRESSS` has a unique constraint — a natural value object.
- Table name `PLAYGROUND` is a placeholder; we will rename the domain concept to `BallastRecord`.

### 2.3 Problems with Current Design

| Problem | DDD Fix |
|---------|---------|
| Table directly manipulated by SQL scripts | Aggregate root with encapsulated behavior |
| Primitive `int` for IDs | Strongly-typed `BallastRecordId` |
| Raw `string` for email | `EmailAddress` value object with validation |
| Business rules in `CHECK` constraints | Domain invariants enforced in the aggregate |
| No events / side-effect coupling | `BallastRecorded` domain event + Mediator dispatch |

---

## 3. Proposed Architecture

We will add **four new class-library projects** to the solution and rewire `ApiService` as the thin API layer.

```
BallastTest.slnx
├── BallastTest.AppHost              (unchanged)
├── BallastTest.ServiceDefaults      (unchanged)
├── BallastTest.ApiService           (thinned — only controllers/endpoints)
├── BallastTest.Domain               (NEW — entities, value objects, events, interfaces)
├── BallastTest.Application          (NEW — use cases, commands, queries, DTOs)
├── BallastTest.Infrastructure       (NEW — EF Core, repositories, DbContext)
└── BallastTest.Contracts            (NEW — shared request/response models)
```

### 3.1 Layer Responsibilities

| Layer | References | Responsibility |
|-------|-----------|----------------|
| **Domain** | None | Entities, value objects, domain events, repository interfaces, domain services. No external dependencies. |
| **Application** | Domain | Use cases (CQRS commands & queries), DTOs, validation, mapping. Orchestrates domain objects. |
| **Infrastructure** | Domain, Application | EF Core `DbContext`, repository implementations, DB migrations, Mediator dispatch, external services. |
| **Contracts** | None | API request/response records, shared constants. No logic. |
| **ApiService** | Contracts, Application, Infrastructure | Minimal API endpoints, dependency registration, middleware. Thin controller layer. |

### 3.2 Dependency Direction

```
ApiService  →  Application  →  Domain
     ↑            ↑
     └──── Infrastructure ──┘
```

> **Key rule:** Domain has zero external package references. Infrastructure depends on Application and Domain.

---

## 4. Domain Modeling

### 4.1 Ubiquitous Language

| Term | Meaning |
|------|---------|
| **Ballast Record** | A single entry in the system capturing a value range and contact email. |
| **Value Range** | The pair of lesser and upper bounds. Lesser is always ≥ 0; upper is always ≤ 0. |
| **Recorded At** | The timestamp when the ballast record was created. |
| **Email Address** | A validated, unique contact address associated with the record. |

### 4.2 Aggregate Design

**Aggregate Root:** `BallastRecord`
- **ID:** `BallastRecordId` (strongly-typed GUID, not `int` — we migrate away from `IDENTITY`)
- **Value Range:** `ValueRange` (value object)
- **Email Address:** `EmailAddress` (value object, optional/nullable)
- **Recorded At:** `DateTimeOffset` (value object / primitive with semantic meaning)

**Why GUID over IDENTITY?**
- `Guid.CreateVersion7()` is sortable, index-friendly, and lets us generate IDs in code before persistence.
- Strongly-typed IDs prevent mixing up foreign keys.
- Aligns with the DDD skill recommendation.

> **Note:** The existing `PLAYGROUND` table uses `INT IDENTITY`. We will create a **new EF Core migration** with a `UNIQUEIDENTIFIER` primary key. The old table can be deprecated or dropped in a follow-up migration.

### 4.3 Value Objects

#### `EmailAddress`
```csharp
public sealed record EmailAddress
{
    public string Value { get; }

    public EmailAddress(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (!value.Contains('@'))
            throw new ArgumentException("Invalid email address.", nameof(value));
        Value = value.ToLowerInvariant();
    }
}
```

#### `ValueRange`
```csharp
public sealed record ValueRange
{
    public int LesserValue { get; }   // >= 0
    public int UpperValue { get; }   // <= 0

    public ValueRange(int lesserValue, int upperValue)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(lesserValue);
        if (upperValue > 0)
            throw new ArgumentOutOfRangeException(nameof(upperValue), "Upper value must be zero or negative.");

        LesserValue = lesserValue;
        UpperValue = upperValue;
    }
}
```

#### `BallastRecordId` (Strongly-Typed ID)
```csharp
public readonly record struct BallastRecordId(Guid Value)
{
    public static BallastRecordId New() => new(Guid.CreateVersion7());
    public override string ToString() => Value.ToString();
}
```

### 4.4 Domain Events

| Event | Raised When | Consumers |
|-------|-------------|-----------|
| `BallastRecordCreated` | A new `BallastRecord` is instantiated | Logging handler, read-model updater, email notifier |

```csharp
public sealed record BallastRecordCreated(
    BallastRecordId RecordId,
    EmailAddress? EmailAddress,
    DateTimeOffset RecordedAt
) : IDomainEvent
{
    public DateTimeOffset OccurredAt => RecordedAt;
}
```

### 4.5 Aggregate Root Implementation

```csharp
public sealed class BallastRecord : AggregateRoot
{
    private BallastRecord() { } // EF Core

    public BallastRecordId Id { get; private set; }
    public ValueRange Range { get; private set; } = null!;
    public EmailAddress? ContactEmail { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }

    public static BallastRecord Create(
        ValueRange range,
        EmailAddress? contactEmail,
        DateTimeOffset now)
    {
        var record = new BallastRecord
        {
            Id = BallastRecordId.New(),
            Range = range,
            ContactEmail = contactEmail,
            RecordedAt = now
        };

        record.RaiseDomainEvent(new BallastRecordCreated(record.Id, contactEmail, now));
        return record;
    }
}
```

> **No public setters.** The only way to create a `BallastRecord` is via the static `Create` factory, which enforces invariants and raises the domain event.

---

## 5. Implementation Steps (Phase-by-Phase)

### Phase 1 — Foundation (New Projects & Packages)

| # | Step | Projects | Notes |
|---|------|----------|-------|
| 1.1 | Create `BallastTest.Domain` class library | New | No external NuGet refs except `Microsoft.Extensions.DependencyInjection.Abstractions` (for `IServiceCollection` if needed). |
| 1.2 | Create `BallastTest.Application` class library | New | References `Domain`. Add `Microsoft.EntityFrameworkCore.Abstractions` (for `CancellationToken` patterns), `FluentValidation`, `AutoMapper` (optional). |
| 1.3 | Create `BallastTest.Infrastructure` class library | New | References `Domain` + `Application`. Add `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`, `Mediator` (or `MediatR` if already used). |
| 1.4 | Create `BallastTest.Contracts` class library | New | No references. Pure request/response records. |
| 1.5 | Add projects to `BallastTest.slnx` | Solution | Update `.slnx` file. |
| 1.6 | Wire `ApiService` → `Application`, `Infrastructure`, `Contracts` | ApiService | Update `.csproj`. |

### Phase 2 — Domain Layer

| # | Step | Files |
|---|------|-------|
| 2.1 | Add `AggregateRoot` base class | `Domain/Common/AggregateRoot.cs` |
| 2.2 | Add `IDomainEvent` interface | `Domain/Common/IDomainEvent.cs` |
| 2.3 | Add `Result` / `Result<T>` pattern (or use FluentResults) | `Domain/Common/Result.cs` |
| 2.4 | Add `BallastRecordId` | `Domain/Ballast/BallastRecordId.cs` |
| 2.5 | Add `EmailAddress` value object | `Domain/Ballast/EmailAddress.cs` |
| 2.6 | Add `ValueRange` value object | `Domain/Ballast/ValueRange.cs` |
| 2.7 | Add `BallastRecordCreated` domain event | `Domain/Ballast/Events/BallastRecordCreated.cs` |
| 2.8 | Add `BallastRecord` aggregate root | `Domain/Ballast/BallastRecord.cs` |
| 2.9 | Add `IBallastRecordRepository` interface | `Domain/Ballast/IBallastRecordRepository.cs` |

### Phase 3 — Application Layer

| # | Step | Files |
|---|------|-------|
| 3.1 | Install `MediatR` or `Mediator` package | `Application.csproj` |
| 3.2 | Add `CreateBallastRecord` command + handler | `Application/Ballast/Commands/CreateBallastRecord.cs` |
| 3.3 | Add `GetBallastRecordById` query + handler | `Application/Ballast/Queries/GetBallastRecordById.cs` |
| 3.4 | Add `ListBallastRecords` query + handler | `Application/Ballast/Queries/ListBallastRecords.cs` |
| 3.5 | Add application-layer DTOs / mapping | `Application/Ballast/Dtos/BallastRecordDto.cs` |

### Phase 4 — Infrastructure Layer

| # | Step | Files |
|---|------|-------|
| 4.1 | Add `AppDbContext` | `Infrastructure/Persistence/AppDbContext.cs` |
| 4.2 | Add `BallastRecordConfiguration` (EF Core) | `Infrastructure/Persistence/Configurations/BallastRecordConfiguration.cs` |
| 4.3 | Add `BallastRecordRepository` | `Infrastructure/Persistence/Repositories/BallastRecordRepository.cs` |
| 4.4 | Override `SaveChangesAsync` to dispatch domain events | `AppDbContext.cs` |
| 4.5 | Add EF Core DI registration extension | `Infrastructure/DependencyInjection.cs` |
| 4.6 | Generate initial migration | CLI: `dotnet ef migrations add InitialCreate` |

### Phase 5 — Contracts Layer

| # | Step | Files |
|---|------|-------|
| 5.1 | Add `CreateBallastRecordRequest` | `Contracts/Ballast/CreateBallastRecordRequest.cs` |
| 5.2 | Add `BallastRecordResponse` | `Contracts/Ballast/BallastRecordResponse.cs` |

### Phase 6 — API Layer (ApiService)

| # | Step | Files |
|---|------|-------|
| 6.1 | Remove `/weatherforecast` endpoint | `Program.cs` |
| 6.2 | Register MediatR + Infrastructure services | `Program.cs` |
| 6.3 | Add `POST /ballast` endpoint | `Program.cs` or `Endpoints/BallastEndpoints.cs` |
| 6.4 | Add `GET /ballast/{id}` endpoint | `Program.cs` or `Endpoints/BallastEndpoints.cs` |
| 6.5 | Add `GET /ballast` endpoint | `Program.cs` or `Endpoints/BallastEndpoints.cs` |
| 6.6 | Wire connection string from Aspire | `Program.cs` (use `builder.Configuration` or `builder.AddSqlServerClient`) |

---

## 6. File-by-File Blueprint

### 6.1 Domain Layer (`BallastTest.Domain`)

```
Domain/
├── Common/
│   ├── AggregateRoot.cs
│   ├── IDomainEvent.cs
│   └── Result.cs
└── Ballast/
    ├── BallastRecordId.cs
    ├── EmailAddress.cs
    ├── ValueRange.cs
    ├── BallastRecord.cs
    ├── IBallastRecordRepository.cs
    └── Events/
        └── BallastRecordCreated.cs
```

### 6.2 Application Layer (`BallastTest.Application`)

```
Application/
├── DependencyInjection.cs
└── Ballast/
    ├── Commands/
    │   └── CreateBallastRecord.cs
    ├── Queries/
    │   ├── GetBallastRecordById.cs
    │   └── ListBallastRecords.cs
    └── Dtos/
        └── BallastRecordDto.cs
```

### 6.3 Infrastructure Layer (`BallastTest.Infrastructure`)

```
Infrastructure/
├── DependencyInjection.cs
└── Persistence/
    ├── AppDbContext.cs
    ├── Configurations/
    │   └── BallastRecordConfiguration.cs
    └── Repositories/
        └── BallastRecordRepository.cs
```

### 6.4 Contracts Layer (`BallastTest.Contracts`)

```
Contracts/
└── Ballast/
    ├── CreateBallastRecordRequest.cs
    └── BallastRecordResponse.cs
```

### 6.5 API Layer (`BallastTest.ApiService`)

```
ApiService/
├── Program.cs
├── Endpoints/
│   └── BallastEndpoints.cs
└── BallastTest.ApiService.csproj
```

---

## 7. Key Design Decisions

| Decision | Rationale |
|----------|-----------|
| **Use `Guid.CreateVersion7()` for IDs** | Sortable, index-friendly, no DB round-trip required. |
| **Separate `Contracts` project** | Keeps API contracts isolated so they can be shared with clients without pulling in application/domain logic. |
| **CQRS with MediatR** | Commands mutate state; queries read state. Clean separation aligns with DDD. |
| **EF Core `ComplexProperty` for value objects** | Maps `ValueRange` and `EmailAddress` as owned/complex types in SQL Server. |
| **No `Update`/`Delete` on aggregate in Phase 1** | Focus on the `Create` + `Read` happy path first. Add `Update` / `Delete` in a later phase once invariants are solid. |
| **Keep `ServiceDefaults` untouched** | Aspire conventions should remain separate from domain logic. |

---

## 8. Anti-Patterns to Avoid

| Anti-Pattern | How We Prevent It |
|--------------|-------------------|
| **Anemic Domain Model** | `BallastRecord.Create(...)` encapsulates all creation rules. No public setters. |
| **Oversized Aggregate** | Only `BallastRecord` in the aggregate. No child navigation collections. |
| **Domain Events for Intra-Aggregate Logic** | `RecalculateTotal` equivalent — not needed here because the aggregate is simple. But if we add computed properties later, they will be private methods, not events. |
| **Value Objects with Identity** | `ValueRange` and `EmailAddress` have no `Id` field. |
| **Repository per Entity** | Only one repository: `IBallastRecordRepository`. No repository for value objects. |
| **Exposing EF Core entities in API** | API uses `Contracts` DTOs / `Application` query results, never raw `BallastRecord`. |

---

## 9. Migration Strategy (Database)

Because the existing `PLAYGROUND` table uses `INT IDENTITY` and we want `UNIQUEIDENTIFIER` with EF Core, the cleanest path is:

1. **Create a new EF Core migration** that defines the new schema (`BallastRecords` table with `UNIQUEIDENTIFIER` PK).
2. **Update `AppHost.cs`** to remove the raw SQL creation script for `PLAYGROUND` (or leave it for backward compatibility and create a new DB).
3. **Optionally:** Add a data-migration script if historical `PLAYGROUND` data must be preserved.

> **Recommendation:** Since `PLAYGROUND` appears to be test data, drop it and let EF Core manage the schema via migrations.

---

## 10. Testing Strategy (Future)

After the plan is implemented, the following test projects should be added:

| Test Project | Scope |
|--------------|-------|
| `BallastTest.Domain.Tests` | Unit tests for `ValueRange`, `EmailAddress`, `BallastRecord` invariants. |
| `BallastTest.Application.Tests` | Unit tests for command/query handlers using in-memory MediatR. |
| `BallastTest.Infrastructure.Tests` | Integration tests for `AppDbContext` + repository with `Testcontainers` or local SQL Server. |
| `BallastTest.ApiService.Tests` | Integration tests for HTTP endpoints using `WebApplicationFactory`. |

---

## 11. Appendix: Package Reference Cheat Sheet

### `BallastTest.Domain.csproj`
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

### `BallastTest.Application.csproj`
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="MediatR" Version="12.5.0" />
    <PackageReference Include="FluentValidation" Version="12.0.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\BallastTest.Domain\BallastTest.Domain.csproj" />
  </ItemGroup>
</Project>
```

### `BallastTest.Infrastructure.csproj`
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.5" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.5" />
    <PackageReference Include="MediatR" Version="12.5.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\BallastTest.Domain\BallastTest.Domain.csproj" />
    <ProjectReference Include="..\BallastTest.Application\BallastTest.Application.csproj" />
  </ItemGroup>
</Project>
```

### `BallastTest.Contracts.csproj`
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

### `BallastTest.ApiService.csproj` (updated)
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\BallastTest.ServiceDefaults\BallastTest.ServiceDefaults.csproj" />
    <ProjectReference Include="..\BallastTest.Application\BallastTest.Application.csproj" />
    <ProjectReference Include="..\BallastTest.Infrastructure\BallastTest.Infrastructure.csproj" />
    <ProjectReference Include="..\BallastTest.Contracts\BallastTest.Contracts.csproj" />
  </ItemGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.5" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="8.4.1" />
  </ItemGroup>
</Project>
```

---

## 12. Rollback / Contingency

- **If EF Core migrations fail:** Keep the raw SQL script in `AppHost.cs` as a commented-out fallback.
- **If strongly-typed IDs cause friction:** The DDD skill supports both `record struct` and plain `Guid`. We can revert to `Guid` without changing the architecture.
- **If MediatR is overkill:** Replace with simple service interfaces (`IBallastService`). The plan can be adapted.

---

*This plan is ready for review. Once approved, implementation can proceed phase-by-phase.*
