namespace DeepSea.Core;

public static class ScriptRuntimeGuards
{
    public static double DueTime(double now, double delay)
    {
        if (!double.IsFinite(now) || now < 0) throw new ArgumentOutOfRangeException(nameof(now));
        if (double.IsNaN(delay) || delay < 0) delay = 0;
        return Math.Min(double.MaxValue, now + delay);
    }

    public static bool CanWaitFor(int parent, int child, Func<int,int?> nextDependency)
    {
        var seen = new HashSet<int>();
        int? next = child;
        while (next is int target)
        {
            if (target == parent || !seen.Add(target)) return false;
            next = nextDependency(target);
        }
        return true;
    }
}
