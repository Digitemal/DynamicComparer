# Release readiness

## Local implementation and artifacts

**READY:** M00–M07 locally actionable acceptance passed, including 40 xUnit tests, all three core target builds, API baseline validation, actual AOT/trimming execution, complete benchmark matrix, package checks, and independent package consumers.

**VERIFIED:**

- `artifacts/packages-final/Digitemal.DynamicComparer.0.1.0-alpha.1.nupkg`
- `artifacts/packages-final/Digitemal.DynamicComparer.0.1.0-alpha.1.snupkg`
- `artifacts/packages-final/SHA256SUMS`
- `artifacts/packages-final/build-metadata.txt`

The package ID/version, framework assets, README/license, dependency groups, Source Link records, embedded-source records, and three portable PDBs were checked. The package was consumed independently on net10.0, actual .NET 8.0.34, and the netstandard2.0 asset under .NET 10. It has zero third-party runtime dependencies. API baseline remains 41 entries.

Local Source Link metadata maps to base commit `0fb41b0455422661340fb1b976ec73b5ffe78d21`; current source changes are uncommitted. Remote resolution of the final source is not claimed.

## Hosted CI

**AWAITING AUTHORIZED EXECUTION:** `actionlint` 1.7.12 passes all three workflows. GitHub-hosted Linux/Windows/macOS execution, hosted framework matrix, and committed/tagged Source Link source availability have not been run because no commit or push was authorized.

## External publishing

**AWAITING OWNER CONFIGURATION AND RELEASE AUTHORIZATION:** no package or release was published. Before the first tag, the owner must configure NuGet Trusted Publishing for `.github/workflows/release.yml`, the `release` GitHub environment and required protection, repository variable `NUGET_USER`, GitHub Packages package permissions/visibility, and registry access. See `docs/publishing/` for exact setup/recovery instructions.

No commit, push, tag, package publication, or GitHub Release was created. `origin` is `git@github.com:Digitemal/DynamicComparer.git`; current branch is `develop` and origin HEAD is `main`.
