using System.Reflection.Emit;
using BepInEx;
using BepInEx.Logging;
using BepInEx.NET.Common;
using BepInExResoniteShim;
using FrooxEngine;
using HarmonyLib;

namespace RemoveComponentAttacherRestriction;

[ResonitePlugin(PluginMetadata.GUID, PluginMetadata.NAME, PluginMetadata.VERSION, PluginMetadata.AUTHORS, PluginMetadata.REPOSITORY_URL)]
[BepInDependency(BepInExResoniteShim.PluginMetadata.GUID, BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BasePlugin
{
#nullable disable
    internal static new ManualLogSource Log;
#nullable enable

    public override void Load()
    {
        Log = base.Log;
        HarmonyInstance.PatchAll();
    }
    
    [HarmonyPatch(typeof(SceneInspector), "OnAttachComponentPressed")]
    class RemoveComponentAttacherRestrictionPatch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> codes)
        {
            foreach (var code in codes)
            {
                if(code.opcode== OpCodes.Brfalse)
                {
                    code.opcode = OpCodes.Pop;
                }
                yield return code;
            }
        }
    }
}
