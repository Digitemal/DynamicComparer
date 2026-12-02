```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                   | Mean      | Error     | StdDev    | Gen0   | Allocated |
|------------------------- |----------:|----------:|----------:|-------:|----------:|
| TypedInteger             |  6.696 ns | 10.769 ns | 0.5903 ns |      - |         - |
| TypedComposite           |  7.529 ns |  8.614 ns | 0.4722 ns |      - |         - |
| DynamicInteger           |  9.940 ns |  2.808 ns | 0.1539 ns |      - |         - |
| DynamicNested            | 10.038 ns |  2.071 ns | 0.1135 ns |      - |         - |
| DynamicComposite         | 11.513 ns |  4.779 ns | 0.2619 ns |      - |         - |
| NaiveReflectionComposite | 73.180 ns | 20.789 ns | 1.1395 ns | 0.0076 |      48 B |
