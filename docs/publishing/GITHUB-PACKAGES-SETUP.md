# GitHub Packages setup

The release workflow publishes to `https://nuget.pkg.github.com/Digitemal/index.json` with the repository `GITHUB_TOKEN` and `packages: write`. Associate the package with `Digitemal/DynamicComparer` using repository metadata/settings. Review inherited repository permissions and set package visibility to public when desired. Consumers generally need GitHub authentication to install from this feed, even when a package is publicly visible.
