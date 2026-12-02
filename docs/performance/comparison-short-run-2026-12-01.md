```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                  | Mean         | Error      | StdDev     | Ratio  | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------ |-------------:|-----------:|-----------:|-------:|--------:|-------:|----------:|------------:|
| Handwritten             |     5.853 ns |   9.791 ns |  0.5367 ns |   1.01 |    0.11 |      - |         - |          NA |
| ComparerCreate          |     8.414 ns |  12.536 ns |  0.6872 ns |   1.45 |    0.15 |      - |         - |          NA |
| TypedComparer           |    15.207 ns |   2.311 ns |  0.1267 ns |   2.61 |    0.21 |      - |         - |          NA |
| DynamicComparer         |    19.455 ns |  26.330 ns |  1.4432 ns |   3.34 |    0.34 |      - |         - |          NA |
| NaiveReflection         |    41.195 ns |  38.496 ns |  2.1101 ns |   7.08 |    0.64 | 0.0076 |      48 B |          NA |
| TypedConstruction       |    48.221 ns |  52.110 ns |  2.8563 ns |   8.28 |    0.78 | 0.0268 |     168 B |          NA |
| WarmDynamicConstruction | 1,196.922 ns | 921.556 ns | 50.5136 ns | 205.64 |   17.97 | 0.0725 |     464 B |          NA |
