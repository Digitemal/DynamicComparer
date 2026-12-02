# Final execution record

Commands ran from the repository root on 2026-12-02 unless otherwise stated. Local source is an uncommitted worktree on `develop`; no commit, push, tag, package publication, or GitHub Release was created.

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

`origin` remains `git@github.com:Digitemal/DynamicComparer.git`; branch is `develop`. No commits, pushes, tags, remote-setting changes, credentials, registry publications, or releases were made. GitHub-hosted Linux/Windows/macOS CI and committed-source Source Link verification remain **AWAITING HOSTED CI EXECUTION**. NuGet Trusted Publishing, GitHub release environment configuration, registry upload/availability, and GitHub Release remain **AWAITING OWNER CONFIGURATION AND RELEASE AUTHORIZATION**.
