# Release recovery

Publishing to two registries is not atomic. Preserve the uploaded artifact and checksum metadata. Inspect which registry accepted the version and compare package identity before retrying. Never rebuild a release package after publication begins, delete/unlist an accepted version, or move its tag. `--skip-duplicate` does not establish identity.

## Reusing an existing validated artifact

If a failed job cannot be safely rerun from the tagged workflow revision, use the release workflow's manual recovery input on `main`:

```bash
gh workflow run release.yml \
  --repo Digitemal/DynamicComparer \
  --ref main \
  -f tag=v0.1.0-alpha.1 \
  -f recovery_run_id=46821128603
```

`recovery_run_id` must identify a same-repository release workflow run whose `head_sha` is the commit referenced by the tag, whose `validate` job succeeded, and whose unexpired `release-<version>` artifact exists. Recovery downloads that artifact, validates its original SHA256SUMS, package metadata, version, and build commit, then uploads those unchanged bytes as the artifact for the recovery run. It skips package tests/build/pack.

The registry jobs inspect existing versions first. When a version exists, they download it and compare package payloads before skipping upload. NuGet registration responses must be decompressed and may expose `packageContent` at the top-level leaf; registry indexing checks use the flat-container version index. When NuGet has already accepted the package, recovery verifies the published payload and availability without requesting another API key or uploading a duplicate. GitHub Packages version publication is similarly checked before any push. The GitHub Release job runs only after both registry checks pass and still requires approval from the protected `release` environment.

If an original tagged workflow job is rerun, GitHub uses the workflow definition from that tagged revision. A correction committed to `main` does not change that old run. Use the manual recovery input above to execute the corrected workflow while reusing the original run artifact. If environment deployment policy rejects the `main`-ref recovery run, stop and ask the owner to authorize an allowed protected recovery path; do not bypass the environment rule.
