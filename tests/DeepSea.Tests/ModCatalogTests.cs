using DeepSea.Packages;
using System.Text.Json;

namespace DeepSea.Tests;

internal static class ModCatalogTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        string root = Directory.CreateTempSubdirectory("openbs-mods-").FullName;
        try
        {
            byte[] png = new byte[33];
            new byte[] {137,80,78,71,13,10,26,10,0,0,0,13,73,72,68,82,0,0,0,1,0,0,0,1}.CopyTo(png,0);
            void Mod(string folder, string id, string path)
            {
                string dir = Directory.CreateDirectory(Path.Combine(root, folder)).FullName;
                File.WriteAllBytes(Path.Combine(dir, "test.png"), png);
                File.WriteAllText(Path.Combine(dir, "mod.json"), JsonSerializer.Serialize(new { schema=1, id, name=id, version="1.0", textures=new Dictionary<string,string>{{"Fixture.Texture",path}} }));
            }
            Mod("a","first","test.png");
            Mod("b","second","test.png");
            Mod("bad","bad","../a/test.png");
            Mod("dup1","duplicate","test.png");
            Mod("dup2","duplicate","test.png");
            var catalog = ModCatalog.Discover(root);
            check("openbs_mod_discovery", catalog.Mods.Count == 2, null);
            check("openbs_mod_duplicate_and_traversal", catalog.Diagnostics.Count == 2, null);
            check("openbs_mod_disabled_default", catalog.Resolve([]).Textures.Count == 0, null);
            var plan = catalog.Resolve(["first","second"]);
            check("openbs_mod_priority", plan.Textures["fixture.texture"].EndsWith(Path.Combine("b","test.png")), null);
            check("openbs_mod_conflicts", plan.Conflicts.Count == 1, null);
            check("openbs_mod_reverse_priority", catalog.Resolve(["second","first"]).Textures["Fixture.Texture"].EndsWith(Path.Combine("a","test.png")), null);
            check("openbs_mod_missing_id", catalog.Resolve(["missing"]).Conflicts.Count == 1, null);
            check("openbs_mod_repeat_id", catalog.Resolve(["first","first"]).Conflicts.Count == 0, null);
            check("openbs_mod_png_header", ModCatalog.ValidPngHeader(png), null);
            png[18]=32;
            check("openbs_mod_png_limit", !ModCatalog.ValidPngHeader(png), null);
        }
        finally { Directory.Delete(root, true); }
    }
}
