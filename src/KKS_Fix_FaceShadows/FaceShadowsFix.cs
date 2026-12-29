using BepInEx;
using BepInEx.Logging;
using Common;
using HarmonyLib;

namespace IllusionFixes
{
    [BepInPlugin(PluginGUID, PluginName, Constants.PluginsVersion)]
    public class FaceShadowsFix : BaseUnityPlugin
    {
        public const string PluginGUID = "Fix_FaceShadows";
        public const string PluginName = "Face Shadows Fix";
        internal static new ManualLogSource Logger;

        private void Awake()
        {
            Logger = base.Logger;
            Harmony.CreateAndPatchAll(typeof(Hooks));
        }

        internal static class Hooks
        {
            //Adjust shadows to be consistent with Koikatsu
            [HarmonyPostfix, HarmonyPatch(typeof(ChaControl), nameof(ChaControl.ChangeHeadNoAsync))]
            internal static void ChangeHeadNoAsync(ChaControl __instance)
            {
                if (__instance == null)
                    return;

                //Allows the face to receive shadows
                if (__instance.rendFace != null && __instance.rendFace.sharedMaterial != null)
                    __instance.rendFace.sharedMaterial.SetFloat("_FaceNormalG", 0);

                //Disable receive shadows for eye parts
                if (__instance.rendEye != null)
                {
                    for (var i = 0; i < __instance.rendEye.Length; i++)
                    {
                        if (__instance.rendEye[i] != null)
                            __instance.rendEye[i].receiveShadows = false;
                    }
                }

                if (__instance.rendEyeW != null)
                {
                    for (var i = 0; i < __instance.rendEyeW.Length; i++)
                    {
                        if (__instance.rendEyeW[i] != null)
                            __instance.rendEyeW[i].receiveShadows = false;
                    }
                }

                if (__instance.rendEyelineUp != null)
                    __instance.rendEyelineUp.receiveShadows = false;
                if (__instance.rendEyelineDown != null)
                    __instance.rendEyelineDown.receiveShadows = false;
            }
        }
    }
}
