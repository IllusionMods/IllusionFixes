using System.Collections.Generic;
using System.Reflection.Emit;
using BepInEx;
using Common;
using HarmonyLib;
using Studio;

namespace IllusionFixes
{
    [BepInProcess(Constants.StudioProcessName)]
    [BepInPlugin(GUID, PluginName, Constants.PluginsVersion)]
    public partial class StudioOptimizations : BaseUnityPlugin
    {
        /// <summary>
        /// Fix the ambient occlusion toggle not being saved to the scene. The game writes its value to the vignette setting by mistake.
        /// </summary>
        [HarmonyTranspiler]
        [HarmonyPatch(typeof(SystemButtonCtrl.AmplifyOcculusionEffectInfo), nameof(SystemButtonCtrl.AmplifyOcculusionEffectInfo.OnValueChangedEnable))]
        private static IEnumerable<CodeInstruction> FixAmbientOcclusionToggle(IEnumerable<CodeInstruction> instructions)
        {
            return new CodeMatcher(instructions)
                .MatchForward(false, new CodeMatch(OpCodes.Stfld, AccessTools.Field(typeof(SceneInfo), nameof(SceneInfo.enableVignette))))
                .SetOperandAndAdvance(AccessTools.Field(typeof(SceneInfo), nameof(SceneInfo.enableAOE)))
                .Instructions();
        }
    }
}
