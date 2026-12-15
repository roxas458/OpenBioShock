using Microsoft.Win32.SafeHandles;

namespace DeepSea.Packages;

/// <summary>Immutable local resource snapshot: small packages in memory, large packages read on demand.
/// SafeFileHandle owns the handle and releases it when unreachable; no caller lifetime changes.</summary>
internal sealed class PackageByteSource : IDisposable
{
    internal const int MemoryThreshold = 16 * 1024 * 1024;
    private readonly byte[]? _bytes;
    private readonly SafeFileHandle? _handle;
    internal int Length { get; }
    internal bool IsFileBacked => _handle is not null;

    internal PackageByteSource(string path, int threshold = MemoryThreshold)
    {
        var handle = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, FileOptions.RandomAccess);
        try
        {
            long length = RandomAccess.GetLength(handle);
            if (length < 0 || length > int.MaxValue) throw new InvalidDataException("Package exceeds supported physical size.");
            Length = (int)length;
            if (Length <= threshold)
            {
                _bytes = new byte[Length];
                ReadExact(handle, 0, _bytes);
                handle.Dispose();
            }
            else _handle = handle;
        }
        catch { handle.Dispose(); throw; }
    }

    private static void ReadExact(SafeFileHandle handle, int offset, Span<byte> destination)
    {
        int done = 0;
        while (done < destination.Length)
        {
            int read = RandomAccess.Read(handle, destination[done..], (long)offset + done);
            if (read <= 0) throw new InvalidDataException("Package changed or ended during read.");
            done += read;
        }
    }

    internal void ReadInto(int offset, Span<byte> destination)
    {
        if (offset < 0 || offset > Length || destination.Length > Length - offset)
            throw new InvalidDataException("Physical package read out of range.");
        if (_bytes is not null) _bytes.AsSpan(offset, destination.Length).CopyTo(destination);
        else ReadExact(_handle!, offset, destination);
    }

    internal byte[] Read(int offset, int count)
    {
        if (offset < 0 || count < 0 || offset > Length || count > Length - offset)
            throw new InvalidDataException("Physical package read out of range.");
        var result = new byte[count];
        ReadInto(offset, result);
        return result;
    }

    public void Dispose() => _handle?.Dispose();
}
