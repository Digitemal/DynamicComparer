# Public API specification

- `DynamicComparer.By<T,TKey>` and `ByDescending` construct selector comparers.
- `DynamicComparer<T>.By/ByDescending` accept typed selectors, property paths, and typed property-path comparers.
- `ThenBy/ThenByDescending` return a new immutable comparer; both selector and path variants are available.
- `From(IEnumerable<OrderingRule>)` validates every property path and direction before returning.
- `ComparerExtensions` composes standard `IComparer<T>` implementations through `Reverse`, `Then`, `ThenBy`, and `ThenByDescending`.
- Property-path lookup is case-sensitive. Runtime rule input rejects null/empty rule sequences, null rules, invalid direction and malformed or unresolved paths. Repeated paths are legal.
- Compare zero means ordering equivalence; this is not equality comparison and is not an `IEqualityComparer<T>`.
