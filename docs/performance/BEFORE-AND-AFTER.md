# Before and after measurements

## Single-rule comparison experiment

BenchmarkDotNet 0.15.2, `MediumRun` (15 measured iterations, two launches), .NET 10.0.15, Linux x64, RyuJIT AVX2:

| Variant | DynamicComparer typed single rule | Equivalent legacy array-dispatch control | Paired ratio |
|---|---:|---:|---:|
| Flat array lookup (earlier experiment) | 9.916 ns | 7.364 ns | 1.347× |
| Direct immutable single-rule field (candidate) | 9.114 ns | 10.302 ns | 0.885× |

The paired candidate interval and code output were 9.114 ± 0.364 ns and 716 B, versus 10.302 ± 0.187 ns and 694 B for the control; both measured 0 B allocated. The candidate is retained as a narrowly scoped optimization. The control's absolute time moved substantially between sessions (7.364 ns to 10.302 ns), so this is not presented as a controlled absolute speedup claim. The ratio within each invocation run is more informative, but the workload is still a powersave shared host. Full details are in `benchmark-artifacts/m06-single-field-candidate/` and the raw BDN logs.

## Full invocation diagnostic

Before the direct-field change, the exact-source BDN DefaultJob produced handwritten 6.001 ns, `Comparer<T>.Create` 7.986 ns, typed DynamicComparer 11.448 ns, legacy array dispatch 10.537 ns, dynamic path 15.932 ns, and naive reflection 40.722 ns. Reflection allocated 48 B per invocation; all comparer-based paths allocated 0 B. This is retained as a pre-change diagnostic because the candidate was measured in a separate paired MediumRun, not the same DefaultJob. The candidate's affected invocation ShortRun is retained separately; its confidence intervals are broad.

## Sorting history

The preserved five-size randomized MediumRun is a historical baseline from 2026-12-01. It is not directly compared as a before/after result to the current worktree because machine load and CPU frequency were not controlled. It remains useful to describe scale and relative costs for that specific two-key dataset. See `final-medium-run-2026-12-01.md` and the current-source sort artifacts for reproducible methodology details.

## Long-pipeline construction

Both reports use the same BDN ShortRun setup, machine, and 1/2/4/10/100/1,000 rule cases. The former representation copied the entire accumulated array for each `ThenBy`; the replacement holds immutable composition nodes and flattens once on first comparison.

| Rules | Array-copy typed construction | Immutable-node typed construction | Allocation before → after |
|---:|---:|---:|---:|
| 1 | 44.400 ns | 42.896 ns | 176 B → 192 B |
| 2 | 235.891 ns | 100.786 ns | 488 B → 440 B |
| 4 | 575.331 ns | 206.627 ns | 1,136 B → 936 B |
| 10 | 1.807 us | 523.544 ns | 3,272 B → 2,424 B |
| 100 | 24.622 us | 5.404 us | 69,872 B → 24,744 B |
| 1,000 | 760.083 us | 66.535 us | 4,299,872 B → 247,944 B |

At 1,000 rules the measured allocation fell by 94.2%, and measured construction time was 11.4× lower. BDN's three-iteration timing uncertainty is broad for some points; the scaling/allocation result supports linear rather than repeated-prefix copying. The first comparison now materializes and caches the flat rule array; hot comparisons measured after warm-up remain allocation-free. Concurrent first-use may build competing temporary arrays before one is published; correctness is safe, though that rare race can temporarily increase allocation.
