using HarmonyLib;
using ParalivesGraphicAdvanced.Core;

namespace ParalivesGraphicAdvanced.Patches
{
    [HarmonyPatch(typeof(Setting.Video), nameof(Setting.Video.UpdateWhenDirty))]
    internal static class ReapplyAfterVideoUpdatePatch
    {
        private static void Postfix()
        {
            if (PgaServices.IsReady)
            {
                PgaServices.Controller.ApplyAfterNativeVideoChanged();
            }
        }
    }

    [HarmonyPatch(typeof(Setting.Video), nameof(Setting.Video.Start))]
    internal static class ReapplyAfterVideoStartPatch
    {
        private static void Postfix()
        {
            if (PgaServices.IsReady)
            {
                PgaServices.Controller.ApplyAfterNativeVideoChanged();
            }
        }
    }

    [HarmonyPatch(typeof(Setting.Accessibility), nameof(Setting.Accessibility.UpdateWhenDirty))]
    internal static class ReapplyPostProcessingPatch
    {
        private static void Postfix()
        {
            if (PgaServices.IsReady)
            {
                PgaServices.Controller.ApplyAfterPostProcessingPresetChanged();
            }
        }
    }
}
