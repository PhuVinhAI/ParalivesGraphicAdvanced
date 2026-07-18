using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace ParalivesGraphicAdvanced
{
    /// <summary>
    /// Paralives Graphic Advanced - Mod đồ họa nâng cao cho Paralives.
    /// Mở rộng các tùy chọn đồ họa ngoài những gì game cung cấp mặc định.
    /// </summary>
    [BepInPlugin(GUID, NAME, VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "com.ankergames.paralives.graphicadvanced";
        public const string NAME = "Paralives Graphic Advanced";
        public const string VERSION = "1.0.0";

        // Harmony instance - dùng để patch code game
        private Harmony harmony;

        private void Awake()
        {
            Logger.LogInfo("=== Paralives Graphic Advanced v" + VERSION + " ===");
            Logger.LogInfo("Initializing...");

            // Khởi tạo Harmony để bắt đầu patching
            harmony = new Harmony(GUID);

            // Patch tất cả các class có [HarmonyPatch] trong assembly này
            harmony.PatchAll();

            Logger.LogInfo("Mod loaded successfully! All patches applied.");
            Logger.LogInfo("Check game options menu for extended graphics settings.");
        }

        private void OnDestroy()
        {
            // Cleanup - gỡ patch khi mod bị unload
            if (harmony != null)
            {
                Logger.LogInfo("Unpatching all Harmony patches...");
                harmony.UnpatchSelf();
            }
        }
    }

    // ====================================================================
    //  PATCH 1: Log khi cài đặt video được áp dụng
    //  Class gốc: Setting.Video.UpdateWhenDirty()
    // ====================================================================
    [HarmonyPatch(typeof(Setting.Video), nameof(Setting.Video.UpdateWhenDirty))]
    class Patch_Video_UpdateWhenDirty
    {
        // Postfix chạy SAU method gốc - dùng để log hoặc trigger thêm logic
        static void Postfix(Setting.Video __instance)
        {
            Debug.Log($"[GraphicAdvanced] Video settings applied. " +
                      $"FullScreen={__instance.IsFullScreen}, " +
                      $"VSync={__instance.VerticalSync}, " +
                      $"LOD={__instance.LODQualityLevel}");
        }
    }

    // ====================================================================
    //  PATCH 2: Mẫu Prefix - Can thiệp TRƯỚC khi method gốc chạy
    //  Đây là template mẫu, bạn có thể uncomment và sửa để thử
    // ====================================================================
    /*
    [HarmonyPatch(typeof(Setting.Video), nameof(Setting.Video.Start))]
    class Patch_Video_Start
    {
        // Prefix chạy TRƯỚC method gốc
        // return false = skip method gốc, return true = chạy tiếp
        static bool Prefix(Setting.Video __instance)
        {
            Debug.Log("[GraphicAdvanced] Video.Start() called - running custom logic");
            // TODO: Thêm logic tùy chỉnh ở đây
            return true; // true = vẫn cho method gốc chạy
        }
    }
    */
}