# Optimization decisions

## Single-rule comparison dispatch

The retained implementation stores an immutable direct reference to the one rule delegate in addition to the pipeline array and uses that field for a single-rule comparison. This avoids indexing the rule array in the hot path while preserving the existing public type and composition model. On the same MediumRun candidate-vs-control process, this measured 9.114 ns (0.364 ns error) against 10.302 ns (0.187 ns error) for the equivalent legacy array-dispatch comparer. The candidate's disassembled method code was 716 B versus 694 B. Both allocated 0 B. A full-source DefaultJob also measured the pre-specialized path at 11.448 ns against its 10.537 ns legacy control; separate cross-run absolute values are not treated as a controlled speedup. The paired result is evidence in favor of the small field specialization, but the host remains a noisy powersave system.

`Compare` is marked `AggressiveInlining`. The full-source DefaultJob reported a 1,059 B typed method before the direct-field change; the direct-field MediumRun candidate emitted 716 B. Separate experiments with a no-inline traversal helper were slower and that helper was rejected. No ascending/descending result negation was introduced; extreme comparison results remain handled by the existing sign-safe reversal logic.

## Dynamic accessor strategy

Property metadata, generic terminal keys, and compiled nested accessors remain construction-time work. The weak-key root-type cache and bounded per-type path set remain unchanged. Dynamic code generation remains annotated; no generated accessor or composite strategy was introduced because existing compiled accessors avoid reflection and cache lookup during `Compare`, and the current evidence did not justify extra AOT, cache growth, exception, or collectible-type lifetime complexity.

## Pipeline strategy

Composition now retains immutable parent/right nodes in O(1) per `ThenBy`; the final pipeline is flattened iteratively and published once with `Interlocked.CompareExchange` on first use. Compare execution then uses the cached flat array and does not recurse. This specifically addresses the measured quadratic copying cost in fluent construction. In ShortRun, construction of a 1,000-rule typed pipeline changed from 760.1 us and 4,299,872 B to 66.5 us and 247,944 B (11.4x lower measured time and 94.2% fewer allocated bytes). The three-measurement timing has broad uncertainty, while the allocation change is direct and consistent with replacing repeated prefix copies by linear retained nodes. The new first comparison pays one-time flattening allocations; benchmark comparison methods warm the comparer before measurement. See `BEFORE-AND-AFTER.md`.

Full traversal and first-rule early exit remain separately benchmarked. At 1,000 rules, the final full-traversal ShortRun measured 4.947 us; early exit measured 5.700 ns. A prior no-inlining helper around the comparison loop reached 3.437 us versus 2.779 us for the earlier flat loop and was rejected. Bulk runtime-rule construction stays iterative.
