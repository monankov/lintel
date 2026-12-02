# Contributing

Issues and pull requests are welcome. Please open an issue first for a large change.

## Build and test

Requires the .NET SDK from `global.json` and Docker (the PostgreSQL tests use Testcontainers; without Docker they are
skipped locally, but they always run in CI).

```
dotnet build Lintel.slnx
dotnet test --solution Lintel.slnx
dotnet format whitespace Lintel.slnx --verify-no-changes
```

CI also checks code coverage (at least 95% of lines and 85% of branches) and the public API of the packages (see
below).

## Changes

- Add a line to the `## [Unreleased]` section of [CHANGELOG.md](CHANGELOG.md) for every change that users can see.
  Mark breaking changes with **Breaking**.
- Keep the package READMEs (`src/*/README.md`) and [docs/migration-from-structr.md](docs/migration-from-structr.md)
  up to date.

### Breaking changes

`dotnet pack` compares the public API of every package with the last release on nuget.org
(`PackageValidationBaselineVersion` in `src/Directory.Build.props`) and fails on a breaking change. If the change is
intended, create the suppression file and commit it:

```
dotnet pack Lintel.slnx -c Release -p:ApiCompatGenerateSuppressionFile=true
```

This writes `CompatibilitySuppressions.xml` next to the changed projects.

## Releasing

All packages share one version, taken from the git tag (MinVer).

1. In [CHANGELOG.md](CHANGELOG.md), rename `## [Unreleased]` to `## [x.y.z] - yyyy-mm-dd`, add a new empty
   `## [Unreleased]` above it and update the links at the bottom.
2. Commit, push to `main` and wait for a green CI.
3. Create and push the tag:

   ```
   git tag vx.y.z
   git push origin vx.y.z
   ```

   CI publishes the packages to nuget.org and creates a GitHub release with the CHANGELOG section as its text. A tag
   without a CHANGELOG section fails before anything is published.
4. After the release, set `PackageValidationBaselineVersion` in `src/Directory.Build.props` to `x.y.z` and delete all
   `src/*/CompatibilitySuppressions.xml` files.

Before 1.0, a minor version (0.x.0) may contain breaking changes; a patch version (0.x.y) never does.
