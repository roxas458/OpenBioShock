using DeepSea.Core;
using DeepSea.Packages;
using Godot;

namespace DeepSea.Game;

internal static class RemasteredSceneryOverlayBuilder
{
    private sealed record MeshVariant(ArrayMesh Mesh, IReadOnlyList<int> Skins, bool CastsShadow, bool InstanceEligible);

    internal static (int Static, int Skeletal) Attach(Node3D levelRoot, RemasteredSceneryOverlay? overlay,
        SkyZoneInfoData? skyZone, SubViewport? skyViewport)
    {
        if (overlay is null || (overlay.StaticInstances.Count == 0 && overlay.SkeletalInstances.Count == 0))
            return default;

        // Export indices are local to the Remastered package, including material and texture keys.
        var materials = new GodotMaterialFactory();
        Node3D? root = null, skyRoot = null;
        bool instanceStatic = System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_STATIC_INSTANCING") == "1";
        bool mobile = GeometryRenderPolicy.MobileProfile(System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_RENDER_PROFILE"));
        bool generateLod = System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_STATIC_LOD") == "1";
        int batchedPlacements = 0, batchNodes = 0, lodSurfaces = 0;
        int statics = AddInstances(overlay.StaticInstances, (meshRef, skins, inSky) =>
        {
            var data = overlay.StaticMeshes[meshRef];
            return BuildMesh(data.Positions, data.Normals, data.Uvs, data.Indices, skins, inSky,
                data.Sections.Select(s => (s.MaterialIndex, s.MaterialRef, s.FirstIndex, s.TriangleCount)), allowLod: generateLod);
        }, allowInstancing: instanceStatic);
        int skeletals = AddInstances(overlay.SkeletalInstances, (meshRef, skins, inSky) =>
        {
            var data = overlay.SkeletalMeshes[meshRef];
            return BuildMesh(data.Positions, data.Normals, data.Uvs, data.Indices, skins, inSky,
                data.Sections.Select(s => (s.MaterialIndex, s.MaterialRef, s.FirstIndex, s.TriangleCount)));
        });
        if (root is not null)
            levelRoot.AddChild(root);
        if (skyRoot is not null && skyZone is not null && overlay.SkyZonePosition is { } sourceOrigin)
        {
            // Sky geometry is authored relative to each edition's sky camera.
            skyRoot.Position = ToGodot(skyZone.Position - sourceOrigin);
            skyViewport!.AddChild(skyRoot);
        }
        if (instanceStatic) GD.Print($"[OpenBS instancing] placements={batchedPlacements} groups={batchNodes}");
        if (generateLod) GD.Print($"[OpenBS lod] simplified surfaces={lodSurfaces}");
        return (statics, skeletals);

        int AddInstances(IReadOnlyList<RemasteredSceneryPlacement> placements,
            Func<int, IReadOnlyList<int>, bool, MeshVariant> buildMesh, bool allowInstancing = false)
        {
            int count = 0;
            foreach (var group in placements.GroupBy(p => (p.MeshRef,
                         InSky: skyViewport is not null && skyZone is not null &&
                             SkyZoneRenderer.IsSkyZonePosition(p.Position, overlay.SkyZonePosition))))
            {
                var variants = new List<MeshVariant>();
                var batches = new Dictionary<(int Variant, uint Layers, int X, int Y, int Z), List<(string Name, Transform3D Transform)>>();
                foreach (var placement in group)
                {
                    var basis = new Basis(ToGodot(placement.BasisX), ToGodot(placement.BasisY), ToGodot(placement.BasisZ));
                    var transform = new Transform3D(basis, ToGodot(placement.Position));
                    if (!transform.IsFinite() || basis.Determinant() == 0f)
                        continue;

                    var skins = placement.MaterialOverrideRefs;
                    var variant = variants.Find(v => v.Skins.SequenceEqual(skins));
                    if (variant is null)
                    {
                        variant = buildMesh(group.Key.MeshRef, skins, group.Key.InSky);
                        variants.Add(variant);
                    }
                    if (variant.Mesh.GetSurfaceCount() == 0)
                        continue;

                    var target = group.Key.InSky ? skyRoot ??= new Node3D { Name = "RemasteredSceneryOverlay" }
                        : root ??= new Node3D { Name = "RemasteredSceneryOverlay" };
                    uint layers = Ue2PbrMaterialRules.ComputeSpecialLitActorLayers(placement.SpecialLitChannel);
                    if (allowInstancing && !group.Key.InSky && variant.InstanceEligible &&
                        GeometryRenderPolicy.TryInstanceCell(placement.Position, basis.Determinant(), out var cell))
                    {
                        var key = (variants.IndexOf(variant), layers, cell.X, cell.Y, cell.Z);
                        if (!batches.TryGetValue(key, out var list)) batches[key] = list = new();
                        list.Add((placement.ActorName, transform));
                    }
                    else AddSingle(target, variant, layers, placement.ActorName, transform);
                    count++;
                }
                foreach (var (key, list) in batches)
                {
                    var variant = variants[key.Variant];
                    for (int start = 0; start < list.Count; start += GeometryRenderPolicy.InstanceMaximum)
                    {
                        int n = Math.Min(GeometryRenderPolicy.InstanceMaximum, list.Count - start);
                        if (n < GeometryRenderPolicy.InstanceMin(mobile))
                        {
                            for (int i = 0; i < n; i++)
                                AddSingle(root!, variant, key.Layers, list[start+i].Name, list[start+i].Transform);
                            continue;
                        }
                        var multimesh = new MultiMesh
                        {
                            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                            Mesh = variant.Mesh,
                            InstanceCount = n
                        };
                        for (int i = 0; i < n; i++) multimesh.SetInstanceTransform(i, list[start+i].Transform);
                        root!.AddChild(new MultiMeshInstance3D
                        {
                            Name = $"OpenBSBatch_{batchNodes}",
                            Multimesh = multimesh, Layers = key.Layers,
                            CastShadow = variant.CastsShadow ? GeometryInstance3D.ShadowCastingSetting.On
                                : GeometryInstance3D.ShadowCastingSetting.Off
                        });
                        batchNodes++;
                        batchedPlacements += n;
                    }
                }
            }
            return count;
        }

        static void AddSingle(Node3D target, MeshVariant variant, uint layers, string name, Transform3D transform)
        {
            target.AddChild(new MeshInstance3D { Name = name, Transform = transform, Layers = layers,
                Mesh = variant.Mesh, CastShadow = variant.CastsShadow ? GeometryInstance3D.ShadowCastingSetting.On
                    : GeometryInstance3D.ShadowCastingSetting.Off });
        }

        MeshVariant BuildMesh(System.Numerics.Vector3[] positions, System.Numerics.Vector3[] normals,
            System.Numerics.Vector2[] uvs, int[] indices, IReadOnlyList<int> skins, bool inSky,
            IEnumerable<(int Slot, int MaterialRef, int Start, int Triangles)> sections, bool allowLod = false)
        {
            var mesh = new ArrayMesh();
            bool partialSkyPatch = inSky && SkyZoneRenderer.IsPartialSkyPatch(positions);
            bool castsShadow = false;
            bool instanceEligible = !inSky;
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = Array.ConvertAll(positions, ToGodot);
            arrays[(int)Mesh.ArrayType.Normal] = Array.ConvertAll(normals, ToGodot);
            arrays[(int)Mesh.ArrayType.TexUV] = Array.ConvertAll(uvs, uv => new Vector2(uv.X, uv.Y));
            foreach (var section in sections)
            {
                int materialRef = (uint)section.Slot < (uint)skins.Count && skins[section.Slot] > 0
                    ? skins[section.Slot] : section.MaterialRef;
                if (overlay.Materials.TryGetValue(materialRef, out var material) && GodotMaterialFactory.IsHiddenEditorMaterial(material))
                    continue;

                if (material is null || !BspRenderBatcher.Eligible(material) || material.OpacityTextureRef > 0 || material.DistortionStrength > 0)
                    instanceEligible = false;
                var surfaceIndices = indices.AsSpan(section.Start, section.Triangles * 3).ToArray();
                if (Array.Exists(surfaceIndices, i => (uint)i >= (uint)positions.Length))
                    continue;
                arrays[(int)Mesh.ArrayType.Index] = surfaceIndices;
                int surface = mesh.GetSurfaceCount();
                using var lods = new Godot.Collections.Dictionary();
                if (allowLod && !inSky && material is not null && BspRenderBatcher.Eligible(material) &&
                    material.OpacityTextureRef <= 0 && material.DistortionStrength <= 0)
                {
                    if (StaticLodSimplifier.TrySimplify(positions,normals,uvs,surfaceIndices,0.08f,out var medium))
                        lods[medium.Error] = medium.Indices;
                    if (StaticLodSimplifier.TrySimplify(positions,normals,uvs,surfaceIndices,0.16f,out var far) &&
                        (lods.Count == 0 || (far.Error > medium.Error && far.Indices.Length < medium.Indices.Length)))
                        lods[far.Error] = far.Indices;
                }
                if (lods.Count > 0)
                {
                    mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, lods: lods);
                    lodSurfaces++;
                }
                else mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
                // Use the portal renderer's dome and cloud materials in its independent world.
                // Other surfaces (including modulating decals) keep their authored blend mode.
                var surfaceMaterial = inSky && material?.BlendMode is MaterialBlendMode.Opaque or
                    MaterialBlendMode.Transparent or MaterialBlendMode.Translucent
                    ? SkyZoneRenderer.BuildSkyMaterial(materialRef, overlay, skyZone!, partialSkyPatch, materials)
                    : materials.GetOrCreate(materialRef, overlay);
                mesh.SurfaceSetMaterial(surface, surfaceMaterial);
                if (material is null || (material.ShaderKind is not (MaterialShaderKind.LightBeam or MaterialShaderKind.Fluid) &&
                    material.BlendMode is not (MaterialBlendMode.Translucent or MaterialBlendMode.Additive)))
                    castsShadow = true;
            }
            return new MeshVariant(mesh, skins, castsShadow && !inSky, instanceEligible);
        }
    }

    private static Vector3 ToGodot(System.Numerics.Vector3 vector) => new(vector.X, vector.Y, vector.Z);
}
