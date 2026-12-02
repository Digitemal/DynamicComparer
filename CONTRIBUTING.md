# Contributing

Use .NET SDK 10.0. Run `dotnet restore DynamicComparer.slnx`, `dotnet format DynamicComparer.slnx --verify-no-changes --no-restore`, `dotnet build DynamicComparer.slnx -c Release --no-restore`, and `dotnet test DynamicComparer.slnx -c Release --no-build --no-restore`. Add regression tests for behavior changes and update public API/performance/security contracts where needed. Do not add runtime dependencies without architectural justification.
