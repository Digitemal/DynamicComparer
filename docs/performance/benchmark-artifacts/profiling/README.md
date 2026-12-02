# EventPipe profile evidence

The trace was captured with Microsoft `dotnet-trace` 10.0.750501 installed in `/tmp/dynamiccomparer-tools` (not globally). The .NET 10 Release workload ran 50,000,000 typed and then 50,000,000 dynamic composite comparisons over identical preconstructed objects, with cached comparers and a returned checksum.

Command:

```bash
/tmp/dynamiccomparer-tools/dotnet-trace collect \
  --profile dotnet-sampled-thread-time \
  --output docs/performance/benchmark-artifacts/profiling/comparison-workload.nettrace \
  -- dotnet tools/Digitemal.DynamicComparer.Tools/bin/Release/net10.0/Digitemal.DynamicComparer.Tools.dll profile-workload
```

The profile report is `comparison-workload-topN.txt`. The typed and dynamic loop methods accounted for 45.54% and 49.85% of exclusive sampled time respectively. The trace included class initialization because sampling began at process start; expression compilation/resolver work appears only in those initialization frames, not as a hot comparison frame. This sampled trace does not provide hardware counter values and should not be treated as a precise throughput benchmark. The paired BDN reports remain the timing evidence.
