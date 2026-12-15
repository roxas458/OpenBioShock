using System.Text.Json.Serialization;

namespace DeepSea.Core;

[JsonSerializable(typeof(PlayerSaveState))]
internal partial class QuickSaveJsonContext : JsonSerializerContext { }
