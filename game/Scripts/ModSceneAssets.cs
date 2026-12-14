using DeepSea.Packages;
using Godot;

namespace DeepSea.Game;

internal static class ModSceneAssets
{
    internal static void Attach(Node3D root,string map,ModPlan? plan)
    {
        if (plan is null) return;
        foreach (var prop in plan.ActiveMods.SelectMany(m=>m.Props).Where(p=>string.Equals(p.Map,map,StringComparison.OrdinalIgnoreCase)).Take(8))
        {
            Node? node = null;
            try
            {
                if(new FileInfo(prop.Path).Length>ModAssetRules.MaxGlbBytes) continue;
                byte[] bytes=System.IO.File.ReadAllBytes(prop.Path);
                if(!ModAssetRules.ValidGlb(bytes)) continue;
                using var document=new GltfDocument();
                using var state=new GltfState();
                if(document.AppendFromBuffer(bytes,"",state)!=Error.Ok) continue;
                node=document.GenerateScene(state);
                if(node is not Node3D model) continue;
                var holder=new Node3D { Name="OpenBSModProp", Position=new Vector3(prop.X,prop.Y,prop.Z), Scale=Vector3.One*prop.Scale };
                // Imported scenes are decorative; the validated subset has no scripts, skins or cameras.
                holder.AddChild(model);
                root.AddChild(holder);
                node=null;
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
            { GD.PushWarning("OpenBS decorative model import failed."); }
            finally { if(node is not null && GodotObject.IsInstanceValid(node)) node.Free(); }
        }
    }
}
