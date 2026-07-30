# Plan: Add Delete Method Across Full Stack

## Goal
Add a complete delete capability for `BallastRecord` from the domain layer through the Angular frontend, following existing architectural patterns and adding tests at every layer.

## Architecture Overview
The codebase uses Clean Architecture / CQRS with MediatR:
- **Domain**: Entities, value objects, repository interfaces
- **Application**: Commands, queries, handlers, DTOs
- **Infrastructure**: EF Core `AppDbContext`, repository implementations
- **ApiService**: ASP.NET Core Minimal API endpoints
- **Contracts**: Shared request/response DTOs
- **BallastFront**: Angular standalone components (signals, Material, vitest)

## Implementation Steps

### 1. Domain Layer
- **File**: `BallastTest.Domain/Ballast/IBallastRecordRepository.cs`
- **Change**: Add `Task DeleteAsync(BallastRecord record, CancellationToken ct = default);`

### 2. Application Layer
- **New File**: `BallastTest.Application/Ballast/Commands/DeleteBallastRecord.cs`
- **Content**: `DeleteBallastRecordCommand(int Id)` handler that:
  1. Fetches record by id
  2. Returns `Result.Failure("Record not found.")` if missing
  3. Calls `repository.DeleteAsync(record)`
  4. Calls `repository.SaveChangesAsync()`
  5. Returns `Result.Success()`

### 3. Infrastructure Layer
- **File**: `BallastTest.Infrastructure/Persistence/Repositories/BallastRecordRepository.cs`
- **Change**: Implement `DeleteAsync` using `context.BallastRecords.Remove(record)`

### 4. API Service (Backend "Frontend")
- **File**: `BallastTest.ApiService/Endpoints/BallastEndpoints.cs`
- **Change**: Add `DELETE /ballast/{id}` endpoint:
  - Returns `204 NoContent` on success
  - Returns `404` with error if not found
  - Returns `400` on failure

### 5. Angular Frontend
- **File**: `BallastFront/src/app/services/ballast.service.ts`
  - Add `delete(id: number): Observable<void>` method calling `DELETE /api/ballast/${id}`
- **File**: `BallastFront/src/app/ballast-list/ballast-list.ts`
  - Add `deleteRecord(record: BallastRecord)` method with `window.confirm()` for safety
  - On confirm, call `ballastService.delete(record.id)` and refresh list on success
  - Set `errorMessage` on failure
- **File**: `BallastFront/src/app/ballast-list/ballast-list.html`
  - Add delete icon button in the `actions` column (next to edit)
  - Style with `color="warn"`

### 6. Tests

#### Backend Tests
- **New**: `BallastTest.Application.Tests/Ballast/Commands/DeleteBallastRecordTests.cs`
  - Success: record exists, `DeleteAsync` and `SaveChangesAsync` called
  - Failure: record not found, returns failure result
- **Update**: `BallastTest.Infrastructure.Tests/Persistence/BallastRecordRepositoryTests.cs`
  - Add `DeleteAsync_RemovesRecord` test
- **Update**: `BallastTest.ApiService.Tests/Endpoints/BallastEndpointsTests.cs`
  - Add `DeleteBallast_Existing_Returns204`
  - Add `DeleteBallast_NonExisting_Returns404`
- **Update**: `BallastTest.IntegrationTests/Ballast/BallastRecordIntegrationTests.cs`
  - Add `DeleteBallastRecord_RemovesRecord` integration test

#### Frontend Tests
- **Update**: `BallastFront/src/app/services/ballast.service.spec.ts`
  - Add `should delete a record via DELETE`
- **Update**: `BallastFront/src/app/ballast-list/ballast-list.spec.ts`
  - Add tests for `deleteRecord` (confirm + success, cancel, error)

## Files to Modify / Create

### New Files
1. `BallastTest.Application/Ballast/Commands/DeleteBallastRecord.cs`
2. `BallastTest.Application.Tests/Ballast/Commands/DeleteBallastRecordTests.cs`

### Modified Files
1. `BallastTest.Domain/Ballast/IBallastRecordRepository.cs`
2. `BallastTest.Infrastructure/Persistence/Repositories/BallastRecordRepository.cs`
3. `BallastTest.ApiService/Endpoints/BallastEndpoints.cs`
4. `BallastFront/src/app/services/ballast.service.ts`
5. `BallastFront/src/app/ballast-list/ballast-list.ts`
6. `BallastFront/src/app/ballast-list/ballast-list.html`
7. `BallastTest.Infrastructure.Tests/Persistence/BallastRecordRepositoryTests.cs`
8. `BallastTest.ApiService.Tests/Endpoints/BallastEndpointsTests.cs`
9. `BallastTest.IntegrationTests/Ballast/BallastRecordIntegrationTests.cs`
10. `BallastFront/src/app/services/ballast.service.spec.ts`
11. `BallastFront/src/app/ballast-list/ballast-list.spec.ts`

## Validation
- Run all .NET tests (`dotnet test`)
- Run frontend tests (`npm test` in `BallastFront`)
- Build frontend (`npm run build`)
- Ensure API builds and endpoints are reachable

## Risk & Considerations
- **No soft delete**: The plan implements a hard delete matching the current repository pattern (no `IsDeleted` flag exists yet).
- **Confirm dialog**: Using browser `confirm()` to avoid adding new dependencies. If a Material dialog is preferred, we can switch, but it requires more boilerplate.
- **Cascading deletes**: `BallastRecord` has no child entities in the current model, so hard delete is safe.
