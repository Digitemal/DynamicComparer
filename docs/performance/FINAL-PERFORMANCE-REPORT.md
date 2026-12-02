# Final performance report

## Execution environment and confidence

All final benchmark groups were run sequentially on Ubuntu 24.04.5 Linux x64, Intel Core i7-9850H (6 physical/12 logical cores, one CPU visible to the process), .NET SDK 10.0.115, .NET 10.0.15 RyuJIT AVX2, BenchmarkDotNet 0.15.2, concurrent workstation GC. The CPU used a `powersave` governor with a reported 800–4600 MHz range. BDN could not elevate process priority. Hardware-counter profiling was blocked by `perf_event_paranoid=4`; no global settings were changed. Exact environment and commands are in `BENCHMARK-EXECUTION-MANIFEST.md` and raw logs are in `benchmark-artifacts/`.

The five-size randomized sort used MediumRun (10 warmups, 15 measurements, 2 launches). The 35-case distribution matrix, invocation matrix, key types, pipeline lengths, cache/concurrency, and allocation categories used ShortRun unless noted. ShortRun confidence intervals for nanosecond calls can be broad; treat them as descriptive. No shared-host timing is used as a strict CI regression gate. BDN CSVs include mean, error, standard deviation, memory, and GC counts.

## Invocation and construction

Final direct invocation ShortRun:

| Method | Mean | BDN error | Allocated |
|---|---:|---:|---:|
| Handwritten | 6.150 ns | 7.610 ns | 0 B |
| `Comparer<T>.Create` | 7.129 ns | 3.398 ns | 0 B |
| Typed DynamicComparer | 8.566 ns | 2.057 ns | 0 B |
| Dynamic single property | 14.487 ns | 9.548 ns | 0 B |
| Naive `PropertyInfo.GetValue` | 38.590 ns | 60.693 ns | 48 B |

These have identical `Item.Key` semantics and changing input object pairs. The intervals are too broad for fine ranking. The separate paired MediumRun candidate/control result measured typed single-rule at 9.114 ± 0.364 ns and its equivalent legacy array-dispatch control at 10.302 ± 0.187 ns; both allocated 0 B. The small direct-rule field specialization is retained. Raw paired reports are preserved under `benchmark-artifacts/m06-single-field-candidate/`.

The dynamic single-property mean is about 2.66× lower than repeated `PropertyInfo.GetValue` in the same final invocation run. This demonstrates a material benefit over that intentionally naive reflection comparator for this key; it is not a universal dynamic-path speed claim.

Construction is measured separately. Final ShortRun measured handwritten comparer construction at 7.067 ns/24 B, `Comparer.Create` at 9.253 ns/24 B, typed single comparer at 43.017 ns/192 B, typed two-rule comparer at 90.538 ns/440 B, warm dynamic single at 1.096 us/488 B, and warm dynamic two-rule at 2.231 us/1,032 B. A cold nested accessor measured 747.4 us/24.08 KiB (ColdStart, 3 launches, 12 one-op iterations); warm nested cache construction measured 1.476 us/488 B. Construction figures include comparer and closure objects, not comparison allocations.

## Five-size randomized sorting

All in-place sort paths apply the same two-rule order: integer ascending then ordinal string ascending. Inputs are deterministic and cloned outside the measured sort; final order is verified in cleanup. LINQ uses matching keys and direction but performs stable key sorting and creates result/order storage, so it is reported as a distinct execution model.

| Records | `Comparer.Create` | Typed pipeline | Dynamic path | LINQ `OrderBy` |
|---:|---:|---:|---:|---:|
| 100 | 18.76 us | 55.48 us (3.04×) | 66.33 us (3.63×) | 26.81 us |
| 1,000 | 292.46 us | 827.84 us (2.89×) | 1,048.11 us (3.66×) | 274.96 us |
| 10,000 | 4,015.81 us | 4,041.75 us (1.01×) | 9,219.69 us (2.30×) | 4,128.37 us |
| 100,000 | 41,837.70 us | 69,839.11 us (1.68×) | 131,179.81 us (3.16×) | 55,294.68 us |
| 1,000,000 | 615,790.01 us | 907,797.21 us (1.48×) | 2,015,125.23 us (3.29×) | 846,719.06 us |

MediumRun uncertainty and standard deviations are available in `benchmark-artifacts/m06-final-sorting/results/SortBenchmarks-report-github.md` and CSV. Array sort measurements report 64 B per sort operation; LINQ allocates 3,672 B at 100 rows and 32,000,472 B at 1,000,000 rows. The table does not support a claim that DynamicComparer is faster than `Comparer.Create` or LINQ. Typed comparer overhead narrows at larger sizes; dynamic property access has a larger measured cost, particularly at small inputs and string tie-breaks. This remains a documented abstraction trade-off.

The 10,000-row five-distribution matrix (random, sorted, reverse-sorted, duplicate-heavy, root-null-containing) ran 35 cases covering handwritten, `Comparer.Create`, typed, dynamic, composite, repeated-reflection, and LINQ implementations. It is a ShortRun diagnostic and shows substantial host variance for some paths; raw data is retained.

## Pipeline scaling and optimization result

The array-copy implementation made every `ThenBy` allocate a new array containing the accumulated prefix. Replacing this with immutable composition nodes and iterative one-time flattening changed the 1,000-rule typed construction ShortRun from 760.083 us/4,299,872 B to 66.535 us/247,944 B: measured construction was 11.4× lower and allocated bytes fell 94.2%. The result uses 3 measured ShortRun iterations, so time is descriptive; allocation and scaling show the reduced copying directly. Runtime `From` for 1,000 dynamic rules measured 1.138 ms/512,160 B.

The final six pipeline lengths (1/2/4/10/100/1,000) separately measured construction, comparison through all equal-key rules, and first-rule early exit. Full traversal at 1,000 rules measured 4.947 us; early exit measured 5.700 ns. The final comparer is iterative and does not recurse. A first comparison materializes and atomically caches the flat array; subsequent hot comparisons allocate nothing. Concurrent first use can temporarily produce multiple equivalent arrays before one wins publication.

The direct single-rule reference avoids indexing the flat array. A no-inline helper around every comparison loop was slower and was removed. No generated composite code was adopted: the paired evidence did not justify added AOT, trimming, exception, cache, and collectible-load-context complexity.

## Key types, cache, and allocations

The 8-case key-type matrix covered typed and dynamic decimal, ordinal-ignore-case strings, nullable integers, and a custom comparable struct. MemoryDiagnoser reported no allocation per comparison for every case. Other invocation benchmarks included nested path and typed/dynamic composite keys; each optimized comparer path reported zero bytes, while the repeated-reflection composite comparator allocated 48 B per call.

The xUnit allocation acceptance warmed each comparer, then ran 100,000 iterations across integer, decimal, string, comparable struct, nullable integer, typed composite, warm dynamic integer, dynamic nested integer, dynamic composite, and dynamic nullable key scenarios. Aggregate measured allocation was 0 B. This verifies those named warmed paths, not arbitrary consumer getters/comparers or cold first use.

Cache benchmarks measured warm simple/nested accessor construction, shared immutable comparison, eight-worker shared comparison, and concurrent same-path, different-path, and different-root construction. Cache eviction ran 129 distinct valid paths against the configured 128-path per-root cap; the batch measured 12.50 ms and 510.62 KiB. Concurrency timings are diagnostic; correctness and collectible-type lifetime are covered by tests.

## Bottlenecks and remaining limitations

- Strongly typed single-rule comparison is within roughly 1.2× of `Comparer.Create` in the paired ShortRun means and beat the legacy delegate-array control in its paired MediumRun. The selector delegate and key comparer still create unavoidable abstraction dispatch relative to handwritten property access.
- Dynamic single/composite paths perform typed accessor delegate calls. Construction resolves metadata and compiles the path; Compare does not parse paths, discover properties, access cache entries, or call `PropertyInfo.GetValue`.
- Typed composite sorting measured 1.01×–3.04× the `Comparer.Create` path over the five sizes, with the largest ratios on small datasets. Dynamic sorting measured 2.30×–3.66× in the same matrix. These costs remain visible and are not hidden by the faster construction result.
- ShortRun key-type and cache timings have broad errors. Host power management, a one-CPU container allocation, and background load limit precision.
- A real `dotnet-trace` EventPipe sampled-thread-time profile is preserved under `benchmark-artifacts/profiling/`; it showed property-path compilation/resolution in initialization, not as hot comparison frames. Hardware-counter profiling remains unavailable due to host permissions. The profile is not treated as a statistically precise throughput result.

## Historical results

The preliminary table and the 2026-12-01 randomized MediumRun are preserved in `final-medium-run-2026-12-01.md/.csv`; they were not collected under controlled conditions identical to every final-source run and are not presented as a direct before/after speedup. The final current-source sort table above is the release baseline. Earlier ShortRuns remain historical artifacts.
