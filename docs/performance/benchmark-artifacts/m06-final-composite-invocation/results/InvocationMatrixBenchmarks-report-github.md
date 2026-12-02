```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                   | Mean      | Error      | StdDev    | Gen0   | Allocated |
|------------------------- |----------:|-----------:|----------:|-------:|----------:|
| TypedInteger             |  4.922 ns |  1.4659 ns | 0.0804 ns |      - |         - |
| TypedComposite           |  5.996 ns |  1.2077 ns | 0.0662 ns |      - |         - |
| DynamicInteger           |  9.097 ns |  6.8617 ns | 0.3761 ns |      - |         - |
| DynamicNested            | 10.259 ns |  0.7517 ns | 0.0412 ns |      - |         - |
| DynamicComposite         | 10.859 ns |  3.5558 ns | 0.1949 ns |      - |         - |
| NaiveReflectionComposite | 82.380 ns | 38.7210 ns | 2.1224 ns | 0.0076 |      48 B |
