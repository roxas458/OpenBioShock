using System.Buffers.Binary;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DeepSea.Packages;

public sealed record OpenBsMod(string Id, string Name, string Version, IReadOnlyDictionary<string, string> Textures)
{
    public IReadOnlyList<string> Requires { get; init; } = [];
    public string? ScriptPath { get; init; }
}
public sealed record ModPlan(IReadOnlyDictionary<string, string> Textures, IReadOnlyList<string> Conflicts)
{
    public IReadOnlyList<OpenBsMod> ActiveMods { get; init; } = [];
    public bool AllowScripts { get; init; }
}
public sealed class ModCatalog
{
    private static readonly Regex IdPattern = new("^[a-z0-9][a-z0-9._-]{0,63}$", RegexOptions.CultureInvariant);
    private const int MaxManifestBytes = 256 * 1024;
    private const int MaxPngBytes = 32 * 1024 * 1024;
    public IReadOnlyList<OpenBsMod> Mods { get; }
    public IReadOnlyList<string> Diagnostics { get; }

    private ModCatalog(List<OpenBsMod> mods, List<string> diagnostics)
    {
        Mods = mods.AsReadOnly();
        Diagnostics = diagnostics.AsReadOnly();
    }

    public static ModCatalog Discover(string root)
    {
        var mods = new List<OpenBsMod>();
        var diagnostics = new List<string>();
        if (!Directory.Exists(root)) return new(mods, diagnostics);
        if (IsLink(root)) { diagnostics.Add("Mods root cannot be a symbolic link."); return new(mods, diagnostics); }
        foreach (string folder in Directory.EnumerateDirectories(root).Order(StringComparer.Ordinal).Take(256))
        {
            try
            {
                if (IsLink(folder)) throw new InvalidDataException("Linked mod folder.");
                string manifest = Path.Combine(folder, "mod.json");
                if (!File.Exists(manifest)) continue;
                if (IsLink(manifest) || new FileInfo(manifest).Length > MaxManifestBytes)
                    throw new InvalidDataException("Invalid manifest file.");
                using var doc = JsonDocument.Parse(File.ReadAllBytes(manifest));
                var json = doc.RootElement;
                if (json.GetProperty("schema").GetInt32() != 1) throw new InvalidDataException("Unsupported schema.");
                string id = Required(json, "id", 64);
                if (!IdPattern.IsMatch(id)) throw new InvalidDataException("Invalid mod id.");
                string name = Required(json, "name", 100), version = Required(json, "version", 40);
                var textures = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (json.TryGetProperty("textures", out var entries))
                {
                    foreach (var pair in entries.EnumerateObject())
                    {
                        if (textures.Count >= 512 || pair.Name.Length is < 1 or > 256 || pair.Name.Any(char.IsControl))
                            throw new InvalidDataException("Invalid texture target.");
                        string relative = pair.Value.GetString() ?? "";
                        string path = SafeTexturePath(folder, relative);
                        if (!textures.TryAdd(pair.Name, path)) throw new InvalidDataException("Duplicate texture target.");
                    }
                }
                var requires = new List<string>();
                if (json.TryGetProperty("requires", out var dependencies))
                {
                    foreach (var dependency in dependencies.EnumerateArray())
                    {
                        string required = dependency.GetString() ?? "";
                        if (requires.Count >= 64 || !IdPattern.IsMatch(required) || required == id || requires.Contains(required))
                            throw new InvalidDataException("Invalid dependency.");
                        requires.Add(required);
                    }
                }
                string? script = json.TryGetProperty("on_map_loaded", out var scriptEntry)
                    ? SafeFilePath(folder, scriptEntry.GetString() ?? "", ".lua", 64 * 1024) : null;
                mods.Add(new(id, name, version, textures) { Requires = requires.AsReadOnly(), ScriptPath = script });
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or OverflowException)
            {
                diagnostics.Add($"{Path.GetFileName(folder)}: {ex.Message}");
            }
        }
        var duplicates = mods.GroupBy(m => m.Id, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (string id in duplicates) diagnostics.Add($"Duplicate mod id excluded: {id}");
        mods.RemoveAll(m => duplicates.Contains(m.Id));
        return new(mods.OrderBy(m => m.Id, StringComparer.Ordinal).ToList(), diagnostics);
    }

    public ModPlan Resolve(IEnumerable<string> enabledOrder)
    {
        var textures = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var owners = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var conflicts = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var active = new List<OpenBsMod>();
        var loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string id in enabledOrder)
        {
            if (!seen.Add(id)) continue;
            var mod = Mods.FirstOrDefault(m => string.Equals(m.Id, id, StringComparison.OrdinalIgnoreCase));
            if (mod is null) { conflicts.Add($"Unavailable mod: {id}"); continue; }
            var missing = mod.Requires.Where(required => !loaded.Contains(required)).ToArray();
            if (missing.Length != 0) { conflicts.Add($"Skipped {mod.Id}: enable and load first {string.Join(", ", missing)}"); continue; }
            active.Add(mod);
            loaded.Add(mod.Id);
            foreach (var (target, path) in mod.Textures)
            {
                if (owners.TryGetValue(target, out string? previous)) conflicts.Add($"{target}: {previous} -> {mod.Id}");
                owners[target] = mod.Id;
                textures[target] = path;
            }
        }
        return new(textures, conflicts.AsReadOnly()) { ActiveMods = active.AsReadOnly() };
    }

    private static string Required(JsonElement json, string key, int limit)
    {
        string value = json.GetProperty(key).GetString() ?? "";
        if (string.IsNullOrWhiteSpace(value) || value.Length > limit || value.Any(char.IsControl))
            throw new InvalidDataException($"Invalid {key}.");
        return value;
    }

    private static bool IsLink(string path) => (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;

    private static string SafeFilePath(string folder, string relative, string extension, long maxBytes)
    {
        if (string.IsNullOrWhiteSpace(relative) || relative.Length > 240 || relative.Contains('\\') || relative.Contains(':') ||
            Path.IsPathRooted(relative) || !relative.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Unexpected resource path or extension.");
        string path = folder;
        foreach (string part in relative.Split('/'))
        {
            if (part is "" or "." or ".." || part.Any(char.IsControl)) throw new InvalidDataException("Unsafe texture path.");
            path = Path.Combine(path, part);
            if (IsLink(path)) throw new InvalidDataException("Linked texture path.");
        }
        if (!File.Exists(path) || new FileInfo(path).Length > maxBytes) throw new InvalidDataException("Missing or oversized resource.");
        return Path.GetFullPath(path);
    }

    private static string SafeTexturePath(string folder, string relative)
    {
        string path = SafeFilePath(folder, relative, ".png", MaxPngBytes);
        using var stream = File.OpenRead(path);
        if (stream.Length < 33 || stream.Length > MaxPngBytes) throw new InvalidDataException("PNG size out of bounds.");
        Span<byte> header = stackalloc byte[24];
        stream.ReadExactly(header);
        if (!ValidPngHeader(header)) throw new InvalidDataException("Invalid or oversized PNG.");
        return Path.GetFullPath(path);
    }

    public static bool ValidPngHeader(ReadOnlySpan<byte> header)
    {
        if (header.Length < 24 || !header[..8].SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}) ||
            BinaryPrimitives.ReadUInt32BigEndian(header[8..12]) != 13 || !header[12..16].SequenceEqual("IHDR"u8)) return false;
        uint w = BinaryPrimitives.ReadUInt32BigEndian(header[16..20]), h = BinaryPrimitives.ReadUInt32BigEndian(header[20..24]);
        return w is > 0 and <= 4096 && h is > 0 and <= 4096;
    }
}
