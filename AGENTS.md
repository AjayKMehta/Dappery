# AGENTS.md

Instructions for all coding agents in this repository. Read [CONSTITUTION.md](CONSTITUTION.md) first.

## What this repo is

- .NET MediatR demo (no web host/API project in `src/`). Projects: `src/Dappery.Domain` (entities/DTOs/media) → `src/Dappery.Core` (MediatR commands/queries/handlers, FluentValidation, `DapperyApiException`, data interfaces) → `src/Dappery.Data` (Dapper repositories, `UnitOfWork`, SQLite/SQL Server/Postgres).
- Tests: `tests/Dappery.Core.Tests`, `tests/Dappery.Data.Tests` (TUnit, Shouldly, Microsoft.Testing.Platform).
- Solution: `Dappery.slnx`. `global.json` pins SDK 11.0.100 (`rollForward: latestMinor`); `Directory.Build.props` sets `TargetFramework=net10.0`, `LangVersion=14.0`.

## Commands (repo root; prefer `just`; default config is Debug)

- Restore: `just restore` | locked: `dotnet restore --locked-mode`. Lock drift recovery: see `README.md` "Package restore".
- Build: `just build` (solution) or `just build-proj` followed by a project/solution path; add `-c release` for Release.
- Test all (native MTP, selected by `global.json` `test.runner`): `just test`. One project: `just test-proj` followed by a project path. One class/method: append `-- --treenode-filter "/*/*/ClassName/*"` (TUnit path; confirm scope from reported names/count).
- List tests: `just list-tests` (add `--project` to scope). Hot reload: `just test-hot-reload` followed by a project path.
- Format/analyze: `just format`, `just verify-format`, `just style`, `just analyze`, `just format-whitespace`; Roslynator: `just roslynator-analyze`, `just roslynator-fix`.
- CI-like coverage run: `just test -c release -- --no-build --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml`. MTP auto-merges modules into `TestResults/merged/merged-*.cobertura.xml` (opt out with `--no-artifact-post-processing`).

## Repo-specific gotchas

- **Central package management:** package versions live in `src/Directory.Packages.props` and `tests/Directory.Packages.props` (separate trees). Add/update versions there; keep existing `IncludeAssets`/`PrivateAssets` metadata patterns in csproj.
- **Build/lock behavior:** `Directory.Build.props` sets `UseArtifactsOutput=true` (`artifacts/`), `RestorePackagesWithLockFile=true`, `NuGetAuditMode=all`, `NuGetAuditLevel=high`, `Nullable=Enable`; CI sets `RestoreLockedMode=true` and `ContinuousIntegrationBuild` on GitHub Actions. Commit `packages.lock.json` changes intentionally.
- **Analyzers/style:** `EnableNETAnalyzers`, `AnalysisMode=AllEnabledByDefault`, `AnalysisLevel=latest`; `CS8600;CS8602;CS8603` are warnings-as-errors. Follow `.editorconfig` (file-scoped namespaces, Allman braces, outside-namespace usings, TUnit `[Test]`, async naming, `ConfigureAwait` in library code where already used).
- **Data layer:** Dapper over `IDbConnection`/`IDbTransaction`; repositories take `(IDbTransaction, string rowInsertRetrievalQuery)`. `UnitOfWork(null)` creates in-memory SQLite, seeds data, registers SQLite type handlers; tests use it via `TestFixture`. Keep SQL/provider behavior compatible with SQLite tests and SQL Server/Postgres insert-id retrieval differences.
- **Core layer:** register via `AddDapperyCore()` (MediatR + `RequestValidationBehavior`). Handlers use `IUnitOfWork`, map DTOs/entities via extension methods, return `*Resource`/DTO-shaped media, and throw `DapperyApiException` for domain/API failures. Validators extend FluentValidation; some validators are `[ExcludeFromCodeCoverage]` by convention in this repo.
- **Tests:** test projects are `OutputType=Exe`, `IsTestProject=true`. Name test methods `Given{Setup}When{Condition}Then{Expected}Async` (e.g. `GivenValidRequestWhenBreweryExistsReturnsMappedAndCreatedBeerAsync`). Use TUnit async assertions/attributes, `CancellationTestToken`, and the existing `TestFixture` base, which owns and disposes `IUnitOfWork`.
- **Hooks:** `lefthook.yml` pulls remote pre-commit (dotnet format, analyzers, typos, secret scan, lint-*) and pre-push (`check-dotnet`) hooks. Fix findings instead of bypassing with `--no-verify`.
