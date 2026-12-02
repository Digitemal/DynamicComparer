```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]    : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  MediumRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method              | Mean      | Error     | StdDev    | Code Size | Allocated |
|-------------------- |----------:|----------:|----------:|----------:|----------:|
| TypedComparer       |  9.114 ns | 0.3637 ns | 0.4979 ns |     716 B |         - |
| LegacyArrayDispatch | 10.302 ns | 0.1871 ns | 0.2683 ns |     694 B |         - |
