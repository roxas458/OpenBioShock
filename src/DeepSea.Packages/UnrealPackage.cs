// Modified by OpenBioShock: file-backed large package reads.
// Modified by OpenBioShock, 2026-12-14: engine audit and reliability.
// Modified by OpenBioShock, 2026-12-14: cross-platform optimization.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace DeepSea.Packages;

public sealed record ImportEntry(
    int Index, // Negative 1-based reference (-1..-N)
    string ClassPackage,
    string ClassName,
    int Outer,
    string Name);

public sealed record ExportEntry(
    int Index, // Positive 1-based reference (1..N)
    int ClassIndex,
    int SuperIndex,
    int Outer,
    string Name,
    uint ObjectFlags,
    uint ObjectFlags2,
    int SerialSize,
    int SerialOffset);

/// <summary>
/// Direct reader for BioShock Original UE 141/56 (.bsm / .u) packages,
/// supporting both zlib-chunked (0x20000) and uncompressed streams.
/// </summary>
public sealed class UnrealPackage
{
    public const uint Magic = 0x9E2A83C1;
    public const uint FlagCompressed = 0x00020000;
    internal const int ChunkSize = 32768;
    internal const int MaxTableEntries = 1_000_000;
    internal const int MaxTableReadBytes = 128 * 1024 * 1024;
    internal const int MaxCompressedChunkBytes = 1024 * 1024;

    private readonly PackageByteSource _source;
    public bool UsesFileBackedStorage => _source.IsFileBacked;
    private readonly int[]? _chunkOffsets;
    private readonly int _virtualStart;
    private readonly int _virtualLimit;
    // At most 256 decoded chunks (8 MiB payload) retained per package.
    private readonly BoundedChunkCache _chunkCache = new(256);

    /// <summary>Drop decoded chunks without invalidating the package or outstanding readers.</summary>
    public void TrimDecodedChunks() => _chunkCache.Clear();

    public string FilePath { get; }
    public string PackageName { get; }
    public ushort Version { get; }
    public ushort LicenseeVersion { get; }
    public uint PackageFlags { get; }
    public bool IsCompressed => _chunkOffsets is not null;

    public IReadOnlyList<string> Names { get; }
    public IReadOnlyList<ImportEntry> Imports { get; }
    public IReadOnlyList<ExportEntry> Exports { get; }

    public UnrealPackage(string filePath)
    {
        FilePath = Path.GetFullPath(filePath);
        PackageName = Path.GetFileNameWithoutExtension(FilePath);
        _source = new PackageByteSource(FilePath);
        try
        {
        if (_source.Length < 64)
            throw new InvalidDataException($"Truncated package: {FilePath}");

        var hdr = _source.Read(0, 64).AsSpan();
        uint magic = BinaryPrimitives.ReadUInt32LittleEndian(hdr[0..4]);
        if (magic != Magic)
            throw new InvalidDataException($"Invalid Unreal package magic 0x{magic:X8} in {FilePath}");

        Version = BinaryPrimitives.ReadUInt16LittleEndian(hdr[4..6]);
        LicenseeVersion = BinaryPrimitives.ReadUInt16LittleEndian(hdr[6..8]);
        PackageFlags = BinaryPrimitives.ReadUInt32LittleEndian(hdr[8..12]);
        if (Version is not (141 or 142) || LicenseeVersion != 56)
            throw new InvalidDataException($"Unsupported BioShock package version {Version}/{LicenseeVersion} in {FilePath}");

        int nameCount = BinaryPrimitives.ReadInt32LittleEndian(hdr[12..16]);
        int nameOffset = BinaryPrimitives.ReadInt32LittleEndian(hdr[16..20]);
        int exportCount = BinaryPrimitives.ReadInt32LittleEndian(hdr[20..24]);
        int exportOffset = BinaryPrimitives.ReadInt32LittleEndian(hdr[24..28]);
        int importCount = BinaryPrimitives.ReadInt32LittleEndian(hdr[28..32]);
        int importOffset = BinaryPrimitives.ReadInt32LittleEndian(hdr[32..36]);

        // Skip GUID (16 bytes at 36..52), read generation count at 52..56
        int genCount = BinaryPrimitives.ReadInt32LittleEndian(hdr[52..56]);
        if (genCount < 0 || genCount > (_source.Length - 56) / 8)
            throw new InvalidDataException("Invalid package generation count.");
        _virtualStart = 56 + genCount * 8;

        if ((PackageFlags & FlagCompressed) != 0)
        {
            if (_virtualStart > _source.Length - 4) throw new InvalidDataException("Missing chunk table.");
            int chunkCount = BinaryPrimitives.ReadInt32LittleEndian(_source.Read(_virtualStart, 4));
            if (chunkCount <= 0 || chunkCount > (_source.Length - _virtualStart - 4) / 4 ||
                (long)_virtualStart + (long)(chunkCount - 1) * ChunkSize + 1 > int.MaxValue)
                throw new InvalidDataException($"Invalid compressed chunk table ({chunkCount}) in {FilePath}");
            _chunkOffsets = new int[chunkCount];
            byte[] offsets = _source.Read(_virtualStart + 4, checked(chunkCount * 4));
            int directoryEnd = _virtualStart + 4 + offsets.Length;
            for (int i = 0; i < chunkCount; i++)
            {
                int offset = BinaryPrimitives.ReadInt32LittleEndian(offsets.AsSpan(i * 4, 4));
                if (offset < directoryEnd || offset > _source.Length - 4)
                    throw new InvalidDataException("Invalid compressed chunk directory entry.");
                _chunkOffsets[i] = offset;
            }
            var lastChunk = GetDecompressedChunk(chunkCount - 1);
            long virtualLimit = (long)_virtualStart + (long)(chunkCount - 1) * ChunkSize + lastChunk.Length;
            if (virtualLimit > int.MaxValue) throw new InvalidDataException("Package virtual size exceeds reader limit.");
            _virtualLimit = (int)virtualLimit;
        }
        else
        {
            _chunkOffsets = null;
            _virtualLimit = _source.Length;
        }

        // Reject malformed table metadata before allocating lists or reading table slices.
        ValidateTable(nameCount, nameOffset, 11, _virtualLimit);
        ValidateTable(importCount, importOffset, 19, _virtualLimit);
        ValidateTable(exportCount, exportOffset, 28, _virtualLimit);
        if ((nameCount > 0 && importOffset < nameOffset) || (importCount > 0 && exportOffset < importOffset))
            throw new InvalidDataException("Invalid package table order.");

        // Read Name, Import, Export tables from the virtual stream
        var names = new List<string>(nameCount);
        var nameBytes = ReadVirtual(nameOffset, TableReadLength(nameCount, Math.Max(0, importOffset - nameOffset), 8205));
        var nr = new UnrealReader(nameBytes);
        for (int i = 0; i < nameCount; i++)
        {
            int len = nr.ReadCompactIndex();
            if (len <= 0 || len > 4096)
                throw new InvalidDataException($"Invalid name length {len} at index {i} in {FilePath}");
            string name = Encoding.Unicode.GetString(nr.ReadSpan(len * 2)).TrimEnd('\0');
            nr.Skip(8); // uint64 flags
            names.Add(name);
        }
        Names = names;

        var imports = new List<ImportEntry>(importCount);
        var importBytes = ReadVirtual(importOffset, TableReadLength(importCount, Math.Max(0, exportOffset - importOffset), 31));
        var ir = new UnrealReader(importBytes);
        for (int i = 0; i < importCount; i++)
        {
            string classPkg = ir.ReadFName(names);
            string className = ir.ReadFName(names);
            int outer = ir.ReadInt32();
            string name = ir.ReadFName(names);
            imports.Add(new ImportEntry(-(i + 1), classPkg, className, outer, name));
        }
        Imports = imports;

        var exports = new List<ExportEntry>(exportCount);
        // Export table extends from exportOffset to end of table; read a generous slice up to _virtualLimit
        int exportMaxLen = TableReadLength(exportCount, _virtualLimit - exportOffset, 64);
        var exportBytes = ReadVirtual(exportOffset, exportMaxLen);
        var er = new UnrealReader(exportBytes);
        for (int i = 0; i < exportCount; i++)
        {
            int classIdx = er.ReadCompactIndex();
            int superIdx = er.ReadCompactIndex();
            int outer = er.ReadInt32();
            _ = er.ReadInt32(); // unknown
            string name = er.ReadFName(names);
            uint flags = er.ReadUInt32();
            uint flags2 = er.ReadUInt32();
            int size = er.ReadCompactIndex();
            int offset = size > 0 ? er.ReadCompactIndex() : 0;
            _ = er.ReadInt32(); // unknown30
            exports.Add(new ExportEntry(i + 1, classIdx, superIdx, outer, name, flags, flags2, size, offset));
        }
        Exports = exports;
        }
        catch { _source.Dispose(); throw; }
    }

    internal static void ValidateTable(int count, int offset, int minimumEntrySize, int limit)
    {
        if (count < 0 || count > MaxTableEntries || offset < 0 || offset > limit || minimumEntrySize <= 0 ||
            (long)count * minimumEntrySize > limit - offset)
            throw new InvalidDataException("Invalid package table bounds.");
    }

    internal static int TableReadLength(int count, int available, int maxEncodedEntryBytes)
    {
        if (count < 0 || count > MaxTableEntries || available < 0 || maxEncodedEntryBytes <= 0)
            throw new InvalidDataException("Invalid table read budget.");
        return (int)Math.Min(available, Math.Min(MaxTableReadBytes, (long)count * maxEncodedEntryBytes));
    }

    public byte[] ReadVirtual(int offset, int count)
    {
        if (offset < 0 || count < 0 || offset > _virtualLimit || count > _virtualLimit - offset)
            throw new InvalidDataException($"Virtual read out of range: off={offset}, count={count}, limit={_virtualLimit}");
        if (count == 0) return Array.Empty<byte>();

        if (_chunkOffsets is null)
        {
            return _source.Read(offset, count);
        }

        var result = new byte[count];
        int written = 0;
        while (written < count)
        {
            int cur = offset + written;
            if (cur < _virtualStart)
            {
                int copy = Math.Min(_virtualStart - cur, count - written);
                _source.ReadInto(cur, result.AsSpan(written, copy));
                written += copy;
            }
            else
            {
                int rel = cur - _virtualStart;
                int chunkIdx = rel / ChunkSize;
                int within = rel % ChunkSize;
                var chunk = GetDecompressedChunk(chunkIdx);
                int copy = Math.Min(chunk.Length - within, count - written);
                if (copy <= 0)
                    throw new InvalidDataException($"Truncated chunk {chunkIdx} at virtual offset {cur}");
                Buffer.BlockCopy(chunk, within, result, written, copy);
                written += copy;
            }
        }
        return result;
    }

    private byte[] GetDecompressedChunk(int chunkIdx) => _chunkCache.GetOrAdd(chunkIdx, DecodeChunk);

    private byte[] DecodeChunk(int chunkIdx)
    {
        if (_chunkOffsets is null || (uint)chunkIdx >= (uint)_chunkOffsets.Length)
            throw new InvalidDataException("Invalid compressed chunk index.");
        int physical = _chunkOffsets[chunkIdx];
        if (physical < 0 || physical > _source.Length - 4)
            throw new InvalidDataException("Invalid compressed chunk offset.");
        int compressedSize = BinaryPrimitives.ReadInt32LittleEndian(_source.Read(physical, 4));
        if (compressedSize <= 0 || compressedSize > MaxCompressedChunkBytes || compressedSize > _source.Length - physical - 4)
            throw new InvalidDataException("Invalid compressed chunk size.");
        using var ms = new MemoryStream(_source.Read(physical + 4, compressedSize), writable: false);
        using var zlib = new ZLibStream(ms, CompressionMode.Decompress);
        byte[] decoded = new byte[ChunkSize];
        int length = 0;
        while (length < decoded.Length)
        {
            int read = zlib.Read(decoded.AsSpan(length));
            if (read == 0) break;
            length += read;
        }
        if (zlib.ReadByte() != -1 || length == 0 ||
            (chunkIdx != _chunkOffsets.Length - 1 && length != ChunkSize))
            throw new InvalidDataException("Invalid decompressed chunk length.");
        if (length != decoded.Length) Array.Resize(ref decoded, length);
        return decoded;
    }

    public byte[] GetPayload(ExportEntry export) => ReadVirtual(export.SerialOffset, export.SerialSize);
    public byte[] GetPayload(int exportRef) => GetPayload(Exports[exportRef - 1]);

    public ExportEntry? GetExport(int reference) =>
        reference > 0 && reference <= Exports.Count ? Exports[reference - 1] : null;

    public ImportEntry? GetImport(int reference) =>
        reference < 0 && -reference <= Imports.Count ? Imports[-reference - 1] : null;

    public string GetObjectName(int reference)
    {
        if (reference == 0) return "None";
        if (reference > 0 && reference <= Exports.Count) return Exports[reference - 1].Name;
        if (reference < 0 && -reference <= Imports.Count) return Imports[-reference - 1].Name;
        return $"<invalid:{reference}>";
    }

    public string GetClassName(ExportEntry export) =>
        export.ClassIndex == 0 ? "Class" : GetObjectName(export.ClassIndex);

    public string GetClassName(int reference)
    {
        if (reference == 0) return "None";
        if (reference > 0 && reference <= Exports.Count) return GetClassName(Exports[reference - 1]);
        if (reference < 0 && -reference <= Imports.Count) return Imports[-reference - 1].ClassName;
        return "Unknown";
    }

    public string GetFullName(int reference)
    {
        if (reference == 0) return "None";
        var parts = new List<string>(4);
        int cur = reference;
        for (int guard = 0; guard < 16 && cur != 0; guard++)
        {
            if (cur > 0 && cur <= Exports.Count)
            {
                var exp = Exports[cur - 1];
                parts.Add(exp.Name);
                cur = exp.Outer;
            }
            else if (cur < 0 && -cur <= Imports.Count)
            {
                var imp = Imports[-cur - 1];
                parts.Add(imp.Name);
                cur = imp.Outer;
            }
            else break;
        }
        parts.Reverse();
        return string.Join('.', parts);
    }

    public string GetOuterName(int reference)
    {
        if (reference > 0 && reference <= Exports.Count)
        {
            int outer = Exports[reference - 1].Outer;
            return outer == 0 ? PackageName : GetObjectName(outer);
        }
        if (reference < 0 && -reference <= Imports.Count)
        {
            int outer = Imports[-reference - 1].Outer;
            return outer == 0 ? PackageName : GetObjectName(outer);
        }
        return PackageName;
    }
}
