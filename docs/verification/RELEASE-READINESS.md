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

**VERIFIED:** [CI run 46814518959](https://github.com/Digitemal/DynamicComparer/actions/runs/46814518959) passed on `develop` commit `40f9730466defb10666da4d87d4a68a11462687e`. Linux, Windows, and macOS verify jobs and Linux AOT/trimming job passed. This run includes the corrected `setup-dotnet` pin in the release job. A mapped Source Link source file from the earlier accepted committed source was fetched and byte-compared. See `HOSTED-CI-ACCEPTANCE.md` for job artifact digests, configured runtimes, and the log-download limitation.

## External publishing

**BLOCKED BEFORE PUBLIC RELEASE:** no PR, merge, tag, package publication, or GitHub Release was created. `develop` is at `40f9730466defb10666da4d87d4a68a11462687e`; `main` remains at `0fb41b0455422661340fb1b976ec73b5ffe78d21`. Git SSH access is available, but GitHub CLI/API authentication is not (`gh` is absent; the branch-protection API returned HTTP 401), so this environment cannot create or inspect the required PR, approvals, protected environment, or account-level publishing policy. The owner/admin must provide authorized GitHub web/API access, confirm required branch reviews, configure NuGet Trusted Publishing for `.github/workflows/release.yml`, protect the `release` environment, set `NUGET_USER`, and confirm GitHub Packages permissions and intended visibility. Only after merge to `main` and successful CI on the merge commit can the authorized tag be created. See `docs/publishing/` for exact setup/recovery instructions. Anonymous NuGet exact-version lookup returned 404 and GitHub Packages returned 401; neither establishes authenticated ownership or availability.

Implementation and corrective commits were pushed to `develop`; `origin` is `git@github.com:Digitemal/DynamicComparer.git`. No tag, package publication, or GitHub Release was created. This document update must itself pass hosted CI before its resulting develop revision is considered verified.
