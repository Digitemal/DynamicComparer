# Benchmark execution manifest

Machine: Ubuntu 24.04.5 Linux x64; Intel Core i7-9850H (6 physical/12 logical); one CPU visible to benchmark processes; 62 GiB memory visible. SDK 10.0.115, runtime 10.0.15, BenchmarkDotNet 0.15.2, RyuJIT AVX2, workstation concurrent GC. CPU scaling range 800–4600 MHz, governor `powersave`; BDN could not elevate priority. `perf_event_paranoid=4` prevented hardware counters. Tiered Compilation/Dynamic PGO remained runtime defaults. Machine configuration was not modified. BDN jobs ran serially.

| Group | Configuration and actual coverage | Cases | Current artifact |
|---|---|---:|---|
| Invocation/comparer construction | ShortRun; six invocation/control methods and six constructor methods; MemoryDiagnoser + DisassemblyDiagnoser | 12 | `benchmark-artifacts/m06-invocation-final-single-field` |
| Typed/dynamic/nested invocation | ShortRun; typed single/composite, dynamic single/nested/composite, repeated reflection composite | 6 | `benchmark-artifacts/m06-final-composite-invocation` |
| Key types | ShortRun; typed and dynamic decimal, ordinal-ignore-case string, nullable int, comparable struct | 8 | `benchmark-artifacts/m06-final-types-pipelines` |
| Pipeline depth | ShortRun; 1/2/4/10/100/1,000 rules; construction, equal-key full traversal, early exit, typed/runtime-rule construction | 24 | `benchmark-artifacts/m06-final-composition` |
| Randomized sorting | MediumRun; 100/1k/10k/100k/1m rows; `Comparer.Create`, typed, dynamic, LINQ; same two-key order, deterministic data and per-iteration resets | 20 | `benchmark-artifacts/m06-final-sorting/SortBenchmarks-report-github.md/.csv` |
| Sorting distributions | ShortRun; 10k random/sorted/reverse/duplicate-heavy/root-null cases; seven algorithm variants | 35 | `benchmark-artifacts/m06-final-distributions` |
| Cache and concurrency | ShortRun; warm simple/nested, shared comparer, 8-worker shared and same/different path/root construction | 7 | `benchmark-artifacts/m06-cache-concurrency` |
| Cache eviction | ShortRun; 129 unique valid paths for 128-path cache cap | 1 batch benchmark | `benchmark-artifacts/m06-cache-eviction` |
| Cold accessor construction | ColdStart; reset cache, one operation per iteration, 3 launches, 12 iterations | 1 | `benchmark-artifacts/m06-cold-construction-final` |
| Paired single-rule dispatch candidate | MediumRun; typed candidate vs equivalent legacy array control; 15 iterations, 2 launches | 2 | `benchmark-artifacts/m06-single-field-candidate` |
| Runtime profiling | `dotnet-trace` sampled-thread-time EventPipe; 50M typed + 50M dynamic composite comparisons; topN report | 1 trace | `benchmark-artifacts/profiling/` |

The five-size randomized sort is the current-source MediumRun. The selected four matching sort paths across five distributions also ran in the 40-case combined MediumRun command and are included in its separate report; the full seven-path distribution matrix then ran as 35-case ShortRun. The 2026-12-01 MediumRun remains historical context and is kept separately in the root performance directory. ShortRun timing results are diagnostic, not a strict threshold.

BDN reports Markdown, CSV, and HTML in this setup; no JSON exporter is configured. Raw logs and disassembly are preserved alongside reports. `perf_event_paranoid=4` makes hardware counters unavailable; the EventPipe trace provides sampling evidence but does not replace those counters.
