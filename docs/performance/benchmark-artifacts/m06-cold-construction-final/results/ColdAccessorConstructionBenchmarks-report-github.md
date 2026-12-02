```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  Job-XWYGSD : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

InvocationCount=1  IterationCount=12  LaunchCount=3  
RunStrategy=ColdStart  UnrollFactor=1  WarmupCount=0  

```
| Method                         | Mean     | Error    | StdDev   | Allocated |
|------------------------------- |---------:|---------:|---------:|----------:|
| ColdNestedAccessorConstruction | 747.4 μs | 105.7 μs | 176.7 μs |  24.08 KB |
