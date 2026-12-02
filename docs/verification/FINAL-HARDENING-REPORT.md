# Final hardening report

## Local result

**M00–M07 LOCAL IMPLEMENTATION: COMPLETE**

**LOCAL IMPLEMENTATION ACCEPTANCE: COMPLETE**

**LOCAL RELEASE READINESS: READY**

**PERFORMANCE ACCEPTANCE: VERIFIED**

**NATIVE AOT ACCEPTANCE: VERIFIED**

**TRIMMING ACCEPTANCE: VERIFIED**

**HOSTED CI: AWAITING AUTHORIZED EXECUTION**

**EXTERNAL PUBLICATION: AWAITING OWNER CONFIGURATION AND RELEASE AUTHORIZATION**

## M06 performance work

- Completed the BenchmarkDotNet matrix: current-source five-size MediumRun, five sort distributions, 12 invocation/construction comparisons, nested and composite invocation, key types, 1–1,000-rule construction/full/early-exit behavior, cold/warm cache, cache eviction, and concurrent construction/use. BDN Markdown/CSV/HTML/logs and disassembly are retained in `docs/performance/benchmark-artifacts/`.
- Replaced repeated array-prefix copying during immutable `ThenBy` construction with composition nodes and iterative first-use flattening. At 1,000 rules, the ShortRun moved from 760.083 us/4,299,872 B to 66.535 us/247,944 B. First-use flattening is one-time work; warmed comparisons remain allocation-free.
- Added a direct immutable single-rule rule reference. Paired MediumRun measured 9.114 ns for typed comparison versus 10.302 ns for the equivalent legacy array-dispatch control; both 0 B.
- Captured a real EventPipe trace of 50M typed and 50M dynamic composite compares and retained the `topN` report. JIT assembly and MemoryDiagnoser evidence are retained. `perf_event_paranoid=4` prevented hardware counters; no system settings were changed.
- Final sort performance remains slower than simpler single-delegate baselines in multiple scenarios, especially dynamic property ordering. These costs are quantified in `docs/performance/FINAL-PERFORMANCE-REPORT.md` and are not hidden behind a speed claim.

## Final verification summary

- `dotnet clean`, restore, format verification, and Release build succeeded. Core target frameworks: netstandard2.0, net8.0, net10.0. Build: 0 warnings, 0 errors.
- xUnit: 40 passed, 0 failed, 0 skipped across five test assemblies (core 33; API 1; compatibility 1; package 1; concurrency/cache 4).
- Public API baseline: 41 entries matched.
- Native AOT linux-x64 executable published and ran; trimmed self-contained linux-x64 executable published and ran.
- Final package consumers executed against the final local package on .NET 10, actual .NET 8.0.34 runtime, and the netstandard2.0 asset under .NET 10.
- All samples ran; C# package/symbol/source metadata checks passed; workflow `actionlint` 1.7.12 passed.
- Local `.nupkg`, `.snupkg`, SHA256SUMS, and build metadata are in `artifacts/packages-final/`; exact hashes are in `EXECUTION-RECORD.md`.

No package publication, GitHub Release, tag, commit, push, or remote setting change was made. Hosted CI, committed-source Source Link availability, NuGet Trusted Publishing policy, protected environment settings, and registry availability remain separate pending categories.

## First public release completion (2026-12-02)

Recovery workflow [46826451084](https://github.com/Digitemal/DynamicComparer/actions/runs/46826451084) passed all jobs and completed the first public prerelease. The immutable source tag is `v0.1.0-alpha.1` at `f19bb1622c6d6ca10f567b97082b3863da882133`. NuGet.org and GitHub Packages already contained the version; each recovery job verified payload identity against original run `46821128603` before skipping duplicate upload. The GitHub release job attached the original package, symbol package, checksum manifest and build metadata.

Registry and release links: [NuGet.org](https://www.nuget.org/packages/Digitemal.DynamicComparer/0.1.0-alpha.1), [GitHub Packages](https://github.com/Digitemal/DynamicComparer/pkgs/nuget/Digitemal.DynamicComparer), [GitHub prerelease](https://github.com/Digitemal/DynamicComparer/releases/tag/v0.1.0-alpha.1). Independent NuGet consumers and documented examples passed on .NET 8.0.34 and .NET 10.0.15. NuGet symbol upload was accepted and PDB contents validated; separate symbol-server retrieval remains unverified because the endpoint returned HTTP 403.
