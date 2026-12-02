# Performance bottleneck analysis

## Evidence and environment limits

The measured host is an Intel Core i7-9850H with one CPU visible to the process, a `powersave` governor, and a reported 800–4600 MHz range. BDN could not elevate process priority. `perf stat` was unavailable because `perf_event_paranoid=4`; no privileged settings were changed. BenchmarkDotNet warm-up, isolated processes, MemoryDiagnoser, generated-code inspection, and a real EventPipe trace were used. Hardware counters remain unavailable. Absolute sub-20-ns results vary between sessions.

## Observed costs

- `Compare` evaluates root null semantics, then dispatches through comparison delegates. In a one-rule pipeline the old implementation additionally indexed the flat array. The direct immutable single-rule field removes that array access; its paired MediumRun beat the matching array-dispatch control, although cross-session control variation prevents an absolute speedup claim.
- The `AggressiveInlining` hint allows the `Comparer<T>.Compare` override to appear in the caller's generated method. The delegate invocation and selector/comparer work remain; no unsafe, reflection, or allocation-based shortcut is used.
- Composite pipelines use an iterative array loop and return on the first nonzero result. Separate benchmarks force full traversal with equal keys or early exit with a different first key. The 1,000-rule full traversal remains materially slower than a one-rule call, as expected from executing 999 additional rules; it does not recurse.
- Dynamic paths resolve and compile typed property accessors at comparer construction, then invoke cached accessors on comparison. The single-key path measured 15.932 ns versus 40.722 ns for repeated reflection in the full DefaultJob. Reflection allocated 48 B per comparison while the warm dynamic path allocated none. Nested and mixed pipelines are separately measured in the final matrix.
- Cold construction is a different cost center: the cache-reset ColdStart run measured hundreds of microseconds and roughly 24 KiB per single dynamic accessor plan. Warm construction was about 1.2 us and 472–464 B in prior invocation reports. These values are not hot-path costs.
- No expression compilation or cache lookup occurs from `Compare`; construction, warm reuse, and invocation are separate benchmark groups.

## Runtime trace

`dotnet-trace` 10.0.750501 was installed into a temporary tool directory and used with the `dotnet-sampled-thread-time` profile to trace 50 million typed and 50 million dynamic composite comparisons in a dedicated C# workload. The trace and `topN` report are under `benchmark-artifacts/profiling/`. The two comparison loops account for 45.54% and 49.85% exclusive sampled time respectively. Dynamic lambda compilation and resolver initialization appear only in static initialization at a small sample share; no reflection getter appears as a hot comparison frame. This profile is a sampled workload trace, not a CPU-counter or line-level profile, and its percentages should not be read as a statistically precise throughput ratio.

## JIT and runtime observations

DisassemblyDiagnoser captured the typed comparer and controls. Direct typed paths preserve `TKey`; the zero-allocation tests cover integer, decimal, string, comparable struct, nullable, composite, and warm dynamic integer paths. Hardware counter evidence is unavailable in this environment. Tiered Compilation and Dynamic PGO were left at runtime defaults. No claim is made that a particular branch, cache line, or CPU counter is the root cause beyond what generated code and controlled benchmark contrasts show.

## Conclusions

The evidence supports three implementation choices: keep typed generic key access, keep construction-time typed dynamic accessors, and retain the direct single-rule field specialization. A generated composite comparer, accessor cache redesign, and no-inline traversal helper were not adopted: the helper was slower in its measured experiment, while generated-code complexity had no demonstrated benefit sufficient to risk AOT and collectible-load-context guarantees.
