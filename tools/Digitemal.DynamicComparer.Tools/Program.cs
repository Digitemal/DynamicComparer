using System.IO.Compression;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: tools package <file.nupkg> <expected-id> [version] | symbols <file.snupkg> | api <assembly.dll> <baseline.txt|--write> | release-check <vSemVer> <file.nupkg> <expected-id> <checksums> | package-payload-check <expected.nupkg> <actual.nupkg> | benchmark-check <artifact-root> | release-self-test | profile-workload");
    return 2;
}

switch (args[0])
{
    case "package":
        return ValidatePackage(args);
    case "api":
        return ValidateApi(args);
    case "hash":
        return WriteChecksums(args.Skip(1));
    case "verify":
        return VerifyChecksums(args[1]);
    case "release-check":
        return ValidateRelease(args);
    case "package-payload-check":
        return ComparePackagePayload(args);
    case "symbols":
        return ValidateSymbols(args);
    case "benchmark-check":
        return ValidateBenchmarkArtifacts(args);
    case "profile-workload":
        return ComparisonProfileWorkload.Run();
    case "release-self-test":
        return ReleaseSelfTest();
    default:
        Console.Error.WriteLine("Unknown validation mode.");
        return 2;
}

static int ValidateBenchmarkArtifacts(string[] arguments)
{
    if (arguments.Length != 2) throw new ArgumentException("Benchmark validation requires the BenchmarkDotNet artifact root.");
    var root = Path.GetFullPath(arguments[1]);
    var required = new (string Directory, string Report, int Cases)[]
    {
        ("m06-invocation-final-single-field", "ComparisonBenchmarks-report.csv", 12),
        ("m06-final-types-pipelines", "InvocationMatrixBenchmarks-report.csv", 6),
        ("m06-final-types-pipelines", "KeyTypeBenchmarks-report.csv", 8),
        ("m06-final-composition", "PipelineLengthBenchmarks-report.csv", 24),
        ("m06-final-distributions", "DistributionSortBenchmarks-report.csv", 35),
        ("m06-final-sorting", "SortBenchmarks-report.csv", 20),
        ("m06-cache-concurrency", "CacheAndConcurrencyBenchmarks-report.csv", 7),
        ("m06-cache-eviction", "CacheEvictionBenchmarks-report.csv", 1),
        ("m06-cold-construction-final", "ColdAccessorConstructionBenchmarks-report.csv", 1),
        ("m06-invocation-final-single-field", "ComparisonBenchmarks-asm.md", 1)
    };

    foreach (var item in required)
    {
        var path = Path.Combine(root, item.Directory, "results", item.Report);
        if (!File.Exists(path)) throw new FileNotFoundException("Required BenchmarkDotNet evidence is missing.", path);
        if (item.Report.EndsWith(".csv", StringComparison.Ordinal))
        {
            var rows = File.ReadLines(path).Count(line => !string.IsNullOrWhiteSpace(line)) - 1;
            if (rows != item.Cases) throw new InvalidDataException($"Benchmark report '{path}' has {rows} cases; expected {item.Cases}.");
        }
        else if (!File.ReadAllText(path).Contains("assembly", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"Disassembly report '{path}' contains no assembly evidence.");
        }
    }

    var historicalSort = Path.Combine(Directory.GetCurrentDirectory(), "docs", "performance", "final-medium-run-2026-12-01.csv");
    if (!File.Exists(historicalSort) || File.ReadLines(historicalSort).Count(line => !string.IsNullOrWhiteSpace(line)) - 1 != 20)
        throw new InvalidDataException("The five-size randomized MediumRun sort artifact is missing or incomplete.");

    Console.WriteLine($"M06 benchmark artifact matrix passed: {required.Length} report groups plus 20 current-source MediumRun sort cases and 20 historical MediumRun cases.");
    return 0;
}

static int ComparePackagePayload(string[] arguments)
{
    if (arguments.Length != 3) throw new ArgumentException("Package payload comparison requires expected and actual package files.");
    var expected = ReadPayload(arguments[1]);
    var actual = ReadPayload(arguments[2]);
    if (!expected.SequenceEqual(actual, StringComparer.Ordinal))
        throw new InvalidDataException("Package payload differs from the validated release artifact.");
    Console.WriteLine("Registry package payload matches the validated release artifact (repository signature entries ignored).");
    return 0;
}

static string[] ReadPayload(string path)
{
    using var archive = ZipFile.OpenRead(path);
    return archive.Entries
        .Where(entry => !StringComparer.OrdinalIgnoreCase.Equals(entry.FullName, ".signature.p7s"))
        .Select(entry =>
        {
            using var stream = entry.Open();
            var digest = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            return $"{entry.FullName}\t{entry.Length}\t{digest}";
        })
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();
}

static int ValidateRelease(string[] arguments)
{
    if (arguments.Length != 5) throw new ArgumentException("Release validation requires tag, package, ID, and checksum manifest.");
    var version = ParseReleaseTag(arguments[1]);
    if (!File.Exists(arguments[2])) throw new FileNotFoundException("Release package is missing.", arguments[2]);
    var checksumResult = VerifyChecksums(arguments[4]);
    if (checksumResult != 0) return checksumResult;
    return ValidatePackage(new[] { "package", arguments[2], arguments[3], version });
}

static string ParseReleaseTag(string tag)
{
    const string identifier = @"(?:0|[1-9][0-9]*|[0-9A-Za-z-]*[A-Za-z-][0-9A-Za-z-]*)";
    var pattern = $@"^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(?:-({identifier})(?:\.{identifier})*)?(?:\+[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?$";
    var match = Regex.Match(tag, pattern, RegexOptions.CultureInvariant);
    if (!match.Success) throw new ArgumentException($"Invalid Semantic Version release tag '{tag}'.", nameof(tag));
    return tag[1..];
}

static int ReleaseSelfTest()
{
    var accepted = new[] { "v0.1.0-alpha.1", "v1.0.0", "v1.2.3-rc.1+build.7" };
    var rejected = new[] { "1.0.0", "v01.0.0", "v1.0", "v1.0.0-01", "v1.0.0+bad..meta", "v1.0.0;echo" };
    foreach (var tag in accepted)
        if (ParseReleaseTag(tag) != tag[1..]) throw new InvalidOperationException($"Valid tag rejected: {tag}");
    foreach (var tag in rejected)
    {
        try { _ = ParseReleaseTag(tag); throw new InvalidOperationException($"Invalid tag accepted: {tag}"); }
        catch (ArgumentException) { }
    }
    Console.WriteLine($"Release tag validation passed ({accepted.Length} accepted, {rejected.Length} rejected).");
    return 0;
}

static int ValidatePackage(string[] arguments)
{
    if (arguments.Length < 3) throw new ArgumentException("Package validation requires file and expected ID.");
    var file = arguments[1];
    var expectedId = arguments[2];
    var expectedVersion = arguments.Length > 3 ? arguments[3] : null;
    using var archive = ZipFile.OpenRead(file);
    var nuspecEntry = archive.Entries.Single(e => e.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase));
    using var reader = new StreamReader(nuspecEntry.Open());
    var nuspec = reader.ReadToEnd();
    if (!nuspec.Contains($"<id>{expectedId}</id>", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Package ID mismatch.");
    if (expectedVersion is not null && !nuspec.Contains($"<version>{expectedVersion}</version>", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Package version mismatch.");
    if (nuspec.Contains("<dependency ", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Unexpected package dependency found.");
    foreach (var required in new[] { "README.md", "LICENSE", "lib/netstandard2.0/", "lib/net8.0/", "lib/net10.0/" })
        if (!archive.Entries.Any(e => e.FullName.Contains(required, StringComparison.OrdinalIgnoreCase))) throw new InvalidDataException($"Missing package entry: {required}");
    using var stream = File.OpenRead(file);
    Console.WriteLine($"{Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant()}  {Path.GetFileName(file)}");
    Console.WriteLine("Package identity, assets, documentation, and dependency checks passed.");
    var symbols = Path.ChangeExtension(file, ".snupkg");
    if (File.Exists(symbols)) ValidateSymbols(new[] { "symbols", symbols });
    return 0;
}

static int ValidateSymbols(string[] arguments)
{
    if (arguments.Length != 2) throw new ArgumentException("Symbol validation requires a .snupkg file.");
    const string sourceLinkKind = "CC110556-A091-4D38-9FEC-25AB9A351A6A";
    const string embeddedSourceKind = "0E8A571B-6926-466E-B4AD-8AB04611F5FE";
    using var archive = ZipFile.OpenRead(arguments[1]);
    var pdbs = archive.Entries.Where(entry => entry.FullName.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase)).ToArray();
    if (pdbs.Length != 3) throw new InvalidDataException($"Expected 3 target-framework portable PDBs, found {pdbs.Length}.");

    foreach (var pdb in pdbs)
    {
        using var stream = new MemoryStream();
        using (var entryStream = pdb.Open()) entryStream.CopyTo(stream);
        stream.Position = 0;
        using var provider = MetadataReaderProvider.FromPortablePdbStream(stream, MetadataStreamOptions.LeaveOpen);
        var reader = provider.GetMetadataReader();
        var hasSourceLink = false;
        var hasEmbeddedSource = false;
        var sourceLinkMapping = string.Empty;
        foreach (var handle in reader.CustomDebugInformation)
        {
            var information = reader.GetCustomDebugInformation(handle);
            var kind = reader.GetGuid(information.Kind).ToString("D").ToUpperInvariant();
            if (kind == sourceLinkKind)
            {
                hasSourceLink = true;
                sourceLinkMapping = Encoding.UTF8.GetString(reader.GetBlobBytes(information.Value));
            }
            hasEmbeddedSource |= kind == embeddedSourceKind;
        }

        if (!hasSourceLink) throw new InvalidDataException($"Source Link custom debug information is missing from '{pdb.FullName}'.");
        if (!sourceLinkMapping.Contains("raw.githubusercontent.com/Digitemal/DynamicComparer/", StringComparison.Ordinal))
            throw new InvalidDataException($"Source Link repository mapping is invalid in '{pdb.FullName}'.");
        if (!hasEmbeddedSource) throw new InvalidDataException($"Embedded source custom debug information is missing from '{pdb.FullName}'.");
    }

    Console.WriteLine($"Symbol package passed: {pdbs.Length} portable PDBs contain Source Link and embedded-source records.");
    return 0;
}

static int WriteChecksums(IEnumerable<string> files)
{
    foreach (var file in files)
    {
        using var stream = File.OpenRead(file);
        Console.WriteLine($"{Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant()}  {file}");
    }
    return 0;
}

static int VerifyChecksums(string manifest)
{
    foreach (var line in File.ReadLines(manifest))
    {
        var separator = line.IndexOf("  ", StringComparison.Ordinal);
        if (separator <= 0) throw new InvalidDataException("Invalid checksum manifest line.");
        var expected = line[..separator];
        var file = line[(separator + 2)..];
        using var stream = File.OpenRead(file);
        var actual = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        if (!StringComparer.OrdinalIgnoreCase.Equals(expected, actual)) throw new InvalidDataException($"Checksum mismatch: {file}");
    }
    Console.WriteLine("Artifact SHA-256 checksums verified.");
    return 0;
}

static int ValidateApi(string[] arguments)
{
    if (arguments.Length != 3) throw new ArgumentException("API validation requires assembly and baseline path or --write.");
    var assembly = Assembly.LoadFrom(Path.GetFullPath(arguments[1]));
    var lines = assembly.GetExportedTypes().OrderBy(t => t.FullName, StringComparer.Ordinal).SelectMany(Describe).OrderBy(x => x, StringComparer.Ordinal).ToArray();
    if (arguments[2] == "--write")
    {
        Console.WriteLine(string.Join(Environment.NewLine, lines));
        return 0;
    }
    var baseline = File.ReadAllLines(arguments[2]).Where(line => line.Length > 0).OrderBy(x => x, StringComparer.Ordinal).ToArray();
    if (!lines.SequenceEqual(baseline, StringComparer.Ordinal))
    {
        Console.Error.WriteLine("Public API differs from baseline. Run the API tool and review the intended change.");
        foreach (var line in lines.Except(baseline)) Console.Error.WriteLine("+ " + line);
        foreach (var line in baseline.Except(lines)) Console.Error.WriteLine("- " + line);
        return 1;
    }
    Console.WriteLine($"Public API baseline passed ({lines.Length} entries).");
    return 0;
}

static IEnumerable<string> Describe(Type type)
{
    yield return "type " + type.FullName;
    foreach (var member in type.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                 .Where(m => m.MemberType is MemberTypes.Method or MemberTypes.Constructor or MemberTypes.Property or MemberTypes.Field or MemberTypes.Event)
                 .OrderBy(m => m.ToString(), StringComparer.Ordinal))
        yield return type.FullName + " :: " + member.MemberType + " " + member;
}
