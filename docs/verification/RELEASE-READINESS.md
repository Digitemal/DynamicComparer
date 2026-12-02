# Release readiness

## Local implementation and artifacts

**READY:** M00–M07 locally actionable acceptance passed, including 40 xUnit tests, the three core target builds, API baseline validation, actual AOT/trimming execution, performance matrix, package checks, and independent package consumers. The public API baseline remains 41 entries and the core package has zero third-party runtime dependencies.

The local development package artifacts are retained under `artifacts/packages-final/`. They were not used for publication.

## Main branch and hosted acceptance

**VERIFIED:** PR [#1](https://github.com/Digitemal/DynamicComparer/pull/1) merged to `main` at `0cba9bceb0332fa943d31809c2a0394e1a3e474f`. [PR CI run 46817867999](https://github.com/Digitemal/DynamicComparer/actions/runs/46817867999) and [main CI run 46818198144](https://github.com/Digitemal/DynamicComparer/actions/runs/46818198144) passed Linux, Windows, macOS, and AOT jobs. Authenticated artifacts for main CI were downloaded and inspected. Each platform's TRX reports 40 passed, 0 failed, 0 skipped.

The main-run Ubuntu `.nupkg` is 46,939 bytes, SHA-256 `36d319697f8e100585893ca5d412fb2acfd194f6f82db4666f6a0ba28ccb5275`. The `.snupkg` is 31,904 bytes, SHA-256 `2cbdf08915f9e4023cd1f0b07ada5778678e3efd457bcf1469e27175ce51d889`. Package and symbol validators passed. All three PDBs map Source Link to `0cba9bceb0332fa943d31809c2a0394e1a3e474f`; mapped `DynamicComparer.cs` was fetched from that commit and byte-compared successfully.

## Public release status

**AWAITING OWNER CONFIGURATION:** no tag, NuGet.org publication, GitHub Packages publication, or GitHub Release was created. Authenticated repository settings show:

- `NUGET_USER` is set to `Digitemal`; the owner must confirm this is the exact NuGet username registered for Trusted Publishing.
- The `release` GitHub environment exists but has no protection rules or deployment branch policy. Configure required human reviewers and allowed release branches before tagging.
- The NuGet Trusted Publishing account policy is not inspectable through the GitHub API. The owner must confirm it is configured for owner `Digitemal`, repository `DynamicComparer`, workflow `release.yml`, environment `release`, and permission to publish this package/version. A successful OIDC login has not been attempted.
- GitHub Packages API reports the package does not exist yet. Confirm organization policy permits package creation/version publishing and decide package visibility/repository permissions.
- The repository has no branch protection or repository-level rulesets visible. No review approval was configured as required for PR #1; the PR was merged after all its CI checks passed.

NuGet.org exact-version lookup returned HTTP 404. GitHub Packages returned package not found to the authenticated organization package API and HTTP 401 from its public NuGet feed before publication. GitHub release lookup for `v0.1.0-alpha.1` returned 404; no tag exists. These are pre-publication findings, not evidence of successful registry publication.

After the owner confirms and configures the items above, re-run release preflight, verify `main`, create the authorized annotated tag `v0.1.0-alpha.1`, and monitor `.github/workflows/release.yml`. See `docs/publishing/RELEASE-PROCEDURE.md` and `RELEASE-RECOVERY.md`.

## Final public-release state (2026-12-02)

**RELEASE COMPLETE.** Protected recovery run [46826451084](https://github.com/Digitemal/DynamicComparer/actions/runs/46826451084) passed `validate`, `nuget`, `github-packages`, and `github-release`. It reused the original validated package from run `46821128603`, did not rebuild, and identity-checked both existing registry payloads before skipping duplicate uploads.

- NuGet.org: https://www.nuget.org/packages/Digitemal.DynamicComparer/0.1.0-alpha.1
- GitHub Packages: https://github.com/Digitemal/DynamicComparer/pkgs/nuget/Digitemal.DynamicComparer
- GitHub prerelease: https://github.com/Digitemal/DynamicComparer/releases/tag/v0.1.0-alpha.1
- Release source: `v0.1.0-alpha.1` → `f19bb1622c6d6ca10f567b97082b3863da882133`.
- Package SHA-256: `22e5770fe47e45e06ec0e12df6edaa9b279a600aa7a9028b230fb2ccb7646e12`; symbol package SHA-256: `994ab125e584c7da7a5965ad374c3144201ef25bdee1e30f1cd5f3461ac01a89`.
- Original run logs show NuGet Trusted Publishing exchanged OIDC for a temporary key and accepted package and symbol uploads. Recovery verified public NuGet availability and exact package payload identity. Symbol submission was accepted; independent symbol-server indexing could not be verified (probe returned HTTP 403).
- Public GitHub Packages page is anonymously accessible and shows the version; authenticated recovery verified the existing payload against the original artifact.
- Independent NuGet consumers passed on .NET 8.0.34 and .NET 10.0.15 with typed/custom, dynamic nested, and runtime composite examples.

This final status supersedes the historical pre-publication pending notes above.
