# Completion state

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

- GitHub-hosted CI passed on Ubuntu, Windows, and macOS, and the Linux Native AOT/trimming job passed for implementation commit `15141412b23e3cf0828444819b0a8d24cb96fbb7`; run [46810193286](https://github.com/Digitemal/DynamicComparer/actions/runs/46810193286). See `HOSTED-CI-ACCEPTANCE.md` for the preceding failures and corrections.
- A `CI=true` package built from that committed revision had valid Source Link/embedded-source metadata. A mapped source file was fetched at that revision and matched byte-for-byte.
- GitHub Actions artifact/log downloads through anonymous REST returned 403 because repository admin access is required. Hosted job conclusion, matrix completion, artifact names and digests are visible on the public run page; hosted test totals and archived artifact contents were not directly retrieved. This limitation does not change the successful hosted job conclusions.

## External publication still pending

- NuGet Trusted Publishing account policy, protected `release` environment, GitHub Packages access/visibility, registry availability, authenticated recovery, and public GitHub Release: **AWAITING OWNER CONFIGURATION AND RELEASE AUTHORIZATION**.

The successful hosted implementation revision is committed and pushed. Subsequent hosted-acceptance documentation is being recorded separately; no package publication or release tag was created. See `ACCEPTANCE-MATRIX.md`, `EXECUTION-RECORD.md`, `RELEASE-READINESS.md`, and `HOSTED-CI-ACCEPTANCE.md`.
