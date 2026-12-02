```

BenchmarkDotNet v0.15.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Core i7-9850H CPU 2.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.115
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                          | RuleCount | Mean             | Error          | StdDev         | Median           | Gen0    | Gen1    | Allocated |
|-------------------------------- |---------- |-----------------:|---------------:|---------------:|-----------------:|--------:|--------:|----------:|
| **CompareEqualKeysThroughAllRules** | **1**         |         **5.135 ns** |       **5.453 ns** |      **0.2989 ns** |         **5.220 ns** |       **-** |       **-** |         **-** |
| CompareDifferentAtFirstRule     | 1         |         5.106 ns |       2.290 ns |      0.1255 ns |         5.035 ns |       - |       - |         - |
| TypedConstruction               | 1         |        42.896 ns |      43.706 ns |      2.3957 ns |        42.504 ns |  0.0306 |       - |     192 B |
| RuntimeRuleConstruction         | 1         |     1,299.600 ns |     500.348 ns |     27.4257 ns |     1,308.685 ns |  0.1068 |       - |     672 B |
| **CompareEqualKeysThroughAllRules** | **2**         |        **14.703 ns** |       **4.921 ns** |      **0.2697 ns** |        **14.563 ns** |       **-** |       **-** |         **-** |
| CompareDifferentAtFirstRule     | 2         |         5.609 ns |       6.800 ns |      0.3727 ns |         5.494 ns |       - |       - |         - |
| TypedConstruction               | 2         |       100.786 ns |       7.821 ns |      0.4287 ns |       100.692 ns |  0.0701 |       - |     440 B |
| RuntimeRuleConstruction         | 2         |     2,416.470 ns |   1,774.691 ns |     97.2768 ns |     2,378.881 ns |  0.1869 |       - |    1184 B |
| **CompareEqualKeysThroughAllRules** | **4**         |        **21.980 ns** |      **11.333 ns** |      **0.6212 ns** |        **21.939 ns** |       **-** |       **-** |         **-** |
| CompareDifferentAtFirstRule     | 4         |         5.141 ns |       1.177 ns |      0.0645 ns |         5.105 ns |       - |       - |         - |
| TypedConstruction               | 4         |       206.627 ns |     138.397 ns |      7.5860 ns |       210.004 ns |  0.1490 |       - |     936 B |
| RuntimeRuleConstruction         | 4         |     4,674.979 ns |   2,274.321 ns |    124.6632 ns |     4,643.052 ns |  0.3510 |       - |    2208 B |
| **CompareEqualKeysThroughAllRules** | **10**        |        **43.089 ns** |      **21.310 ns** |      **1.1681 ns** |        **43.469 ns** |       **-** |       **-** |         **-** |
| CompareDifferentAtFirstRule     | 10        |         5.447 ns |       1.155 ns |      0.0633 ns |         5.425 ns |       - |       - |         - |
| TypedConstruction               | 10        |       523.544 ns |     148.072 ns |      8.1163 ns |       521.727 ns |  0.3862 |  0.0010 |    2424 B |
| RuntimeRuleConstruction         | 10        |    10,727.297 ns |   4,418.175 ns |    242.1751 ns |    10,796.434 ns |  0.8392 |       - |    5280 B |
| **CompareEqualKeysThroughAllRules** | **100**       |       **414.887 ns** |     **243.053 ns** |     **13.3225 ns** |       **408.093 ns** |       **-** |       **-** |         **-** |
| CompareDifferentAtFirstRule     | 100       |         8.747 ns |      81.581 ns |      4.4717 ns |         6.311 ns |       - |       - |         - |
| TypedConstruction               | 100       |     5,404.075 ns |   2,531.804 ns |    138.7767 ns |     5,467.035 ns |  3.9444 |  0.1755 |   24744 B |
| RuntimeRuleConstruction         | 100       |   124,939.543 ns |  33,999.046 ns |  1,863.6025 ns |   125,934.475 ns |  8.0566 |  0.2441 |   51360 B |
| **CompareEqualKeysThroughAllRules** | **1000**      |     **4,946.987 ns** |   **4,668.038 ns** |    **255.8709 ns** |     **4,940.140 ns** |       **-** |       **-** |         **-** |
| CompareDifferentAtFirstRule     | 1000      |         5.700 ns |       7.765 ns |      0.4256 ns |         5.616 ns |       - |       - |         - |
| TypedConstruction               | 1000      |    66,535.054 ns |  32,370.374 ns |  1,774.3294 ns |    66,456.654 ns | 39.4287 | 11.8408 |  247944 B |
| RuntimeRuleConstruction         | 1000      | 1,137,929.201 ns | 294,278.866 ns | 16,130.4177 ns | 1,130,137.699 ns | 80.0781 | 19.5313 |  512160 B |
