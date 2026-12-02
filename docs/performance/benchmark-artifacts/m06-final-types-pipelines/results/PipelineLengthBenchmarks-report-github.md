```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                          | RuleCount | Mean             | Error           | StdDev         | Gen0     | Gen1     | Allocated |
|-------------------------------- |---------- |-----------------:|----------------:|---------------:|---------:|---------:|----------:|
| **CompareEqualKeysThroughAllRules** | **1**         |         **5.080 ns** |       **8.8709 ns** |      **0.4862 ns** |        **-** |        **-** |         **-** |
| CompareDifferentAtFirstRule     | 1         |         5.067 ns |       2.6670 ns |      0.1462 ns |        - |        - |         - |
| TypedConstruction               | 1         |        44.400 ns |       6.0001 ns |      0.3289 ns |   0.0280 |        - |     176 B |
| RuntimeRuleConstruction         | 1         |     1,372.951 ns |   3,508.2176 ns |    192.2972 ns |   0.1011 |        - |     640 B |
| **CompareEqualKeysThroughAllRules** | **2**         |        **16.332 ns** |       **3.6347 ns** |      **0.1992 ns** |        **-** |        **-** |         **-** |
| CompareDifferentAtFirstRule     | 2         |         6.962 ns |       8.2131 ns |      0.4502 ns |        - |        - |         - |
| TypedConstruction               | 2         |       235.891 ns |      31.9229 ns |      1.7498 ns |   0.0777 |        - |     488 B |
| RuntimeRuleConstruction         | 2         |     2,448.396 ns |     793.4302 ns |     43.4906 ns |   0.1793 |        - |    1136 B |
| **CompareEqualKeysThroughAllRules** | **4**         |        **25.295 ns** |      **19.0544 ns** |      **1.0444 ns** |        **-** |        **-** |         **-** |
| CompareDifferentAtFirstRule     | 4         |         6.875 ns |       7.3818 ns |      0.4046 ns |        - |        - |         - |
| TypedConstruction               | 4         |       575.331 ns |     231.2531 ns |     12.6758 ns |   0.1802 |        - |    1136 B |
| RuntimeRuleConstruction         | 4         |     4,754.045 ns |   1,047.1279 ns |     57.3966 ns |   0.3357 |        - |    2128 B |
| **CompareEqualKeysThroughAllRules** | **10**        |        **47.690 ns** |       **0.8399 ns** |      **0.0460 ns** |        **-** |        **-** |         **-** |
| CompareDifferentAtFirstRule     | 10        |         6.630 ns |       5.8102 ns |      0.3185 ns |        - |        - |         - |
| TypedConstruction               | 10        |     1,806.720 ns |     799.4632 ns |     43.8213 ns |   0.5207 |        - |    3272 B |
| RuntimeRuleConstruction         | 10        |    12,182.129 ns |   3,281.8870 ns |    179.8913 ns |   0.8087 |        - |    5104 B |
| **CompareEqualKeysThroughAllRules** | **100**       |       **428.088 ns** |     **107.7065 ns** |      **5.9038 ns** |        **-** |        **-** |         **-** |
| CompareDifferentAtFirstRule     | 100       |         6.667 ns |       1.8327 ns |      0.1005 ns |        - |        - |         - |
| TypedConstruction               | 100       |    24,622.369 ns |   6,224.4051 ns |    341.1806 ns |  11.1084 |   0.2747 |   69872 B |
| RuntimeRuleConstruction         | 100       |   116,178.214 ns |  87,069.9487 ns |  4,772.5977 ns |   7.8125 |   0.2441 |   49744 B |
| **CompareEqualKeysThroughAllRules** | **1000**      |     **4,186.028 ns** |   **3,146.1039 ns** |    **172.4486 ns** |        **-** |        **-** |         **-** |
| CompareDifferentAtFirstRule     | 1000      |         6.085 ns |       2.2350 ns |      0.1225 ns |        - |        - |         - |
| TypedConstruction               | 1000      |   760,083.254 ns | 481,397.9093 ns | 26,387.0439 ns | 684.5703 | 167.9688 | 4299872 B |
| RuntimeRuleConstruction         | 1000      | 1,271,238.836 ns | 705,878.8503 ns | 38,691.6018 ns |  78.1250 |  23.4375 |  496144 B |
