```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]    : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  MediumRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=MediumRun  InvocationCount=1  IterationCount=15  
LaunchCount=2  UnrollFactor=1  WarmupCount=10  

```
| Method             | Count | Distribution   | Mean      | Error     | StdDev    | Median    | Allocated |
|------------------- |------ |--------------- |----------:|----------:|----------:|----------:|----------:|
| **ComparerCreateSort** | **10000** | **Random**         |  **3.195 ms** | **0.0692 ms** | **0.0924 ms** |  **3.192 ms** |      **64 B** |
| TypedSort          | 10000 | Random         |  3.562 ms | 0.6536 ms | 0.9374 ms |  3.516 ms |      64 B |
| DynamicSort        | 10000 | Random         | 12.508 ms | 4.8957 ms | 7.1761 ms |  9.223 ms |      64 B |
| LinqOrderBy        | 10000 | Random         |  2.902 ms | 0.0696 ms | 0.0976 ms |  2.888 ms |  360472 B |
| **ComparerCreateSort** | **10000** | **Sorted**         |  **1.316 ms** | **0.0377 ms** | **0.0529 ms** |  **1.309 ms** |      **64 B** |
| TypedSort          | 10000 | Sorted         |  6.034 ms | 0.2284 ms | 0.3126 ms |  5.985 ms |      64 B |
| DynamicSort        | 10000 | Sorted         |  7.008 ms | 0.8242 ms | 1.1282 ms |  6.695 ms |      64 B |
| LinqOrderBy        | 10000 | Sorted         |  1.499 ms | 0.0361 ms | 0.0541 ms |  1.490 ms |  360472 B |
| **ComparerCreateSort** | **10000** | **ReverseSorted**  |  **2.334 ms** | **0.0501 ms** | **0.0719 ms** |  **2.355 ms** |      **64 B** |
| TypedSort          | 10000 | ReverseSorted  |  4.764 ms | 1.4431 ms | 2.0231 ms |  4.272 ms |      64 B |
| DynamicSort        | 10000 | ReverseSorted  |  3.061 ms | 0.7099 ms | 1.0182 ms |  2.449 ms |      64 B |
| LinqOrderBy        | 10000 | ReverseSorted  |  2.445 ms | 0.2057 ms | 0.2815 ms |  2.335 ms |  360472 B |
| **ComparerCreateSort** | **10000** | **DuplicateHeavy** |  **4.693 ms** | **0.1142 ms** | **0.1524 ms** |  **4.622 ms** |      **64 B** |
| TypedSort          | 10000 | DuplicateHeavy |  4.800 ms | 0.4834 ms | 0.6932 ms |  4.522 ms |      64 B |
| DynamicSort        | 10000 | DuplicateHeavy | 14.691 ms | 1.9804 ms | 2.7763 ms | 13.448 ms |      64 B |
| LinqOrderBy        | 10000 | DuplicateHeavy |  4.785 ms | 0.1191 ms | 0.1670 ms |  4.774 ms |  360472 B |
| **ComparerCreateSort** | **10000** | **NullContaining** |  **2.608 ms** | **0.0400 ms** | **0.0560 ms** |  **2.621 ms** |      **64 B** |
| TypedSort          | 10000 | NullContaining |  4.906 ms | 1.9415 ms | 2.6576 ms |  2.973 ms |      64 B |
| DynamicSort        | 10000 | NullContaining |  9.558 ms | 6.1938 ms | 9.0788 ms |  4.704 ms |      64 B |
| LinqOrderBy        | 10000 | NullContaining |  2.904 ms | 0.1153 ms | 0.1617 ms |  2.878 ms |  360472 B |
