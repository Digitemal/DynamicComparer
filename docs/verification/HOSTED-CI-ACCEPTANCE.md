# Hosted CI acceptance

**Classification: AWAITING HOSTED CI EXECUTION.** The owner instructed that no commit or push be performed, so no GitHub Actions run exists for this worktree.

Locally verified: `actionlint` 1.7.12 static validation of `ci.yml`, `performance.yml`, and `release.yml` passed. Locally executed on Ubuntu 24.04: .NET 10 tests/build, .NET 8.0.34 package consumer, netstandard2.0 package asset consumer, trim publish, Native AOT publish, and sample applications.

Hosted requirements still pending:

- Actual CI on authorized GitHub source revision.
- Windows and macOS test/build matrix.
- Hosted Linux AOT and trimming workflow jobs.
- CI artifact upload and test-report behavior.
- Exact tagged source revision mapping and remote Source Link source retrieval.
- Protected environment and registry behavior during a release run.

Do not treat local workflow linting as hosted execution evidence. Owner action: review and commit, push to the authorized branch, then inspect the complete CI run and artifacts before creating any release tag.
