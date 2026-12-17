namespace DeepSea.Core;

/// <summary>Single in-flight CPU-only preparation. Call from one owning thread.</summary>
public sealed class StreamingPreparation<T> where T : class
{
    private Task<T>? _task;
    private Task? _retired;
    public bool Busy => _task is not null || _retired is { IsCompleted: false };
    public bool Ready => _task?.IsCompleted == true;
    public bool TryStart(Func<T> prepare)
    {
        if (Busy) return false;
        _retired = null;
        _task = Task.Run(prepare);
        return true;
    }
    public T Take()
    {
        if (_task is not { IsCompleted: true } task)
            throw new InvalidOperationException("Preparation is not complete.");
        _task = null;
        return task.GetAwaiter().GetResult();
    }
    public void Abandon()
    {
        if (_task is not { } task) return;
        _task = null;
        // Do not overlap a retired heavy worker with the next preparation.
        // Observe exceptions and keep only its completion task, not the result.
        _retired = task.ContinueWith(t => { if (t.IsFaulted) _ = t.Exception; }, CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
    }
}

/// <summary>Conservative CPU staging admission. Unknown capacity disables speculative staging.</summary>
public static class StreamingMemoryPolicy
{
    public const long MiB = 1024L * 1024;
    public static bool CanStage(long memoryLoad, long highMemoryThreshold, long managedBytes, long totalAvailable)
    {
        if (memoryLoad < 0 || managedBytes < 0 || highMemoryThreshold <= 0 || totalAvailable <= 0) return false;
        long remaining = highMemoryThreshold - memoryLoad;
        return remaining >= 512 * MiB && managedBytes <= totalAvailable / 3;
    }
    public static long AudioCacheTarget(long memoryLoad, long highMemoryThreshold) =>
        highMemoryThreshold > 0 && memoryLoad >= highMemoryThreshold - highMemoryThreshold / 5
            ? 12 * MiB : 24 * MiB;
}
