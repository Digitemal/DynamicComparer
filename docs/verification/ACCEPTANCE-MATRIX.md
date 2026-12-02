# Acceptance matrix — final hardening run

Evidence commands are run from the repository root. `FAILED` means the stated mandatory scope is not satisfied; it must not be interpreted as a passing implementation.

| ID | Requirement | Implementation / executable evidence | Classification |
|---|---|---|---|
| M00-01 | .NET 10, C# 14, SLNX, CPM, source configuration | `dotnet --info`; `DynamicComparer.slnx`; `Directory.Packages.props`; solution restore | VERIFIED |
| M00-02 | Architecture, security, compatibility, publishing contracts and M00–M10 records | `docs/architecture`, `docs/api`, `docs/performance`, `docs/publishing`, `docs/milestones` | VERIFIED |
| M01-01 | Strongly typed rules, values, classes, ascending/descending and custom comparers | `ComparerTests`; Release solution build | VERIFIED |
| M02-01 | Reverse, Then, ThenBy, third-party comparers, flattened long pipelines | `ComparerTests`, `AdvancedSemanticsTests`; 1,000-rule tests | VERIFIED |
| M03-01 | Dynamic and nested property rules, eager validation, runtime From | `ComparerTests`, `AdvancedSemanticsTests`, `PropertyPathResolver` | VERIFIED |
| M00-03 | M00–M03 regression | Prior 39-test M00–M03 regression passed; final post-hardening suite is 40 passed, 0 failed, 0 skipped; 41-entry API baseline unchanged | VERIFIED |
| M04-01 | Root, key, nullable, nested-null and explicit null-placement semantics | `AdvancedSemanticsTests`; main xUnit project, 32 passed | VERIFIED |
| M04-02 | Getter/comparer exception propagation and invalid paths | `AdvancedSemanticsTests`; original exception types asserted | VERIFIED |
| M04-03 | Culture, comparable/custom types, extreme result, reverse and early exit | `AdvancedSemanticsTests` | VERIFIED |
| M04-04 | List, Array, LINQ, sorted collections, PriorityQueue, Span and binary search | `AdvancedSemanticsTests` on net10.0 | VERIFIED |
| M05-01 | API baseline and no public surface drift | `dotnet run --project tools/Digitemal.DynamicComparer.Tools -c Release -- api ...`; 41 entries unchanged | VERIFIED |
| M05-02 | Bounded cache, invalid-input behavior, concurrency and collectible ALC | `CacheHardeningTests`; `ConcurrencyTests`; 4 concurrency tests passed | VERIFIED |
| M05-03 | Comparison laws, immutability and 1,000-rule iteration | `AdvancedSemanticsTests`, `ComparerTests` | VERIFIED |
| M05-04 | Secure property-only resolution, no expression evaluation/nonpublic access | `PropertyPathResolver`; invalid path tests | VERIFIED |
| M06-01 | Zero allocation in measured typed and warm dynamic Compare scenarios | `AllocationAcceptanceTests.Optimized_typed_and_warm_dynamic_compare_calls_do_not_allocate`; 100,000 iterations per measured scenario | VERIFIED |
| M06-02 | .NET 10 Linux x64 Native AOT publish and execute with typed, custom, struct, nullable, reverse, and extension cases | `dotnet publish ... -p:PublishAot=true`; `artifacts/aot-final/Digitemal.DynamicComparer.Aot.Tests` | VERIFIED |
| M06-03 | Separate trimmed publish and execution with same typed acceptance cases | `dotnet publish ... -p:PublishTrimmed=true -p:TrimMode=link -p:SelfContained=true -r linux-x64`; `artifacts/trim-final/...` | VERIFIED |
| M06-04 | Complete benchmark matrix, cold/concurrent cases, alternative distributions, construction and invocation | `dotnet run -c Release --no-build --project benchmarks/Digitemal.DynamicComparer.Benchmarks -- --filter '*SortBenchmarks.ComparerCreateSort' '*SortBenchmarks.TypedSort' '*SortBenchmarks.DynamicSort' '*SortBenchmarks.LinqOrderBy' --job medium`; `--filter '*DistributionSortBenchmarks*' --job short`; final invocation/key/pipeline/cache/cold groups; 12 BDN report groups pass the C# artifact row-count validator | VERIFIED |
| M06-05 | Typed/dynamic profiling, before/after analysis and performance bottlenecks | `dotnet-trace collect --profile dotnet-sampled-thread-time ... profile-workload`; BDN DisassemblyDiagnoser; `docs/performance/BEFORE-AND-AFTER.md`; trace topN shows hot compare loops and construction-time accessor compilation separately | VERIFIED |
| M06-06 | Avoid quadratic immutable pipeline append and verify warmed allocation contract | `PipelineLengthBenchmarks` ShortRun: 1,000-rule typed construction 760.083 us/4,299,872 B → 66.535 us/247,944 B; 40 xUnit tests pass, including 1,000-rule concurrent first-use flatten; allocation test verifies 0 B over named warmed scenarios | VERIFIED |
| M07-01 | Local nupkg/snupkg, package identity, target assets, docs, no runtime dependencies | C# package validator; package inspection; `artifacts/packages-final` | VERIFIED |
| M07-02 | Independent package consumption: net10, net8 runtime, netstandard2.0 asset | `Consumer` (.NET 10); `Net8Consumer` on .NET 8.0.34; `Runner` using netstandard package asset | VERIFIED |
| M07-03 | Source Link structure, embedded sources, committed-source document availability | `CI=true` package generated from `15141412b23e3cf0828444819b0a8d24cb96fbb7`; all 3 PDBs validated; mapped committed source fetched and byte-compared successfully | VERIFIED |
| M07-04 | Workflow syntax, expression/action input static validation | `actionlint` 1.7.12 against `.github/workflows/*.yml`; exit 0 | VERIFIED |
| M07-05 | Release SemVer and package/checksum identity local invariant | C# `release-self-test`, `release-check`; local package/checksum run and workflow SemVer expression passed | VERIFIED |
| M07-06 | Conflicting existing versions must be payload-compared before treating duplicate upload as successful | `release.yml` downloads existing version payloads and compares ZIP payload entries through C# `package-payload-check`; local identical/mismatched package checks passed; actionlint passed | VERIFIED |
| PUB-03 | Verify registry payload identity and retry a partially published version with authenticated registry state | No existing tag/release found; NuGet exact-version anonymous lookup returned 404; GitHub Packages returned 401. Authenticated package state is unknown and no release was attempted | AWAITING OWNER CONFIGURATION |
| HOST-01 | GitHub Actions execution, hosted Linux/Windows/macOS and committed-source Source Link | [CI run 46810193286](https://github.com/Digitemal/DynamicComparer/actions/runs/46810193286), commit `15141412b23e3cf0828444819b0a8d24cb96fbb7`; latest workflow fix [run 46814518959](https://github.com/Digitemal/DynamicComparer/actions/runs/46814518959), commit `40f9730466defb10666da4d87d4a68a11462687e`; all matrix and AOT jobs passed | VERIFIED |
| HOST-02 | Hosted .NET 8 and .NET 10 / Windows .NET Framework 4.8 matrix | Same CI run requests SDK lines 8.0.x and 10.0.x and runs net8 consumer plus netstandard2.0 asset consumer; Windows .NET Framework 4.8 is not configured in the repository workflow and is not claimed | VERIFIED |
| PUB-01 | NuGet Trusted Publishing policy, registry upload and symbol availability | `gh`/authenticated GitHub API unavailable; Trusted Publishing policy, `NUGET_USER`, and release-environment protection could not be inspected; no publish attempted | AWAITING OWNER CONFIGURATION |
| PUB-02 | GitHub Packages permissions/visibility, registry availability and GitHub Release | Anonymous feed returned 401; authenticated package permissions/visibility unavailable; no publish attempted | AWAITING OWNER CONFIGURATION |
| REL-01 | Merge accepted revision into protected `main` after required PR checks/reviews | `main` remains at `0fb41b0455422661340fb1b976ec73b5ffe78d21`; no authenticated PR API/UI available; main branch-protection lookup returned 401 | AWAITING OWNER CONFIGURATION / AUTHENTICATED REVIEW ACCESS |
| FUT-08 | IQueryable / EF Core package | Explicitly out of M00–M07 scope; M08 documentation only | NOT APPLICABLE — future milestone |
| FUT-09 | Source generator package | Explicitly out of M00–M07 scope; M09 documentation only | NOT APPLICABLE — future milestone |
| FUT-10 | Analyzer package | Explicitly out of M00–M07 scope; M10 documentation only | NOT APPLICABLE — future milestone |

## Authenticated release-resume update (2026-12-02)

This update supersedes the earlier preflight statuses above where authentication was previously unavailable. PR #1 merged at `0cba9bceb0332fa943d31809c2a0394e1a3e474f`; PR CI run 46817867999 and main CI run 46818198144 passed all Linux, Windows, macOS, and AOT jobs. Authenticated TRX reports 40 passed, 0 failed, 0 skipped on each OS. Package/symbol artifact and Source Link checks passed on main.

REL-01 is now **VERIFIED**. REL-02/PUB-01 remain **AWAITING OWNER CONFIGURATION**: authenticated GitHub settings show the `release` environment has no protection rules or deployment branch policy, `NUGET_USER=Digitemal`, and GitHub Packages has no package yet. NuGet Trusted Publishing policy is account-side and not verifiable through the GitHub API. No release tag or publication was attempted. See `RELEASE-READINESS.md`.

## Final public-release acceptance (2026-12-02)

This is the authoritative final release state and supersedes the earlier preflight rows/notes above.

| Requirement | Evidence | Result |
|---|---|---|
| PUB-01 | Original release run [46821128603](https://github.com/Digitemal/DynamicComparer/actions/runs/46821128603): NuGet OIDC exchange succeeded and NuGet accepted the `.nupkg` and `.snupkg`; recovery run [46826451084](https://github.com/Digitemal/DynamicComparer/actions/runs/46826451084) verified existing NuGet payload identity and flat-container availability | VERIFIED |
| PUB-02 | Recovery run authenticated to GitHub Packages, compared the existing package payload to the original artifact and verified version availability; unauthenticated package page lists the version | VERIFIED |
| PUB-03 | Recovery downloaded original artifact from `46821128603`; checksums, package metadata, tag/source identity, and both registry payload comparisons passed before duplicate uploads were skipped | VERIFIED |
| REL-02 | Recovery run's `github-release` job created the prerelease and uploaded original `.nupkg`, `.snupkg`, `SHA256SUMS`, and build metadata | VERIFIED |
| CONS-01 | Isolated package consumers restored exact NuGet.org version `0.1.0-alpha.1`; typed custom-comparer, dynamic nested, and runtime composite examples built and ran on .NET 8.0.34 and .NET 10.0.15 | VERIFIED |
| SYM-01 | NuGet accepted symbol upload in the original run; all three portable PDBs and checksums validated in recovery. Independent symbol-server download returned HTTP 403, so indexing/retrieval is not independently verified | Upload VERIFIED; remote retrieval not verified |
| SRC-01 | Release package maps Source Link to commit `f19bb1622c6d6ca10f567b97082b3863da882133`; mapped source file availability and SHA match verified | VERIFIED |
