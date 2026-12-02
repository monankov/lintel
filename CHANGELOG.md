# Changelog

All notable changes to the Lintel packages are listed here. All packages share one version.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/). Before 1.0, a minor version (0.x.0) may contain breaking changes;
they are marked **Breaking**.

## [Unreleased]

### Changed

- The package READMEs on nuget.org link to the GitHub repository and the list of packages.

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
