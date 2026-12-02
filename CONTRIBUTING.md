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

### Public API

Every public type and member of a package is listed in `PublicAPI.Shipped.txt` (released) or
`PublicAPI.Unshipped.txt` (not released yet) next to the project
([PublicApiAnalyzers](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/PublicApiAnalyzers/PublicApiAnalyzers.Help.md)).
The build fails when the code and the lists differ, so every API change is visible in the diff of a pull request:

- a new public member (RS0016): use the IDE quick fix "Add to public API", it adds a line to `PublicAPI.Unshipped.txt`;
- a removed or changed member (RS0017): remove its line from `PublicAPI.Unshipped.txt`, or, if it is in
  `PublicAPI.Shipped.txt`, add the same line with the prefix `*REMOVED*` to `PublicAPI.Unshipped.txt`.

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
2. In every `src/*/PublicAPI.Unshipped.txt`, move the lines to `PublicAPI.Shipped.txt` (keep `#nullable enable` at
   the top of both files). A line `*REMOVED*X` removes the line `X` from `PublicAPI.Shipped.txt` and is not moved.
3. Commit, push to `main` and wait for a green CI.
4. Create and push the tag:

   ```
   git tag vx.y.z
   git push origin vx.y.z
   ```

   CI publishes the packages to nuget.org and creates a GitHub release with the CHANGELOG section as its text. A tag
   without a CHANGELOG section fails before anything is published.
5. After the release, set `PackageValidationBaselineVersion` in `src/Directory.Build.props` to `x.y.z` and delete all
   `src/*/CompatibilitySuppressions.xml` files.

Before 1.0, a minor version (0.x.0) may contain breaking changes; a patch version (0.x.y) never does.
