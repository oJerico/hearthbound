using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>
/// The code rules in docs/RULES.md that a machine can hold and GroundRuleTests does not already: no order taken from
/// a collection that keeps none, no built-in hash code, no downloaded package, and no simulation file grown past the
/// line where it must be looked at. A break fails the build, so the rule does not depend on anyone remembering it.
/// </summary>
public static class CodeRuleTests
{
    /// <summary>
    /// A simulation file longer than this is looked at. One that holds more than one subject is split by subject. One
    /// that holds a single subject, such as one long list, stays whole and says so below. Nothing is split for length alone.
    /// </summary>
    private const int LongFile = 800;

    /// <summary>
    /// Files allowed past the line, each with its reason. The reviewer reads this list like a contract change.
    /// A file that has dropped back under the line must leave it, so the list only says what is true.
    /// </summary>
    private static readonly (string File, string Reason)[] StaysWhole = { };

    /// <summary>
    /// docs/RULES.md: the simulation never depends on the order of an unordered collection. A set that keeps no
    /// order may not be used at all, and a dictionary may be asked for a key and nothing else: walking one, or
    /// taking its keys or values, is what would let its order leak into a result.
    /// </summary>
    public static void NoCollectionIsWalkedInAnOrderItDoesNotKeep()
    {
        string[] unordered =
        {
            "System.Collections.Generic.HashSet`1", "System.Collections.Hashtable", "System.Collections.Generic.KeyValuePair`2",
            "System.Collections.DictionaryEntry", "System.Collections.Concurrent.ConcurrentDictionary`2", "System.Collections.Concurrent.ConcurrentBag`1",
            "System.Collections.Frozen.FrozenSet`1", "System.Collections.Frozen.FrozenDictionary`2",
            "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableDictionary`2",
            "System.Linq.ILookup`2", "System.Linq.Lookup`2",
        };
        string[] lookedUpOnly = { "System.Collections.Generic.Dictionary`2", "System.Collections.Generic.IDictionary`2", "System.Collections.Generic.IReadOnlyDictionary`2" };

        using FileStream file = File.OpenRead(typeof(Simulation).Assembly.Location);
        using var portable = new PEReader(file);
        MetadataReader reader = portable.GetMetadataReader();
        int seen = 0;
        foreach (TypeReferenceHandle handle in reader.TypeReferences)
        {
            TypeReference reference = reader.GetTypeReference(handle);
            string name = Name(reader, reference);
            seen++;
            Check.That(Array.IndexOf(unordered, name) < 0, $"the simulation uses {name}, which keeps no order of its own");
            if (reference.ResolutionScope.Kind != HandleKind.TypeReference) continue;
            // A type inside a dictionary is its enumerator, its keys or its values: each is a way of walking it.
            string outer = Name(reader, reader.GetTypeReference((TypeReferenceHandle)reference.ResolutionScope));
            Check.That(Array.IndexOf(lookedUpOnly, outer) < 0, $"the simulation walks a dictionary ({outer}.{reader.GetString(reference.Name)}), and a dictionary keeps no order");
        }
        Check.That(seen > 20, "the check read the library's references");
    }

    /// <summary>
    /// docs/RULES.md: the simulation never depends on a built-in hash code, which .NET may change between runs and
    /// machines. The checksum is the simulation's own (Basics.cs), so nothing in the source asks for another.
    /// </summary>
    public static void NoBuiltInHashCodeIsAskedFor()
    {
        int read = 0;
        foreach (string path in SimulationFiles())
        {
            string[] lines = File.ReadAllLines(path);
            for (int at = 0; at < lines.Length; at++)
            {
                string code = Code(lines[at]);
                read++;
                Check.That(!code.Contains("GetHashCode", StringComparison.Ordinal) && !code.Contains("HashCode.", StringComparison.Ordinal),
                    $"sim/{Path.GetFileName(path)} line {at + 1} asks for a built-in hash code");
            }
        }
        Check.That(read > 1000, "the check read the simulation's source");
    }

    /// <summary>
    /// docs/RULES.md: the simulation uses no downloaded packages, and its tests run where nothing can be downloaded,
    /// so neither project names a package.
    /// </summary>
    public static void NoProjectDownloadsAPackage()
    {
        foreach (string project in new[] { Path.Combine("sim", "InheritTheWinter.Sim.csproj"), Path.Combine("sim-tests", "InheritTheWinter.SimTests.csproj") })
        {
            string text = File.ReadAllText(Path.Combine(Root(), project));
            Check.That(text.Contains("<Project Sdk=\"Microsoft.NET.Sdk\">", StringComparison.Ordinal), $"{project} is a plain .NET project");
            Check.That(!text.Contains("PackageReference", StringComparison.Ordinal), $"{project} names a downloaded package");
        }
    }

    /// <summary>
    /// docs/RULES.md: a simulation file past the line is split by subject where it holds more than one, or the list
    /// above says in one line why it stays whole. The reason is the reviewer's to accept, and a file that no longer needs one loses it.
    /// </summary>
    public static void ALongFileIsSplitOrSaysWhy()
    {
        var long_ = new List<string>();
        foreach (string path in SimulationFiles())
        {
            string name = Path.GetFileName(path);
            int lines = File.ReadAllLines(path).Length;
            bool listed = StaysWhole.Any(one => one.File == name);
            if (lines > LongFile)
            {
                long_.Add(name);
                Check.That(listed, $"sim/{name} is {lines} lines, past the line of {LongFile}: if it holds more than one subject, split it by subject, and if it holds one, add it to StaysWhole in CodeRuleTests.cs with the reason");
            }
            else
            {
                Check.That(!listed, $"sim/{name} is {lines} lines, back under the line of {LongFile}: take it off StaysWhole in CodeRuleTests.cs");
            }
        }
        foreach ((string file, string reason) in StaysWhole)
        {
            Check.That(long_.Contains(file), $"StaysWhole names {file}, and no simulation file of that name is past the line");
            Check.That(reason.Trim().Length >= 20 && reason.Trim().EndsWith('.'), $"StaysWhole gives {file} a reason in a full sentence");
        }
    }

    private static string Name(MetadataReader reader, TypeReference reference) =>
        reader.GetString(reference.Namespace) + "." + reader.GetString(reference.Name);

    /// <summary>The line without its comment. A comment may name what the code may not use.</summary>
    private static string Code(string line)
    {
        int comment = line.IndexOf("//", StringComparison.Ordinal);
        return comment < 0 ? line : line[..comment];
    }

    /// <summary>The simulation's own source files, in name order. Build output is not source.</summary>
    private static List<string> SimulationFiles()
    {
        string sim = Path.Combine(Root(), "sim");
        string built = Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar;
        string output = Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar;
        List<string> files = Directory.GetFiles(sim, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Contains(built, StringComparison.Ordinal) && !path.Contains(output, StringComparison.Ordinal))
            .OrderBy(path => path, StringComparer.Ordinal).ToList();
        Check.That(files.Count >= 10, "the check found the simulation's source files");
        return files;
    }

    private static string Root([CallerFilePath] string here = "") => Path.GetDirectoryName(Path.GetDirectoryName(here)!)!;
}
