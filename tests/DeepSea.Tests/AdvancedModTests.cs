using DeepSea.Core;
using DeepSea.Packages;
using System.Text.Json;

namespace DeepSea.Tests;

internal static class AdvancedModTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        var result = ModLua.Run("return openbs_map .. ':' .. openbs_mod_id", "Fixture.bsm", "fixture");
        check("openbs_lua_event", result.Success && result.Message == "Fixture.bsm:fixture", null);
        check("openbs_lua_api", ModLua.Run("if openbs_api_version == 1 then return 'ok' end", "m", "id").Message == "ok", null);
        check("openbs_lua_no_io", !ModLua.Run("return io.open('file')", "m", "id").Success, null);
        check("openbs_lua_no_os", !ModLua.Run("return os.time()", "m", "id").Success, null);
        check("openbs_lua_no_require", !ModLua.Run("return require('x')", "m", "id").Success, null);
        check("openbs_lua_loop_budget", !ModLua.Run("while true do end", "m", "id").Success, null);
        check("openbs_lua_invalid_return", !ModLua.Run("return {}", "m", "id").Success, null);
        check("openbs_lua_source_limit", !ModLua.Run(new string(' ', 65537), "m", "id").Success, null);
        string root = Directory.CreateTempSubdirectory("openbs-deps-").FullName;
        try
        {
            void Mod(string id, string[] requires)
            {
                string folder = Directory.CreateDirectory(Path.Combine(root, id)).FullName;
                File.WriteAllText(Path.Combine(folder, "mod.json"), JsonSerializer.Serialize(new { schema=1, id, name=id, version="1", requires }));
            }
            Mod("base", []); Mod("child", ["base"]); Mod("cycle-a", ["cycle-b"]); Mod("cycle-b", ["cycle-a"]); Mod("missing", ["absent"]);
            var catalog = ModCatalog.Discover(root);
            check("openbs_deps_order", catalog.Resolve(["base", "child"]).ActiveMods.Count == 2, null);
            check("openbs_deps_wrong_order", catalog.Resolve(["child","base"]).ActiveMods.Count == 1, null);
            check("openbs_deps_disabled", catalog.Resolve(["child"]).ActiveMods.Count == 0, null);
            check("openbs_deps_cycle", catalog.Resolve(["cycle-a","cycle-b"]).ActiveMods.Count == 0, null);
            check("openbs_deps_missing", catalog.Resolve(["missing"]).Conflicts.Count == 1, null);
            check("openbs_scripts_off_default", !catalog.Resolve(["base"]).AllowScripts, null);
        }
        finally { Directory.Delete(root, true); }
    }
}
