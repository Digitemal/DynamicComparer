# Hosted CI acceptance

## Successful acceptance run

- Repository: `Digitemal/DynamicComparer`
- Branch: `develop`
- Implementation commit: `15141412b23e3cf0828444819b0a8d24cb96fbb7`
- Workflow: [CI](https://github.com/Digitemal/DynamicComparer/actions/workflows/ci.yml)
- Run: [46810193286](https://github.com/Digitemal/DynamicComparer/actions/runs/46810193286)
- Trigger: push
- Conclusion: **success**; total duration 1m 41s.

Hosted jobs reported complete successfully:

| Job | Runner | Result | Hosted artifact |
|---|---|---|---|
| `verify (ubuntu-latest)` | Ubuntu Linux | success | `test-and-package-ubuntu-latest`, SHA-256 `aacf3a8d8e1f85009fa42da5dfc7d4c1d600dc7a0d38972d04a5330c5ac83ae8` |
| `verify (windows-latest)` | Windows | success | `test-and-package-windows-latest`, SHA-256 `9bc170552257b9ac6f7d6e378e810031c1dc507c0bb2c81b57e420dc72e888e4` |
| `verify (macos-latest)` | macOS | success | `test-and-package-macos-latest`, SHA-256 `0baee05765672cc13254a82de036400b6373e03d03c36c68089707ec1c03947d` |
| `aot` | Ubuntu Linux x64 | success | Native AOT and trimmed applications were executed by their job steps |

Each verify job runs restore, format verification, Release build, xUnit, API validation, package generation and validation, net10 package consumer, net8 package consumer, and netstandard2.0 asset consumer. The CI matrix requests .NET SDK/runtime lines `8.0.x` and `10.0.x`; the failed diagnostic build from the same setup reported SDK `10.0.404`. Windows .NET Framework 4.8 is not configured in this workflow and is not claimed as hosted-verified. The netstandard2.0 consumer is exercised by the matrix's net10 runner.

GitHub's public run page reports the successful run and the three hosted artifact names, sizes, and digests. Artifact and log downloads were attempted through the unauthenticated REST API and returned HTTP 403, `Must have admin rights to Repository`; this environment has no `gh` executable or authenticated Actions API session. Therefore the hosted artifacts' contents and exact per-job test totals were not downloaded. The CI test step passed on all three operating systems; the independently verified local test total remains 40 passed, 0 failed, 0 skipped. Repository-admin access to Actions logs/artifacts is required to download the hosted evidence archives.

## Source Link from committed source

A separate local package build with `CI=true` from the exact implementation commit above produced Source Link mapping:

```text
/_/* -> https://raw.githubusercontent.com/Digitemal/DynamicComparer/15141412b23e3cf0828444819b0a8d24cb96fbb7/*
```

The symbol package validator found Source Link and embedded-source records in all three target-framework PDBs. The mapped `src/Digitemal.DynamicComparer/DynamicComparer.cs` document was fetched from that raw GitHub commit and compared byte-for-byte with the committed worktree file; it matched. This verifies mapped-source availability for the committed implementation source. The hosted run's own package artifacts were not downloadable in this API session, so no claim is made that those archived PDB bytes were inspected directly.

## Corrective hosted runs

Two failed runs were repaired before the successful run:

| Commit | Run | Failure | Correction |
|---|---|---|---|
| `7e9aac5699f32ac14742698f507ecbecfd2b0057` | [46809138628](https://github.com/Digitemal/DynamicComparer/actions/runs/46809138628) | All jobs failed during setup: GitHub could not resolve the `actions/setup-dotnet` SHA. | Pinned CI, performance, and release workflows to the verified official v6.1.0 upstream commit. |
| `26c3baa297d9edcbaaeea83d7e50267aded2d625` | [46809337762](https://github.com/Digitemal/DynamicComparer/actions/runs/46809337762) | All three OS builds could not copy the collectible test model from Release; the helper project had been built in Debug. AOT passed. | Added the non-packable helper project to the SLNX so solution configuration builds the correct target output, and passed the parent configuration through its project reference. |
| `15141412b23e3cf0828444819b0a8d24cb96fbb7` | [46810193286](https://github.com/Digitemal/DynamicComparer/actions/runs/46810193286) | All matrix jobs and AOT passed. | Final hosted acceptance. |

After release preflight found that the `github-release` job still contained the invalid setup-dotnet SHA, that pin was corrected in commit `40f9730466defb10666da4d87d4a68a11462687e`. The latest cross-platform CI run, [46814518959](https://github.com/Digitemal/DynamicComparer/actions/runs/46814518959), passed on `develop` for that exact revision: all three verify jobs and AOT succeeded. This correction only changes release workflow action resolution; it does not change library behavior.

## First-release preflight status

The remote `main` remains at `0fb41b0455422661340fb1b976ec73b5ffe78d21`; `develop` is now at `40f9730466defb10666da4d87d4a68a11462687e`. No PR, merge, release tag, package publication, or GitHub Release was created. The local environment has GitHub SSH write access as `sowailem`, but no `gh` CLI, OAuth/API credential, or authenticated Actions/repository-settings access. GitHub REST branch-protection lookup returned HTTP 401. The protected-branch requirements, review requirement, `release` environment reviewers, repository variable `NUGET_USER`, and NuGet Trusted Publishing policy therefore could not be inspected or confirmed. This release remains gated pending owner/API-admin configuration and review access.

Anonymous registry checks: NuGet.org exact version endpoint returned 404; GitHub Packages NuGet feed returned 401; public GitHub Release lookup for the tag returned 404. No existing tag was found. These results do not verify authenticated package ownership or private package state. Do not create a tag or publish until the owner confirms Trusted Publishing, the exact NuGet username, environment protection, and GitHub Packages permissions/visibility, and the implementation has been merged to `main` with required reviews and CI.

## Authenticated first-release resume (2026-12-02)

GitHub CLI authentication was available as `sowailem`. Run [46815282576](https://github.com/Digitemal/DynamicComparer/actions/runs/46815282576) artifacts were downloaded; each OS TRX set reports 40 passed, 0 failed, 0 skipped (33 behavior, 1 API, 1 compatibility, 1 package, 4 concurrency/cache). The AOT job log shows `PublishAot=true` and linked trim publish both executed successfully.

PR [#1](https://github.com/Digitemal/DynamicComparer/pull/1) merged to `main` as `0cba9bceb0332fa943d31809c2a0394e1a3e474f`. PR run [46817867999](https://github.com/Digitemal/DynamicComparer/actions/runs/46817867999) and main run [46818198144](https://github.com/Digitemal/DynamicComparer/actions/runs/46818198144) passed all verify/AOT jobs. Authenticated main-run artifacts were downloaded. Main Ubuntu package: 46,939 bytes, SHA-256 `36d319697f8e100585893ca5d412fb2acfd194f6f82db4666f6a0ba28ccb5275`; symbol package: 31,904 bytes, SHA-256 `2cbdf08915f9e4023cd1f0b07ada5778678e3efd457bcf1469e27175ce51d889`. The C# validators passed for package and symbols. PDB Source Link maps to merge commit `0cba9bceb0332fa943d31809c2a0394e1a3e474f`; mapped `DynamicComparer.cs` fetched from raw GitHub matches the committed file byte-for-byte (SHA-256 `390d1c89dca0d60a67f8258f85482c95af54d3c5e209562d4e94034ef454ac3b`).

Authenticated release configuration inspection shows repository variable `NUGET_USER=Digitemal`; GitHub environment `release` has no protection rules or deployment branch policy. The NuGet Trusted Publishing policy is account-side and could not be inspected through GitHub. GitHub Packages API reports no existing package. No release tag, OIDC login, publication, or GitHub Release was attempted. This supersedes the earlier unauthenticated preflight status above.

## Final release workflow acceptance (2026-12-02)

Recovery run [46826451084](https://github.com/Digitemal/DynamicComparer/actions/runs/46826451084) completed successfully. Its four jobs passed: `validate` (original artifact downloaded, checksum/package/source identity verified, no rebuild), `nuget` (existing registry payload matched and availability passed), `github-packages` (existing registry payload matched and availability passed), and `github-release` (prerelease created from original artifact). The run used `main` commit `df60a395985eda4dc864937df55b23372c6d4adb` for the corrected recovery workflow and validated release tag source commit `f19bb1622c6d6ca10f567b97082b3863da882133`.

NuGet OIDC authentication and original NuGet package/symbol uploads are evidenced in original tag run [46821128603](https://github.com/Digitemal/DynamicComparer/actions/runs/46821128603). Recovery confirmed the published nupkg payload matched the original validated artifact (excluding registry-added signatures), and GitHub Packages made the corresponding identity comparison. Release assets are available at [the GitHub prerelease](https://github.com/Digitemal/DynamicComparer/releases/tag/v0.1.0-alpha.1). NuGet symbol upload was accepted; external symbol-server retrieval was not independently verified because the probe returned HTTP 403.

Public NuGet consumers passed on actual .NET 8.0.34 and .NET 10.0.15 runtimes. They exercised typed custom-comparer ordering, dynamic nested property paths, and runtime composite ordering.
