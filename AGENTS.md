# Repository instructions

Use .NET 10 SDK and `DynamicComparer.slnx`. Keep the core dependency-free at runtime and preserve target frameworks netstandard2.0, net8.0, and net10.0. Treat warnings as errors. Dynamic property paths are public readable property chains only and must be validated eagerly. Never publish from ordinary CI or commit credentials. Update contracts and verification evidence with behavior changes. Do not claim runtime, AOT, trimming, performance, or registry verification without executing it.
