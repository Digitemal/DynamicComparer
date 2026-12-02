# Publishing contract

Release artifacts are built once from a validated tag, checksummed, and published unchanged to each registry. Build jobs cannot publish. NuGet.org uses GitHub OIDC Trusted Publishing; GitHub Packages uses the publishing job's GITHUB_TOKEN. Registry upload and registry availability are separate checks. Published versions are immutable; conflicting versions require owner investigation and are never overwritten.
