using BepInEx;
using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace ParalivesGraphicAdvanced
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "com.ankergames.paralives.graphicadvanced";
        public const string NAME = "Paralives Graphic Advanced";
        public const string VERSION = "1.0.0";

        private Harmony harmony;

        private void Awake()
        {
            Logger.LogInfo($"=== {NAME} v{VERSION} ===");
            Logger.LogInfo("Initializing graphics patches...");

            try
            {
                harmony = new Harmony(GUID);

                // ============================================================
                // CHIẾN LƯỢC MỚI: Patch SETTER Screen.fullScreen
                // Dù code nào trong game set fullScreen = false, ta ép thành true
                // ============================================================

                // 1. Patch Screen.set_fullScreen - ép luôn true
                var setFullScreen = typeof(Screen).GetProperty("fullScreen",
                    BindingFlags.Public | BindingFlags.Static)?.GetSetMethod();

                if (setFullScreen != null)
                {
                    harmony.Patch(setFullScreen,
                        prefix: new HarmonyMethod(typeof(Patch_Screen), nameof(Patch_Screen.FullScreenSetter_Prefix)));
                    Logger.LogInfo("[PGA] Patched Screen.set_fullScreen");
                }
                else
                {
                    Logger.LogWarning("[PGA] Could not find Screen.set_fullScreen!");
                }

                // 2. Patch Screen.SetResolution - ép fullscreen=true
                var setRes = typeof(Screen).GetMethod("SetResolution",
                    BindingFlags.Public | BindingFlags.Static, null,
                    new[] { typeof(int), typeof(int), typeof(bool) }, null);

                if (setRes != null)
                {
                    harmony.Patch(setRes,
                        prefix: new HarmonyMethod(typeof(Patch_Screen), nameof(Patch_Screen.SetResolution_Prefix)));
                    Logger.LogInfo("[PGA] Patched Screen.SetResolution");
                }

                // 3. Vẫn giữ patch Video.UpdateWhenDirty để ép LOD, shadow, AA
                harmony.PatchAll(typeof(Patch_Video_UpdateWhenDirty));
                Logger.LogInfo("[PGA] Patch_Video_UpdateWhenDirty registered");

                Logger.LogInfo("All patches applied successfully!");
            }
            catch (System.Exception ex)
            {
                Logger.LogError($"Failed to apply patches: {ex}");
            }
        }

        private void Start()
        {
            // Fallback: nếu patch setter không hoạt động, set trực tiếp
            Resolution native = Screen.resolutions[Screen.resolutions.Length - 1];
            Screen.SetResolution(native.width, native.height, true);
            Screen.fullScreen = true;
            Logger.LogInfo($"[PGA] Start: Forced FullScreen {native.width}x{native.height}");
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
            Logger.LogInfo("[PGA] Patches removed.");
        }
    }

    // ====================================================================
    //  PATCH SCREEN SETTER: Bất kỳ code nào gán Screen.fullScreen = X đều thành true
    // ====================================================================
    public class Patch_Screen
    {
        public static bool FullScreenSetter_Prefix(ref bool value)
        {
            if (!value)
            {
                Debug.Log("[PGA] Intercepted Screen.fullScreen = false → forced true");
                value = true;
            }
            return true; // Gọi setter gốc với value đã bị ép true
        }

        public static bool SetResolution_Prefix(int width, int height, ref bool fullscreen)
        {
            if (!fullscreen)
            {
                Debug.Log($"[PGA] Intercepted SetResolution({width},{height},false) → forced true");
                fullscreen = true;
            }
            return true;
        }
    }

    // ====================================================================
    //  PATCH UPDATE WHEN DIRTY: Ép LOD, Shadow, AA
    // ====================================================================
    [HarmonyPatch(typeof(Setting.Video), nameof(Setting.Video.UpdateWhenDirty))]
    class Patch_Video_UpdateWhenDirty
    {
        static void Prefix(Setting.Video __instance)
        {
            if (!__instance.IsFullScreen)
            {
                __instance.IsFullScreen = true;
            }

            if (__instance.LODQualityLevel != LODQualityLevel.VeryHigh)
            {
                __instance.LODQualityLevel = LODQualityLevel.VeryHigh;
            }
        }

        static void Postfix()
        {
            if (QualitySettings.shadowDistance < 150f)
                QualitySettings.shadowDistance = 150f;
            if (QualitySettings.shadowResolution != UnityEngine.ShadowResolution.VeryHigh)
                QualitySettings.shadowResolution = UnityEngine.ShadowResolution.VeryHigh;
            if (QualitySettings.shadowCascades != 4)
                QualitySettings.shadowCascades = 4;
            if (QualitySettings.antiAliasing < 4)
                QualitySettings.antiAliasing = 4;
            if (QualitySettings.anisotropicFiltering != AnisotropicFiltering.ForceEnable)
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            if (!QualitySettings.softParticles)
                QualitySettings.softParticles = true;
        }
    }
}