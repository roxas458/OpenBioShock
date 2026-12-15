namespace DeepSea.Core;

public static class MobilePreviewPolicy
{
    public const long MaxLogBytes=256*1024;
    public static bool RotateLog(long bytes) => bytes>=MaxLogBytes;
    // Only controlled diagnostic identifiers and bounded ASCII values; never log source paths.
    public static string CleanLogValue(string? value) =>
        new string((value ?? "").Take(120).Select(c=>char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '_').ToArray());
}
