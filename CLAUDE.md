# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

.NET 8 solution (`ECommerce.sln`) backed by SQL Server.

```bash
dotnet build ECommerce.sln
dotnet run --project Ecommerce.Api            # http://localhost:5198, Swagger at /swagger (Development only)

# EF Core migrations: they live in Ecommerce.Infrastructure/Migrations; Ecommerce.Api is the startup project
dotnet ef migrations add <Name> --project Ecommerce.Infrastructure --startup-project Ecommerce.Api
dotnet ef database update      --project Ecommerce.Infrastructure --startup-project Ecommerce.Api
```

- The connection string `ConnectionStrings:EcommerceDbContext`, `EcommerceInfrastructureSettings:*` and `JWT:*` are only in `Ecommerce.Api/appsettings.Development.json`. `appsettings.json` holds only logging settings, so the API has no connection string outside the Development environment. It expects a local SQL Server (`sa` login).
- On startup, `UseEcommerceMigration()` runs the database startup work through `IHostExtension.MigrateDbContext` (with a Polly retry of about 6 minutes if SQL Server is down). It calls `Database.Migrate()` **only** when `EcommerceInfrastructureSettings:EnableMigration` is true, and that setting is `false` in Development. Apply migrations yourself with `dotnet ef database update`. When `EnableMigrationSeed` is true, startup inserts any missing `Enumeration` rows (`RoleEnum`, `EventType`, `OrderStatusEnum`).
- The migrations history table is `efcore._EFMigrationsHistory`. Domain tables use the `ecom` schema (`EcommerceDbContext.ECOMMERCE_SCHEMA`).
- `Ecommerce.Test` is an empty project: it has no test framework packages and no tests yet.
- Observability: logs always go to OTLP (`builder.Logging.AddOpenTelemetry(... AddOtlpExporter())` in `Program.cs`). The metrics and tracing setup there is commented out.

## Architecture

The solution follows Clean Architecture / DDD, with CQRS through MediatR. Project dependencies point inward: `Api → Application + Infrastructure`, `Infrastructure → Application → Domain → Shared`.

- **Ecommerce.Shared**: the building blocks every other layer uses. `Entity` (long `Id` plus a public `Guid`, `IsActive`/`IsDeleted`, a domain-event list) and its nested `AuditableEntity`/`VersionedEntity`; `Enumeration` (smart-enum base); `IAggregateRoot`, `IRepository`, `IUnitOfWork`; `BaseResult`/`BaseResult<T>` + `Error`; `ValidationBehavior` (MediatR pipeline); `ExceptionHandlingMiddleware`; `IMapFrom<T>`/`IMapTo<T>` + `BaseMappingProfile` (AutoMapper maps are discovered by reflection); and `BuildReadOptimizedDbContext` (SQL Server with retry on failure).
- **Ecommerce.Domain**: aggregates live under `AggregatesModel/<Name>Aggregate/{Entities,Events,ValueObject}`. Entities use private setters, backing-field collections exposed as `IReadOnlyCollection`, factory/constructor methods guarded with `Ardalis.GuardClauses`, and they raise events through `AddDomainEvent(...)` (events are MediatR `INotification`s). Name each backing field `_<navigationName>` (e.g. `_invarientOptions` for `InvarientOptions`). Otherwise EF does not find it and writes through the `AsReadOnly()` getter, which fails at runtime with "Collection is read-only". Business rules and terms are described in `InvarientsDraft.md` and `UbiquitousLanguageDraft.md`. "Invarient" is the project's spelling for a category attribute (e.g. colour) and "InvarientOption" for its values. Keep that spelling for consistency.
- **Ecommerce.Application**: vertical slices under `Features/<X>Feature/{Commands,Queries,DomainEvents}`. Each use case is a **static class** that nests `Command`/`Query` (records implementing `ICommand<T>`/`IQuery<T>`), a FluentValidation `Validator`, a `Handler`, and a `Response`, separated by `#region`s. Look at `Features/ProductItemFeature/Commands/AddProductItemCommand.cs` as the template. Some older features use other folder names (`StoreFeature/Command`, `CartFeature/Query`, and `SeederFeature` with no subfolders). Use the plural `Commands`/`Queries` for new slices. Handlers return `BaseResult<T>`. Validators may inject the `IReadonly*Repository` interfaces to check that data exists. Repository interfaces sit in `Common/Repository`. Write repositories expose `UnitOfWork`; read checks use separate `IReadonly*Repository` interfaces.
- **Ecommerce.Infrastructure**: `EcommerceDbContext` (an ASP.NET Identity context keyed by `long`, and also the `IUnitOfWork`), the `IEntityTypeConfiguration`s in `EntityConfiguration/`, the repositories, `TokenService` (JWT), and `CurrentUserService`. New repositories must be registered in `DependencyResolution/DependencyExtension.cs`, and new entity configurations must be added to `OnModelCreating` by hand.
- **Ecommerce.Api**: controllers derive from `EcommerceControllerBase` (`Mapper`, `Sender`, plus `UserEmail`/`Role`/`AppUserId` read from JWT claims). They map request DTOs in `Models/` to commands through AutoMapper and call `Sender.Send`. Routes are declared on each action, and the `[EcommerceRoute]` prefix attribute is commented out. `[ApiVersion(1.0)]` is still on `EcommerceControllerBase`, but `AddApiVersioning` in the Api DI extension is commented out.

### Persistence and domain-event flow (non-obvious)

- **NoTracking is the global default**, set in `BuildReadOptimizedDbContext`. An aggregate loaded through a repository is detached, so command handlers must call `repository.Update(aggregate)` (or `AddAsync`) before saving, or changes are lost.
- `Update()` on a detached aggregate cannot delete children removed from its collections, because EF never saw them. Commands that remove variants, options or categories must load the aggregate tracked (`IProductRepository.GetByGuidForUpdateAsync`, which uses `AsTracking()`).
- `Product` and `Category` are soft-deleted (their `Delete` methods set `IsDeleted`), and global query filters hide deleted rows everywhere, including in `Include()`. Use `IgnoreQueryFilters()` to see them.
- `Category` is the aggregate root for attributes and options: the `Invarient`/`InvarientOption` methods are `internal`, so go through `Category`'s methods. Category writes load it with `ICategoryRepository.GetByGuidForUpdateAsync` (tracked).
- Handlers persist with `UnitOfWork.SaveEntitiesAsync(ct)`, not `SaveChangesAsync`. Inside an execution-strategy transaction, it stamps `AddedBy/AddedOn/UpdatedBy/UpdatedOn` on `AuditableEntity`s, saves, **publishes the collected domain events in-process through MediatR**, saves again, then commits. Event handlers therefore run inside the same transaction.
- Domain-event handlers usually derive from `EcommerceDomainEventBaseHandler<T, TEvent>` and override `CreateLog` to write an `EventLog` row.
- An **outbox** path exists but is switched off: `ConvertDomainEventIntoOutboxMessageInterceptor` (serialises events to `OutBoxMessage` with Newtonsoft `TypeNameHandling.All`) and the Quartz `ProcessOutBoxMessageJob` (runs every 10s). The interceptor registration and `services.AddQuartz()` are commented out in the DI extensions.
- `Enumeration` subclasses are reference data. Add new values as static fields on the class; the startup seeder inserts the rows. Do not insert them through the change tracker.

### Errors and validation

- `ValidationBehavior` throws `FluentValidation.ValidationException`. `ExceptionHandlingMiddleware` turns it into a 400 `ProblemDetails` response.
- Business failures come back as `BaseResult` with `Error`s. `ResultExtension.ToProblemDetail()` uses the first error's `ErrorCode` as the HTTP status. Most controllers return `Ok(response)` without checking `Success`, so reject bad input in validators.
- Aggregates enforce invariants by throwing `DomainException` (in Shared), which the middleware turns into a 400 `ProblemDetails` with the title "Business rule violated".
- Registration is duplicated. MediatR and AutoMapper are registered in `Program.cs` (Api assembly), in `Ecommerce.Api/DependencyResolution/DependencyExtension.cs`, and in `Ecommerce.Application/DependencyResolution/DependencyExtension.cs`. Validators are scanned in both DI extensions. `ValidationBehavior<,>` is registered only in the Application extension.

### Authorization

- Creating users (`auth/add-user`): `RoleEnum.CanAssign` decides who may create which role. A SuperAdmin may create any role; an Admin may create only Sales and Customer accounts.
- Use `[Authorize(Policy = AuthorizationPolicies.AdminOnly)]` (SuperAdmin or Admin, from `RoleEnum.AdministrativeRoles`) on catalog, store and user-management writes. Customer endpoints (cart, order, profile) use plain `[Authorize]`, and catalog reads are anonymous.
- `[DevelopmentOnly]` (in `Ecommerce.Api/Filters`) returns 404 outside Development. The seeder endpoints use it.

## Third-party agent skills

`.agents/skills/` holds generic .NET skills from `codewithmukesh/dotnet-agent-kit`, pinned in `skills-lock.json`. Where they conflict with this repo's conventions, follow the repo: controllers rather than minimal APIs, and static-class MediatR slices.
