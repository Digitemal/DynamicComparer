# Completion state

## First public release completed (2026-12-02)

**M00–M07 implementation: COMPLETE.** **Hosted CI acceptance: COMPLETE.** **First public release: COMPLETE.** Release workflow recovery run [46826451084](https://github.com/Digitemal/DynamicComparer/actions/runs/46826451084) completed successfully for all four jobs: `validate`, `nuget`, `github-packages`, and `github-release`. The release source remains tag `v0.1.0-alpha.1` at commit `f19bb1622c6d6ca10f567b97082b3863da882133`.

- NuGet.org: [Digitemal.DynamicComparer 0.1.0-alpha.1](https://www.nuget.org/packages/Digitemal.DynamicComparer/0.1.0-alpha.1). Original run [46821128603](https://github.com/Digitemal/DynamicComparer/actions/runs/46821128603) logs confirm NuGet Trusted Publishing OIDC exchange and successful `.nupkg` and `.snupkg` uploads. Recovery compared the registry package payload to the original release artifact, ignoring only registry-added signature entries, and verified flat-container availability.
- GitHub Packages: [package page](https://github.com/Digitemal/DynamicComparer/pkgs/nuget/Digitemal.DynamicComparer). The anonymous package page responds and lists `0.1.0-alpha.1`; recovery authenticated to the package registry, compared payload identity, and verified version availability.
- GitHub prerelease: [v0.1.0-alpha.1](https://github.com/Digitemal/DynamicComparer/releases/tag/v0.1.0-alpha.1). It is marked prerelease and includes the `.nupkg`, `.snupkg`, `SHA256SUMS`, and build metadata.
- The recovered package is the original validated artifact from run `46821128603`, not a rebuild. Package SHA-256: `22e5770fe47e45e06ec0e12df6edaa9b279a600aa7a9028b230fb2ccb7646e12`; symbol package SHA-256: `994ab125e584c7da7a5965ad374c3144201ef25bdee1e30f1cd5f3461ac01a89`. Release attachments match these original artifact hashes; the checksum manifest hash is `a264d1f493a44a83f027ceeb10094b685586b87b62e218e36a4eab8b98a9f7f0`.
- The package validator passed identity, framework assets, documentation, dependency, Source Link, and embedded-source checks. Its Source Link mapping identifies the repository and commit above; the mapped `DynamicComparer.cs` was fetched from that tagged revision and matched the repository blob SHA-256 `390d1c89dca0d60a67f8258f85482c95af54d3c5e209562d4e94034ef454ac3b`.
- Isolated public NuGet.org consumers installed exactly `0.1.0-alpha.1` and built/executed typed custom-comparer ordering, dynamic nested paths, and runtime composite rules on .NET 8.0.34 and .NET 10.0.15. Both executions passed. The SDK was 10.0.115; .NET 8 runtime was installed into a temporary `/tmp` directory for this check.
- NuGet accepted the original symbol package upload, and the recovery workflow verified the `.snupkg` checksum and its three portable PDBs with Source Link and embedded source. Independent symbol-server retrieval/indexing was not verified: the symbol download endpoint returned HTTP 403 in this environment.
- The successful recovery run skipped duplicate uploads only after registry payload comparisons succeeded. Its release job uploaded the original package artifacts and created the prerelease. No package rebuild, tag move, or version change occurred.

**M00–M07 local implementation acceptance: COMPLETE.** **Local release readiness: READY.** The full M06 benchmark matrix ran, the measured quadratic `ThenBy` construction path was replaced with immutable O(1)-append nodes and iterative cached flattening, all applicable correctness/runtime/package checks passed, and final artifacts were regenerated.

## Verified locally

- Clean Release solution build: `netstandard2.0`, `net8.0`, and `net10.0`; 0 warnings, 0 errors.
- Five xUnit test assemblies: 40 passed, 0 failed, 0 skipped (core behavior 33; API 1; compatibility 1; package identity 1; concurrency/cache 4).
- Public API baseline unchanged at 41 entries.
- Final-source randomized sort MediumRun: 20 cases at 100 through 1,000,000 records; all five distributions: 35 ShortRun cases; full typed/dynamic invocation, key-type, cache/concurrency, cold construction, eviction, and 1–1,000-rule composition measurements are recorded.
- EventPipe runtime trace and BenchmarkDotNet disassembly evidence are retained. Hardware counters were unavailable due to host permission limits.
- Allocation acceptance measured 0 B across the named warmed typed and dynamic scenarios; Native AOT and trimmed executables both published and ran on Linux x64.
- Final `.nupkg`/`.snupkg` were regenerated, inspected, checksum-validated, and consumed by independent net10, actual net8.0.34, and netstandard2.0-asset consumers.
- All three samples executed. actionlint 1.7.12 passed all workflows.
- No runtime third-party package dependencies, public API drift, credentials, commits, pushes, tags, publications, or GitHub releases were introduced.

## Hosted verification completed

- GitHub-hosted CI passed on Ubuntu, Windows, and macOS, and the Linux Native AOT/trimming job passed for implementation commit `15141412b23e3cf0828444819b0a8d24cb96fbb7`; run [46810193286](https://github.com/Digitemal/DynamicComparer/actions/runs/46810193286). The later release-workflow pin correction at `40f9730466defb10666da4d87d4a68a11462687e` also passed all jobs in [run 46814518959](https://github.com/Digitemal/DynamicComparer/actions/runs/46814518959).
- A `CI=true` package built from that committed revision had valid Source Link/embedded-source metadata. A mapped source file was fetched at that revision and matched byte-for-byte.
- GitHub Actions artifact/log downloads through anonymous REST returned 403 because repository admin access is required. Hosted job conclusion, matrix completion, artifact names and digests are visible on the public run page; hosted test totals and archived artifact contents were not directly retrieved. This limitation does not change the successful hosted job conclusions.

## First-public-release preflight pending

- The owner-side NuGet Trusted Publishing policy and username variable, GitHub `release` environment protection, GitHub Packages permissions/visibility, and branch protections could not be inspected because authenticated GitHub API/CLI access is unavailable. `gh` is not installed; anonymous branch-protection REST access returned 401. No PR, merge, tag, package publication, or release was performed. **AWAITING OWNER CONFIGURATION AND AUTHENTICATED REVIEW ACCESS**.
- Anonymous lookups found no NuGet version or GitHub Release for `0.1.0-alpha.1`; GitHub Packages returned 401, so its authenticated package state remains unknown.

The latest `develop` revision is recorded in `HOSTED-CI-ACCEPTANCE.md`; `main` remains on the repository's initial commit. See `ACCEPTANCE-MATRIX.md`, `EXECUTION-RECORD.md`, `RELEASE-READINESS.md`, and `HOSTED-CI-ACCEPTANCE.md` before resuming.

## Authenticated release-resume update

PR [#1](https://github.com/Digitemal/DynamicComparer/pull/1) merged at `0cba9bceb0332fa943d31809c2a0394e1a3e474f`; main CI [46818198144](https://github.com/Digitemal/DynamicComparer/actions/runs/46818198144) passed Linux, Windows, macOS, and AOT. Authenticated artifacts show 40 passed, 0 failed, 0 skipped per OS and validated package/symbol artifacts. The `release` environment has no protection rules; NuGet Trusted Publishing remains unverified. No tag or publication was attempted. See `RELEASE-READINESS.md` for required owner configuration.
