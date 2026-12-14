using MoonSharp.Interpreter;

namespace DeepSea.Core;

public sealed record ModLuaResult(bool Success, string Message);

/// <summary>Restricted, opt-in Lua event evaluation. In-process, not an OS security boundary.</summary>
public static class ModLua
{
    public const int ApiVersion = 1;
    public const int SourceLimit = 65536;
    public static ModLuaResult Run(string source, string map, string modId, string eventName = "map_loaded")
    {
        if (source.Length > SourceLimit) return new(false, "Script exceeds source limit.");
        try
        {
            var script = new Script(CoreModules.None);
            // No CLR objects, filesystem, networking, loaders or standard libraries are exposed.
            script.Globals["openbs_api_version"] = DynValue.NewNumber(ApiVersion);
            script.Globals["openbs_event"] = DynValue.NewString(eventName);
            script.Globals["openbs_map"] = DynValue.NewString(map);
            script.Globals["openbs_mod_id"] = DynValue.NewString(modId);
            var coroutine = script.CreateCoroutine(script.LoadString(source));
            coroutine.Coroutine.AutoYieldCounter = 10000;
            var value = coroutine.Coroutine.Resume();
            if (coroutine.Coroutine.State != CoroutineState.Dead)
                return new(false, "Script instruction budget exceeded.");
            if (value.Type == DataType.Nil || value.Type == DataType.Void) return new(true, "");
            if (value.Type != DataType.String) return new(false, "Expected a string or nil.");
            string message = value.String;
            if (message.Length > 256 || message.Any(char.IsControl)) return new(false, "Invalid script message.");
            return new(true, message);
        }
        catch (InterpreterException) { return new(false, "Lua syntax or runtime error."); }
    }
}
