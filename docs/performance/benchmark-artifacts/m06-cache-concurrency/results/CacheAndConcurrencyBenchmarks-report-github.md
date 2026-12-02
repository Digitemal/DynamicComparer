```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                              | Mean         | Error       | StdDev     | Gen0   | Allocated |
|------------------------------------ |-------------:|------------:|-----------:|-------:|----------:|
| WarmCacheHit                        |  1,226.76 ns |   373.39 ns |  20.467 ns | 0.0763 |     488 B |
| WarmNestedCacheHit                  |  1,475.69 ns | 7,763.16 ns | 425.525 ns | 0.0763 |     488 B |
| SharedComparerInvocation            |     11.68 ns |    23.32 ns |   1.278 ns |      - |         - |
| ConcurrentSharedComparison          |  8,165.15 ns | 2,031.00 ns | 111.326 ns | 0.4425 |    2799 B |
| ConcurrentSamePathConstruction      | 11,464.27 ns | 4,087.00 ns | 224.023 ns | 1.0681 |    6752 B |
| ConcurrentDifferentPathConstruction | 11,510.10 ns | 2,620.62 ns | 143.645 ns | 1.0681 |    6743 B |
| ConcurrentDifferentRootConstruction | 11,204.78 ns | 2,435.22 ns | 133.483 ns | 1.0681 |    6739 B |
