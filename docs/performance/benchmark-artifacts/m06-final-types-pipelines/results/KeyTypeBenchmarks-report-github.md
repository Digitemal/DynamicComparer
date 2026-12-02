```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                         | Mean      | Error     | StdDev    | Allocated |
|------------------------------- |----------:|----------:|----------:|----------:|
| TypedDecimal                   | 12.207 ns |  6.164 ns | 0.3379 ns |         - |
| TypedOrdinalIgnoreCaseString   | 11.172 ns |  2.824 ns | 0.1548 ns |         - |
| TypedNullableInteger           |  6.650 ns | 12.379 ns | 0.6786 ns |         - |
| TypedCustomComparable          |  4.909 ns |  1.054 ns | 0.0578 ns |         - |
| DynamicDecimal                 | 24.142 ns |  4.939 ns | 0.2707 ns |         - |
| DynamicOrdinalIgnoreCaseString | 18.031 ns |  9.637 ns | 0.5282 ns |         - |
| DynamicNullableInteger         | 15.262 ns |  2.757 ns | 0.1511 ns |         - |
| DynamicCustomComparable        | 12.960 ns |  7.786 ns | 0.4268 ns |         - |
