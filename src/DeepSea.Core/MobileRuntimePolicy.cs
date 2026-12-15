using System.Numerics;

namespace DeepSea.Core;

public enum MobileTouchRole { None, Move, Look, Jump, Crouch, Interact, Primary, Secondary, Pause, NextItem }

/// <summary>Normalized screen zones and independent touch ownership. No simulated desktop key events.</summary>
public sealed class MobileTouchState
{
    private readonly Dictionary<int, (MobileTouchRole Role, Vector2 Origin)> _contacts = new();
    public Vector2 Move { get; private set; }
    public bool Jump => Has(MobileTouchRole.Jump);
    public bool Crouch => Has(MobileTouchRole.Crouch);
    public bool Has(MobileTouchRole role) => _contacts.Values.Any(contact => contact.Role == role);

    public static MobileTouchRole Classify(Vector2 p)
    {
        if (!float.IsFinite(p.X) || !float.IsFinite(p.Y) || p.X < 0 || p.X > 1 || p.Y < 0 || p.Y > 1)
            return MobileTouchRole.None;
        if (p.X >= 0.88f && p.Y <= 0.15f) return MobileTouchRole.Pause;
        if (p.X < 0.43f && p.Y >= 0.50f) return MobileTouchRole.Move;
        if (p.Y >= 0.80f && p.X >= 0.66f && p.X < 0.83f) return MobileTouchRole.Crouch;
        if (p.X >= 0.83f && p.Y >= 0.80f) return MobileTouchRole.Jump;
        if (p.X >= 0.83f && p.Y >= 0.63f) return MobileTouchRole.Interact;
        if (p.X >= 0.83f && p.Y >= 0.46f) return MobileTouchRole.Primary;
        if (p.X >= 0.83f && p.Y >= 0.29f) return MobileTouchRole.Secondary;
        if (p.X >= 0.83f && p.Y >= 0.15f) return MobileTouchRole.NextItem;
        return MobileTouchRole.Look;
    }

    public MobileTouchRole Begin(int index, Vector2 position)
    {
        if (index < 0 || _contacts.ContainsKey(index)) return MobileTouchRole.None;
        var role = Classify(position);
        if (role == MobileTouchRole.None || Has(role)) return MobileTouchRole.None;
        _contacts.Add(index, (role,position));
        return role;
    }

    public MobileTouchRole Drag(int index, Vector2 position)
    {
        if (!_contacts.TryGetValue(index, out var contact) ||
            !float.IsFinite(position.X) || !float.IsFinite(position.Y)) return MobileTouchRole.None;
        if (contact.Role == MobileTouchRole.Move)
        {
            Vector2 v = (position - contact.Origin) * new Vector2(8f,5f);
            float length = v.Length();
            Move = !float.IsFinite(length) || length < 0.12f ? Vector2.Zero : v / Math.Max(1f,length);
        }
        return contact.Role;
    }

    public void End(int index)
    {
        if (_contacts.Remove(index,out var contact) && contact.Role == MobileTouchRole.Move)
            Move = Vector2.Zero;
    }

    public void Reset() { _contacts.Clear(); Move = Vector2.Zero; }
}

public static class MobileRuntimePolicy
{
    public const long MiB = 1024L * 1024L;
    public static long PcmCacheBytes(bool mobile) => (mobile ? 24 : 48) * MiB;
    public static long EmbeddedCacheBytes(bool mobile) => (mobile ? 12 : 24) * MiB;
    public static int DecodeSlots(bool mobile) => mobile ? 1 : 2;
    public static int OptionalQueue(bool mobile) => mobile ? 24 : 64;
    public static int TotalQueue(bool mobile) => mobile ? 64 : 128;
    public static long RetainedPcmBytes(bool mobile,long requested) => mobile ? Math.Min(requested,8*MiB) : requested;

    // Future compression preference only: runtime uploads remain portable RGBA until
    // encoder availability and the selected GPU format have been verified.
    public static string PreferredTextureFamily(string? platform) =>
        string.Equals(platform,"iOS",StringComparison.OrdinalIgnoreCase) ? "ASTC" :
        string.Equals(platform,"Android",StringComparison.OrdinalIgnoreCase) ? "ETC2" : "BC/DXT";

    public static bool OwnsBackgroundPause(bool alreadyPaused, bool alreadyOwned) =>
        alreadyOwned || !alreadyPaused;
}
