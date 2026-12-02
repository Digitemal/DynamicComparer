```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  InvocationCount=1  IterationCount=3  
LaunchCount=1  UnrollFactor=1  WarmupCount=3  

```
| Method             | Count | Distribution   | Mean      | Error       | StdDev    | Ratio | RatioSD | Gen0      | Allocated | Alloc Ratio |
|------------------- |------ |--------------- |----------:|------------:|----------:|------:|--------:|----------:|----------:|------------:|
| **HandwrittenSort**    | **10000** | **Random**         |  **3.080 ms** |   **1.6881 ms** | **0.0925 ms** |  **1.00** |    **0.04** |         **-** |      **64 B** |        **1.00** |
| ComparerCreateSort | 10000 | Random         |  3.384 ms |   3.8137 ms | 0.2090 ms |  1.10 |    0.07 |         - |      64 B |        1.00 |
| TypedSort          | 10000 | Random         |  9.297 ms |   3.6484 ms | 0.2000 ms |  3.02 |    0.10 |         - |      64 B |        1.00 |
| DynamicSort        | 10000 | Random         | 10.310 ms |   3.5603 ms | 0.1952 ms |  3.35 |    0.10 |         - |      64 B |        1.00 |
| CompositeSort      | 10000 | Random         | 10.286 ms |   2.0682 ms | 0.1134 ms |  3.34 |    0.09 |         - |      64 B |        1.00 |
| ReflectionSort     | 10000 | Random         | 15.442 ms |   7.3048 ms | 0.4004 ms |  5.02 |    0.17 | 1000.0000 | 7026928 B |  109,795.75 |
| LinqOrderBy        | 10000 | Random         |  3.037 ms |   0.5055 ms | 0.0277 ms |  0.99 |    0.03 |         - |  360472 B |    5,632.38 |
|                    |       |                |           |             |           |       |         |           |           |             |
| **HandwrittenSort**    | **10000** | **Sorted**         |  **1.227 ms** |   **0.1560 ms** | **0.0085 ms** |  **1.00** |    **0.01** |         **-** |      **64 B** |        **1.00** |
| ComparerCreateSort | 10000 | Sorted         |  1.320 ms |   0.4023 ms | 0.0221 ms |  1.08 |    0.02 |         - |      64 B |        1.00 |
| TypedSort          | 10000 | Sorted         |  5.855 ms |   0.4590 ms | 0.0252 ms |  4.77 |    0.03 |         - |      64 B |        1.00 |
| DynamicSort        | 10000 | Sorted         |  6.563 ms |   3.2864 ms | 0.1801 ms |  5.35 |    0.13 |         - |      64 B |        1.00 |
| CompositeSort      | 10000 | Sorted         |  6.535 ms |   3.2198 ms | 0.1765 ms |  5.33 |    0.13 |         - |      64 B |        1.00 |
| ReflectionSort     | 10000 | Sorted         |  9.254 ms |   9.4483 ms | 0.5179 ms |  7.54 |    0.37 |         - | 5231392 B |   81,740.50 |
| LinqOrderBy        | 10000 | Sorted         |  1.554 ms |   0.0506 ms | 0.0028 ms |  1.27 |    0.01 |         - |  360472 B |    5,632.38 |
|                    |       |                |           |             |           |       |         |           |           |             |
| **HandwrittenSort**    | **10000** | **ReverseSorted**  |  **2.048 ms** |   **1.2554 ms** | **0.0688 ms** |  **1.00** |    **0.04** |         **-** |      **64 B** |        **1.00** |
| ComparerCreateSort | 10000 | ReverseSorted  |  2.349 ms |   0.1376 ms | 0.0075 ms |  1.15 |    0.03 |         - |      64 B |        1.00 |
| TypedSort          | 10000 | ReverseSorted  | 10.579 ms |   0.4182 ms | 0.0229 ms |  5.17 |    0.15 |         - |      64 B |        1.00 |
| DynamicSort        | 10000 | ReverseSorted  | 10.257 ms |   4.2660 ms | 0.2338 ms |  5.01 |    0.18 |         - |      64 B |        1.00 |
| CompositeSort      | 10000 | ReverseSorted  | 10.500 ms |   4.2495 ms | 0.2329 ms |  5.13 |    0.18 |         - |      64 B |        1.00 |
| ReflectionSort     | 10000 | ReverseSorted  | 18.925 ms | 106.1474 ms | 5.8183 ms |  9.25 |    2.48 | 1000.0000 | 8710432 B |  136,100.50 |
| LinqOrderBy        | 10000 | ReverseSorted  |  2.394 ms |   0.2377 ms | 0.0130 ms |  1.17 |    0.03 |         - |  360472 B |    5,632.38 |
|                    |       |                |           |             |           |       |         |           |           |             |
| **HandwrittenSort**    | **10000** | **DuplicateHeavy** |  **4.535 ms** |   **3.3586 ms** | **0.1841 ms** |  **1.00** |    **0.05** |         **-** |      **64 B** |        **1.00** |
| ComparerCreateSort | 10000 | DuplicateHeavy |  4.625 ms |   2.6078 ms | 0.1429 ms |  1.02 |    0.05 |         - |      64 B |        1.00 |
| TypedSort          | 10000 | DuplicateHeavy | 17.718 ms |  19.1323 ms | 1.0487 ms |  3.91 |    0.24 |         - |      64 B |        1.00 |
| DynamicSort        | 10000 | DuplicateHeavy | 35.031 ms |  90.3507 ms | 4.9524 ms |  7.73 |    0.99 |         - |      64 B |        1.00 |
| CompositeSort      | 10000 | DuplicateHeavy | 31.785 ms |  10.6264 ms | 0.5825 ms |  7.02 |    0.28 |         - |      64 B |        1.00 |
| ReflectionSort     | 10000 | DuplicateHeavy | 42.899 ms |  30.6095 ms | 1.6778 ms |  9.47 |    0.47 | 1000.0000 | 6829696 B |  106,714.00 |
| LinqOrderBy        | 10000 | DuplicateHeavy |  4.974 ms |   4.6600 ms | 0.2554 ms |  1.10 |    0.06 |         - |  360472 B |    5,632.38 |
|                    |       |                |           |             |           |       |         |           |           |             |
| **HandwrittenSort**    | **10000** | **NullContaining** |  **2.445 ms** |   **0.7748 ms** | **0.0425 ms** |  **1.00** |    **0.02** |         **-** |      **64 B** |        **1.00** |
| ComparerCreateSort | 10000 | NullContaining |  2.690 ms |   0.1594 ms | 0.0087 ms |  1.10 |    0.02 |         - |      64 B |        1.00 |
| TypedSort          | 10000 | NullContaining |  9.756 ms |  18.2444 ms | 1.0000 ms |  3.99 |    0.36 |         - |      64 B |        1.00 |
| DynamicSort        | 10000 | NullContaining |  8.864 ms |  13.0903 ms | 0.7175 ms |  3.63 |    0.26 |         - |      64 B |        1.00 |
| CompositeSort      | 10000 | NullContaining |  9.151 ms |   4.1630 ms | 0.2282 ms |  3.74 |    0.10 |         - |      64 B |        1.00 |
| ReflectionSort     | 10000 | NullContaining | 15.191 ms |   4.1740 ms | 0.2288 ms |  6.21 |    0.12 |         - | 5751376 B |   89,865.25 |
| LinqOrderBy        | 10000 | NullContaining |  3.029 ms |   2.7815 ms | 0.1525 ms |  1.24 |    0.06 |         - |  360472 B |    5,632.38 |
