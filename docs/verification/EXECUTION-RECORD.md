# Final execution record

Local commands ran from the repository root on 2026-12-02. The implementation and hosted fixes were committed to `develop` and pushed to `origin`; no tag, package publication, or GitHub Release was created.

## Clean Release verification

| Command | Result | Evidence |
|---|---|---|
| `dotnet --info` | .NET SDK 10.0.115; runtime 10.0.15; Ubuntu 24.04 x64 | Captured in `artifacts/packages-final/build-metadata.txt` |
| `dotnet clean DynamicComparer.slnx -c Release` | Exit 0 | Final hardening session |
| `dotnet restore DynamicComparer.slnx` | Exit 0 | Final hardening session |
| `dotnet format DynamicComparer.slnx --verify-no-changes --no-restore` | Exit 0 | Final hardening session |
| `dotnet build DynamicComparer.slnx -c Release --no-restore` | Exit 0; 0 warnings, 0 errors; core netstandard2.0, net8.0, net10.0 built | Final hardening session |
| `dotnet test DynamicComparer.slnx -c Release --no-build --no-restore` | 40 passed, 0 failed, 0 skipped across five xUnit assemblies | Per-project TRX files under `artifacts/final-tests/`; solution run also passed |
| `dotnet pack src/Digitemal.DynamicComparer/Digitemal.DynamicComparer.csproj -c Release --no-build -o artifacts/packages-final` | Exit 0; `.nupkg` and `.snupkg` generated | `artifacts/packages-final/` |

Test totals: core behavior 33; API baseline 1; compatibility 1; package 1; concurrency/cache 4. The compatibility suite includes the collectible AssemblyLoadContext unload check.

## Focused acceptance and runtime execution

| Requirement | Command / result | Evidence |
|---|---|---|
| Public API | C# tool `api` against Release net10 assembly and `docs/api/PUBLIC-API-BASELINE.txt`: 41 entries match | Final validator output |
| Benchmark artifact completeness | C# tool `benchmark-check BenchmarkDotNet.Artifacts`: 10 report groups plus current and historical MediumRun sort cases pass row-count checks | Benchmark artifact tree and `docs/performance/BENCHMARK-EXECUTION-MANIFEST.md` |
| Allocation acceptance | xUnit warmed comparison allocation check: ten named scenarios, 100,000 iterations each, 0 B aggregate measured | `AllocationAcceptanceTests`; core test assembly |
| Native AOT | Linux x64 publish, then execute native binary: pass | `artifacts/aot-final/Digitemal.DynamicComparer.Aot.Tests` |
| Trimming | Self-contained linux-x64 linked trim publish, then execute: pass, no linker warnings | `artifacts/trim-final/Digitemal.DynamicComparer.Aot.Tests` |
| Independent net10 package consumption | Isolated package cache, local final nupkg feed; restore and execute: pass | `tests/Digitemal.DynamicComparer.Package.Tests/Consumer` |
| Independent net8 package consumption | Restore local final nupkg; build with SDK 10; run apphost against isolated .NET 8.0.34 runtime: pass | `tests/Digitemal.DynamicComparer.Package.Tests/Net8Consumer` |
| netstandard2.0 package asset | Restore package-backed netstandard2.0 library and execute net10 runner: pass | `tests/Digitemal.DynamicComparer.Compatibility.Tests/Runner` |
| Samples | Console, collections, runtime-ordering applications executed: all exit 0 | `samples/` projects |
| Workflow syntax | `actionlint` 1.7.12 on all three workflow files: pass | Temporary validated binary under `/tmp`; no repository tooling added |
| Release invariants | C# release self-test: 3 valid tags accepted and 6 invalid tags rejected; package identity and checksum checks pass | `tools/Digitemal.DynamicComparer.Tools`; `artifacts/packages-final/SHA256SUMS` |
| Package and symbols | C# package validator confirms ID/version, three TFMs, docs, no runtime dependencies; symbol validator finds Source Link and embedded source in all three portable PDBs | Final `.nupkg` and `.snupkg` |

## Performance execution

BenchmarkDotNet 0.15.2 groups were run sequentially. The final-source matrix includes invocation and construction, 1/2/4/10/100/1,000-rule pipelines, key types, 100 through 1,000,000 record sorting, five sort distributions, cache warm/cold/eviction, concurrency, and disassembly. The randomized five-size sorting matrix used MediumRun; other diagnostic matrices used ShortRun. Exact commands, artifact paths, environment, case counts, and limitations are in `docs/performance/BENCHMARK-EXECUTION-MANIFEST.md`, `BENCHMARK-COVERAGE-MATRIX.md`, and `FINAL-PERFORMANCE-REPORT.md`.

The EventPipe sample of 50 million typed plus 50 million dynamic composite calls is under `docs/performance/benchmark-artifacts/profiling/`. It identified the compare loops as sampled CPU hot frames and showed accessor resolution/compilation during construction. Hardware counters were unavailable because `perf_event_paranoid=4`; host settings were not modified.

## Package identity and checksums

| Artifact | Size | SHA-256 |
|---|---:|---|
| `artifacts/packages-final/Digitemal.DynamicComparer.0.1.0-alpha.1.nupkg` | 46,348 bytes | `a15fc88878a5a3942bfe421fb309211c773a5b13c4200cb8b125ff221a1052d4` |
| `artifacts/packages-final/Digitemal.DynamicComparer.0.1.0-alpha.1.snupkg` | 31,657 bytes | `52e1568bec16561a67ac91a472a38d1d9c78dd65a31fb6ac3c0e99eed9840c88` |
| `artifacts/packages-final/build-metadata.txt` | 1,652 bytes | `933bb763f8b71e23fea57f97dc5071bff4db6192e13397216694545fee8204fe` |

`SHA256SUMS` was generated and verified with the C# utility. The package contains netstandard2.0/net8.0/net10.0 assets, XML documentation, README, license metadata, repository metadata, and no third-party runtime dependencies. The symbol archive contains three portable PDBs with Source Link and embedded-source records. Local Source Link maps to base commit `0fb41b0455422661340fb1b976ec73b5ffe78d21`; because this worktree is uncommitted, remote source availability for the edited files is not claimed.

## Repository and external status

`origin` remains `git@github.com:Digitemal/DynamicComparer.git`; branch is `develop`. The implementation commit was `7e9aac5699f32ac14742698f507ecbecfd2b0057`; hosted fixes followed as `26c3baa297d9edcbaaeea83d7e50267aded2d625`, `742432694b22bf2e6c7ba4e8a6bb1656cca1cf3a`, and `15141412b23e3cf0828444819b0a8d24cb96fbb7`.

The final code acceptance run was [CI run 46810193286](https://github.com/Digitemal/DynamicComparer/actions/runs/46810193286), triggered by push on `develop` at commit `15141412b23e3cf0828444819b0a8d24cb96fbb7`. Result **success**, duration 1m 41s. `verify (ubuntu-latest)`, `verify (windows-latest)`, `verify (macos-latest)`, and `aot` passed. The workflow installs SDK lines 8.0.x and 10.0.x for the matrix; Native AOT and trimming execute on Ubuntu. Windows .NET Framework 4.8 is not configured. Hosted artifact names/digests and committed-source Source Link verification are in `HOSTED-CI-ACCEPTANCE.md`.

GitHub Actions artifact/log download via anonymous REST returned HTTP 403 (`Must have admin rights to Repository`); no authenticated `gh` CLI/API session was available. The public run page exposes its successful conclusion and artifacts' names, sizes, and digests, but the archives and exact hosted test totals were not downloaded. Hosted tests passed on each runner; the exact local total remains 40 passed, 0 failed, 0 skipped. No remote settings, credentials, release tags, package publications, or releases were changed/created. NuGet Trusted Publishing, protected environment configuration, GitHub Packages visibility, registry verification, and release remain **AWAITING OWNER CONFIGURATION AND RELEASE AUTHORIZATION**.

## First-release preflight continuation

The release workflow's final `github-release` job still referenced the invalid `actions/setup-dotnet` SHA. It was corrected to the verified v6.1.0 upstream commit in `40f9730466defb10666da4d87d4a68a11462687e`. Hosted CI run [46814518959](https://github.com/Digitemal/DynamicComparer/actions/runs/46814518959) passed on that exact `develop` revision: `verify (ubuntu-latest)`, `verify (windows-latest)`, `verify (macos-latest)`, and `aot` succeeded.

Current preflight: branch `develop` is at `40f9730466defb10666da4d87d4a68a11462687e`; `main` remains `0fb41b0455422661340fb1b976ec73b5ffe78d21`. No tag/release exists. Anonymous NuGet exact-version lookup returned 404, GitHub Packages feed 401, public release lookup 404. GitHub SSH authentication identifies `sowailem` for Git operations; `gh` is unavailable, branch-protection REST lookup returned 401, and account-level environment/NuGet trusted-publishing settings cannot be inspected. No PR, merge, tag, or publish operation was attempted. Owner/admin review and authenticated API/UI access are required before proceeding.

## Authenticated release-resume evidence

- GitHub CLI/API authenticated as `sowailem`; repository permissions reported admin/maintain/push.
- PR [#1](https://github.com/Digitemal/DynamicComparer/pull/1) merged to `main` at `0cba9bceb0332fa943d31809c2a0394e1a3e474f` after all PR CI jobs passed. Main CI [46818198144](https://github.com/Digitemal/DynamicComparer/actions/runs/46818198144) passed `verify (ubuntu-latest)`, `verify (windows-latest)`, `verify (macos-latest)`, and `aot`.
- Downloaded TRX totals on Ubuntu, Windows, and macOS: 40 passed, 0 failed, 0 skipped per OS (33 behavior, 1 API, 1 compatibility, 1 package, 4 concurrency/cache). AOT logs show successful native AOT publish/run and trimmed publish/run.
- Main Ubuntu artifacts validated: `.nupkg` 46,939 bytes, SHA-256 `36d319697f8e100585893ca5d412fb2acfd194f6f82db4666f6a0ba28ccb5275`; `.snupkg` 31,904 bytes, SHA-256 `2cbdf08915f9e4023cd1f0b07ada5778678e3efd457bcf1469e27175ce51d889`. Source Link maps to the main merge SHA; fetched `DynamicComparer.cs` bytes match.
- Settings: variable `NUGET_USER=Digitemal`; environment `release` has an empty protection-rules list and no deployment branch policy; repository main branch protection is absent. NuGet Trusted Publishing policy is not exposed through GitHub. GitHub Packages API reports package not found. No tag/release/publication action occurred.

## Final public-release acceptance (2026-12-02)

Release recovery run [46826451084](https://github.com/Digitemal/DynamicComparer/actions/runs/46826451084), dispatched from `main` at `df60a395985eda4dc864937df55b23372c6d4adb` with original source run `46821128603`, completed successfully. Jobs `validate`, `nuget`, `github-packages`, and `github-release` all passed. Validation skipped test/build/repack and downloaded the preserved original release artifact; its checksum manifest, package identity, source commit and tag were revalidated.

The NuGet job compared the existing NuGet payload to the artifact (ignoring registry-added signature entries), verified flat-container availability, and skipped duplicate publication. The GitHub Packages job likewise matched the existing payload and verified version availability before skipping upload. The GitHub Release job verified the same artifact checksums and identity, then created [the prerelease](https://github.com/Digitemal/DynamicComparer/releases/tag/v0.1.0-alpha.1) with nupkg, snupkg, SHA256SUMS and build metadata.

Original artifact checksums: nupkg `22e5770fe47e45e06ec0e12df6edaa9b279a600aa7a9028b230fb2ccb7646e12` (46,965 bytes); snupkg `994ab125e584c7da7a5965ad374c3144201ef25bdee1e30f1cd5f3461ac01a89` (31,906 bytes); manifest `a264d1f493a44a83f027ceeb10094b685586b87b62e218e36a4eab8b98a9f7f0`. Downloaded GitHub Release assets matched these hashes and the original artifact. The NuGet.org downloaded package passed C# payload comparison against the original artifact.

Independent consumers restored from NuGet.org using isolated package caches and built/executed typed custom-comparer ordering, dynamic nested paths, and runtime composite rules. .NET 8.0.34 consumer passed using a temporary `/tmp` runtime install; .NET 10.0.15 consumer passed. Both builds had 0 warnings and 0 errors. The anonymous GitHub Packages page returned HTTP 200 and displayed version `0.1.0-alpha.1`; authenticated recovery verified payload equality. NuGet's original symbol upload was accepted. Recovery validated all three PDBs, Source Link and embedded source; an independent symbol-server probe returned HTTP 403, so remote indexing/retrieval is not claimed.
