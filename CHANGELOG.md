# Changelog

All notable changes to the Lintel packages are listed here. All packages share one version.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/). Before 1.0, a minor version (0.x.0) may contain breaking changes;
they are marked **Breaking**.

## [Unreleased]

API review before 1.0. Most changes only need a search and replace; see
[docs/migration-from-structr.md](https://github.com/monankov/lintel/blob/main/docs/migration-from-structr.md).

### Changed

- **Breaking:** namespaces start with the package name. `Lintel.Notices` → `Lintel.Operations.Notices`,
  `Lintel.Collections` → `Lintel.Querying`, `Lintel.Specifications` → `Lintel.Querying.Specifications`.
- **Breaking** (`Lintel.Settings`): the API uses "settings" names, so it is not confused with `IConfiguration` of
  ASP.NET Core: `AddConfiguration()` → `AddSettings()`, `IConfiguration<T>.Settings` → `ISettings<T>.Value`,
  `IConfigurator<T>.Configure(...)` → `ISettingsWriter<T>.Update(...)`, `[Option]` → `[Setting]`,
  `ConfigurationServiceBuilder` → `SettingsServiceBuilder`. The classes `Configuration<T>`, `Configurator<T>` and
  `ConfigurationOptions<T>` are internal.
- **Breaking** (`Lintel.Stateflows`): `StateMachineConfigurator` and `IStateMachineConfigurator` are removed; use
  `StateMachineConfiguration` and `IStateMachineConfiguration`. The wrapper class `StateMachine<TState, TTrigger>` is
  internal, so it does not conflict with `Stateless.StateMachine`; use `IStateMachine<TState, TTrigger>`.
- **Breaking** (`Lintel.Querying`): `items.ToPagedList(totalItems, pageNumber, pageSize)` is now
  `items.AsPagedList(totalItems, pageNumber, pageSize)`, so it is not confused with `ToPagedList(pageNumber, pageSize)`.
- **Breaking** (`Lintel.Querying`): `ThenBy(propertyName, order)` works only on a sorted sequence or query
  (`IOrderedEnumerable`, `IOrderedQueryable`), as the other `ThenBy` methods. The compiler finds a missing `OrderBy`.
- **Breaking** (`Lintel.Domain`): `ValueObject<T>` is abstract, and the `CachedHashCode` field of `Entity` is private.
- **Breaking** (`Lintel.Primitives`): `HierarchyId` does not change. `Move(oldRoot, newRoot)` is replaced by
  `GetReparentedValue(oldRoot, newRoot)`, which returns a new path.
- **Breaking** (`Lintel.EntityFrameworkCore`): the audit clock is a `TimeProvider`. `Audit(...)` and
  `AuditSaveChangesInterceptor` take `TimeProvider?` instead of the `AuditTimestampProvider` delegate, which is removed.
  Without a `TimeProvider`, `DateTime.Now` is written as before.
- **Breaking** (`Lintel.EntityFrameworkCore`): `ApplyValueObjectConfiguration` is renamed to
  `ApplyValueObjectsAsOwnedTypes` and its options to `OwnedValueObjectConfigurationOptions`, next to
  `ApplyValueObjectsAsComplexTypes`. `GetEntityTypes` returns `IReadOnlyList`.
- **Breaking** (`Lintel.Primitives`): sequential GUIDs take a `TimeProvider` instead of the
  `SequentialGuidTimestampProvider` delegate, which is removed. `UniqueSequentialGuidTimestampProvider` is internal;
  every `SequentialGuidProvider` keeps its timestamps increasing. New: `new SequentialGuidProvider()`.
- **Breaking** (`Lintel.Querying`): `PageBy(skip, take)` is removed (use `Skip(skip).Take(take)`), and the public
  constructor of `PagedList<T>` is replaced by `PagedList.Empty<T>()`.
- **Breaking** (`Lintel.AspNetCore`): duplicates are removed: `HttpContext.GetIpAddress()` (use
  `GetClientIpAddress()`) and `HttpContext.ClientKey()` (use `GetClientRateLimitKey()`).
- **Breaking:** classes that only connect the parts inside a package are internal: `NavigationBuilder<T>`,
  `NavigationCache`, `MaintenanceModeMiddleware`, `SequentialMigrationsOptionsExtension`, `VoidResult.TaskValue`.
  Use the interfaces and the `Add...`/`Use...` methods.
- **Breaking** (`Lintel.AspNetCore`): the static `ClientOptionDefaults.Delimiter` is replaced by
  `services.AddClientOptions(o => o.KeyDelimiter = "-")`. `AddClientOptions` and `IClientOptionProvider` take
  `IReadOnlyDictionary<string, object?>` instead of `Dictionary<string, object?>`.
- **Breaking** (`Lintel.DataAnnotations`): `Operator.RegExMatch`, `Operator.NotRegExMatch`,
  `RequiredIfRegExMatchAttribute` and `RequiredIfNotRegExMatchAttribute` are spelled `Regex` as in .NET
  (`RegexMatch`, ...). The client-side value stays `RegExMatch`, so existing validation scripts work.
- **Breaking** (`Lintel.Settings`): `SettingsProvider.LogFirstAccess()` is renamed to `RememberStorageState()`; it is
  called after every load and save, and logs nothing.
- The package READMEs on nuget.org link to the GitHub repository and the list of packages.
- The `Lintel.Primitives` README explains when `Guid.CreateVersion7()` is enough instead of sequential GUIDs.

## [0.3.0] - 2026-12-02

### Changed

- **Breaking** (`Lintel.Operations`): in `IOperationFilter.FilterAsync` the cancellation token is now the last
  parameter, as .NET recommends: `FilterAsync(operation, next, cancellationToken)`. Swap the last two parameters in
  your filters. Calls of `next()` do not change.

### Fixed

- Code cleanup after a SonarQube Cloud analysis. There are no changes in behavior.

## [0.2.0] - 2026-11-27

### Added

- `Lintel.Querying`: `IPagedList<out T>`, a covariant interface of `PagedList<T>`. An `IPagedList<OrderVm>` can be
  used where an `IPagedList<object>` is expected, and the paging data is kept.
- `Lintel.Operations`: `AsyncNoticeHandler<TNotice>`, a base class for asynchronous notice handlers.

### Changed

- `Lintel.Querying`: `ToPagedResult()` accepts any `IPagedList<T>`.

## [0.1.0] - 2026-11-27

First release: ten packages for .NET 10, the successor of [Structr](https://github.com/askalione/Structr).
See the [README](https://github.com/monankov/lintel#readme) for the list of packages and the
[migration guide](https://github.com/monankov/lintel/blob/main/docs/migration-from-structr.md) for moving from Structr.

[Unreleased]: https://github.com/monankov/lintel/compare/v0.3.0...HEAD
[0.3.0]: https://github.com/monankov/lintel/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/monankov/lintel/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/monankov/lintel/releases/tag/v0.1.0
