```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                    | Mean     | Error    | StdDev   | Gen0    | Gen1   | Allocated |
|-------------------------- |---------:|---------:|---------:|--------:|-------:|----------:|
| CacheMissAndEvictionBatch | 12.50 ms | 4.272 ms | 0.234 ms | 77.5194 | 7.7519 | 510.62 KB |
