# Release recovery

Publishing to two registries is not atomic. Preserve the uploaded artifact and checksum metadata. Inspect which registry accepted the version and compare package identity before retrying. Rerun the failed publishing job from the same validated tag/artifact; do not rebuild from changed source, delete, or unlist an accepted package. `--skip-duplicate` does not establish identity. Resolve conflicting versions with the repository and registry owners.
