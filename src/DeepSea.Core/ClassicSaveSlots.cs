namespace DeepSea.Core;

public sealed record ClassicSaveEntry(int Slot, bool Backup, string Map, DateTime WrittenUtc);

/// <summary>Fixed, bounded OpenBS slots; no arbitrary filenames or retail-save import.</summary>
public static class ClassicSaveSlots
{
    public const int ManualCount=3;
    public static string FilePath(string directory,int slot)
    {
        if(slot<0 || slot>ManualCount) throw new ArgumentOutOfRangeException(nameof(slot));
        return Path.Combine(directory,slot==0?"quicksave.json":$"slot-{slot}.json");
    }
    public static PlayerSaveState? Read(string directory,int slot,bool backup=false) =>
        QuickSaveStore.ReadExact(FilePath(directory,slot)+(backup?".bak":""));

    public static void Write(string directory,int slot,PlayerSaveState save) =>
        QuickSaveStore.Write(FilePath(directory,slot),save);

    public static IReadOnlyList<ClassicSaveEntry> List(string directory)
    {
        var entries=new List<ClassicSaveEntry>();
        for(int slot=0;slot<=ManualCount;slot++)
        {
            string path=FilePath(directory,slot);
            var save=QuickSaveStore.ReadExact(path);
            bool backup=false;
            if(save is null)
            {
                path+=".bak";
                backup=true;
                save=QuickSaveStore.ReadExact(path);
            }
            if(save is null) continue;
            entries.Add(new(slot,backup,save.MapName,File.GetLastWriteTimeUtc(path)));
        }
        return entries.OrderByDescending(e=>e.WrittenUtc).ThenBy(e=>e.Slot).ToArray();
    }
}
