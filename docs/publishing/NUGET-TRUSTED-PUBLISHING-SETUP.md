# NuGet Trusted Publishing setup

On nuget.org, configure a Trusted Publishing policy for owner `Digitemal`, repository `DynamicComparer`, workflow filename `release.yml`, and GitHub environment `release`. Set repository variable `NUGET_USER` to the exact NuGet username associated with that policy. The action requests its short-lived publishing credential only in the NuGet publishing job. Account configuration and ownership verification are owner actions; workflow YAML cannot create this policy.
