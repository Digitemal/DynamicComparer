# Release procedure

1. Complete CI and review changes on the authorized release branch.
2. Ensure environment `release` is protected and NuGet variable `NUGET_USER` is configured.
3. Create and push a SemVer tag such as `v1.0.0` or `v0.2.0-alpha.1` from that branch.
4. Inspect release validation artifacts and both registry verification jobs.
5. GitHub Release creation follows successful registry verification. Never reuse a version for different bits.

Local build: `dotnet pack src/Digitemal.DynamicComparer/Digitemal.DynamicComparer.csproj -c Release -o artifacts/packages`.
