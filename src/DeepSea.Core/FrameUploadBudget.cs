namespace DeepSea.Core;

/// <summary>Soft per-frame prewarm admission; not a GPU fence or a physical VRAM allocator.</summary>
public sealed class FrameUploadBudget
{
    public const long MiB = 1024L * 1024;
    public const long MaxPayload = 16 * MiB;
    public const int MaxFrames = 120;
    public long SubmittedBytes { get; private set; }
    public int Frames { get; private set; }
    public int SubmittedItems { get; private set; }
    public bool Finished => Frames >= MaxFrames || SubmittedBytes >= MaxPayload;
    public static long VideoLimit(string? value) =>
        long.TryParse(value, out long mib) && mib >= 128 && mib <= 16384 ? mib * MiB : 512 * MiB;

    public long BeginFrame(double deltaSeconds, double estimatedVideoBytes, long videoLimit)
    {
        if (Finished) return 0;
        Frames++;
        if (!double.IsFinite(deltaSeconds) || deltaSeconds <= 0 || deltaSeconds > 1.0 / 30 ||
            !double.IsFinite(estimatedVideoBytes) || estimatedVideoBytes < 0 ||
            videoLimit <= 0 || estimatedVideoBytes >= videoLimit) return 0;
        long pace = deltaSeconds <= 1.0 / 60 ? 2 * MiB : MiB;
        long room = (long)Math.Min(MaxPayload, videoLimit - estimatedVideoBytes);
        return Math.Max(0, Math.Min(pace, Math.Min(room, MaxPayload - SubmittedBytes)));
    }
    public void Record(long bytes)
    {
        if (bytes <= 0 || bytes > MaxPayload - SubmittedBytes)
            throw new ArgumentOutOfRangeException(nameof(bytes));
        SubmittedBytes += bytes;
        SubmittedItems++;
    }
}
