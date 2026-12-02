```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                       | Mean         | Error        | StdDev     | Ratio  | RatioSD | Gen0   | Code Size | Allocated | Alloc Ratio |
|----------------------------- |-------------:|-------------:|-----------:|-------:|--------:|-------:|----------:|----------:|------------:|
| Handwritten                  |     6.150 ns |     7.610 ns |  0.4171 ns |   1.00 |    0.08 |      - |     168 B |         - |          NA |
| ComparerCreate               |     7.129 ns |     3.398 ns |  0.1863 ns |   1.16 |    0.08 |      - |     260 B |         - |          NA |
| TypedComparer                |     8.566 ns |     2.057 ns |  0.1127 ns |   1.40 |    0.09 |      - |   1,041 B |         - |          NA |
| LegacyArrayDispatch          |     9.760 ns |     8.199 ns |  0.4494 ns |   1.59 |    0.12 |      - |     694 B |         - |          NA |
| DynamicComparer              |    14.487 ns |     9.548 ns |  0.5234 ns |   2.36 |    0.16 |      - |     309 B |         - |          NA |
| NaiveReflection              |    38.590 ns |    60.693 ns |  3.3268 ns |   6.29 |    0.61 | 0.0076 |   5,213 B |      48 B |          NA |
| TypedConstruction            |    43.017 ns |    12.808 ns |  0.7021 ns |   7.02 |    0.44 | 0.0306 |     947 B |     192 B |          NA |
| TypedCompositeConstruction   |    90.538 ns |    21.108 ns |  1.1570 ns |  14.77 |    0.91 | 0.0701 |   1,385 B |     440 B |          NA |
| WarmDynamicConstruction      | 1,095.968 ns |   172.925 ns |  9.4786 ns | 178.77 |   10.97 | 0.0763 |  28,195 B |     488 B |          NA |
| DynamicCompositeConstruction | 2,231.134 ns | 1,034.632 ns | 56.7117 ns | 363.93 |   23.56 | 0.1640 |  28,233 B |    1032 B |          NA |
| ComparerCreateConstruction   |     9.253 ns |     3.309 ns |  0.1814 ns |   1.51 |    0.10 | 0.0038 |     213 B |      24 B |          NA |
| HandwrittenConstruction      |     7.067 ns |     4.479 ns |  0.2455 ns |   1.15 |    0.08 | 0.0038 |      22 B |      24 B |          NA |
