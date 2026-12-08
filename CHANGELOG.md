# Changelog

All notable changes to the Lintel packages are listed here. All packages share one version.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/): since 1.0, breaking changes come only in a major version (2.0, 3.0, ...).
Breaking changes are marked **Breaking**.

## [Unreleased]

## [1.1.0] - 2026-12-08

### Added

- `Lintel.Settings`: `SettingsProvider<T>.SerializerOptions` gives your own provider the JSON format of
  `JsonSettingsProvider<T>`, with `[Setting]` options and encryption, so a provider of another storage does not repeat it.

### Fixed

- `Lintel.Stateflows`: `AddStateflows` registers a stateflow provider under the application's own interfaces derived
  from `IStateflowProvider<...>` too, as Structr did. In 1.0.0 an application that injected such an interface did not
  start.
- `Lintel.Stateflows` requires Stateless 5.0.0 or later instead of 5.21.0, so applications on an older Stateless 5.x
  can install it.
- `docs/migration-from-structr.md`: `IStateMachineConfigurator` and `IStateMachineConfiguration` of Structr were not the
  same, the guide now says how to move helper configurations.

## [1.0.0] - 2026-12-02

The first stable version. The public API was reviewed and is now kept compatible within 1.x: every public type and
member is listed in `PublicAPI.Shipped.txt` of its package, and the build checks it.

The changes from 0.3.0 below are mostly renames that need a search and replace; see
[docs/migration-from-structr.md](https://github.com/monankov/lintel/blob/main/docs/migration-from-structr.md).
The packages were tested on a real application that moved from Structr.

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
- **Breaking** (`Lintel.AspNetCore`): the form tag helpers that change standard elements are opt-in.
  `<input|select|textarea asp-for>` gets Bootstrap classes and `<label asp-for>` gets the required marker only with
  `asp-form-control="true"` / `asp-required-marker="true"`, or for all elements with
  `FormControlOptions.ApplyToAll` / `RequiredLabelOptions.ApplyToAll`. Before, `@addTagHelper *, Lintel.AspNetCore`
  changed every form of the application.
- The package READMEs on nuget.org link to the GitHub repository and the list of packages.
- The `Lintel.Primitives` README explains when `Guid.CreateVersion7()` is enough instead of sequential GUIDs.

### Fixed

- The packages require .NET 10.0.0 libraries (EF Core, Microsoft.Extensions, Data Protection), not the latest patch.
  Before, an application on an older 10.0.x patch could not install them (NU1605, package downgrade).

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

[Unreleased]: https://github.com/monankov/lintel/compare/v1.1.0...HEAD
[1.1.0]: https://github.com/monankov/lintel/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/monankov/lintel/compare/v0.3.0...v1.0.0
[0.3.0]: https://github.com/monankov/lintel/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/monankov/lintel/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/monankov/lintel/releases/tag/v0.1.0
