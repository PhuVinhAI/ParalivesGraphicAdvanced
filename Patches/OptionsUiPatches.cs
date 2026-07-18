using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ParalivesGraphicAdvanced.Core;
using ParalivesGraphicAdvanced.UI;

namespace ParalivesGraphicAdvanced.Patches
{
    [HarmonyPatch(typeof(AlwaysHiddenAttribute), nameof(AlwaysHiddenAttribute.SetFieldProperties))]
    internal static class UnlockCharacterTextureQualityPatch
    {
        private static bool Prefix(UIField field, FieldInfo fieldInfo)
        {
            if (fieldInfo != null && fieldInfo.DeclaringType == typeof(Setting.Video) &&
                fieldInfo.Name == "CharacterTextureQuality")
            {
                // The field already has the correct native SettingItemReference inspector.
                // Skipping AlwaysHidden reuses the game's own dropdown, localization and persistence.
                field.AlwaysHidden = false;
                return false;
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(UIOptions), "RefreshInspectedObjects")]
    internal static class InjectAdvancedOptionsPatch
    {
        private static void Postfix(UIOptions __instance)
        {
            NativeOptionsInjector.Inject(__instance);
        }
    }

    [HarmonyPatch(typeof(UIInspectorComponentVisual), nameof(UIInspectorComponentVisual.SetFieldValue))]
    internal static class AdvancedOptionsChangedPatch
    {
        private static void Postfix(UIInspectorComponentVisual __instance, List<ObjectHierarchyItem> objectHierarchy)
        {
            if (PgaServices.Controller == null || __instance == null || !ReferenceEquals(__instance.ClassObject, PgaServices.Settings) ||
                objectHierarchy == null || objectHierarchy.Count == 0)
            {
                return;
            }

            PgaServices.Controller.OnUiFieldChanged(objectHierarchy[objectHierarchy.Count - 1].FieldName);
        }
    }

    [HarmonyPatch(typeof(UIOptions), nameof(UIOptions.ResetAllSettingsInCurrentCategory))]
    internal static class ResetAdvancedOptionsPatch
    {
        private static void Prefix(UIOptions __instance, ref bool __state)
        {
            __state = NativeOptionsInjector.IsVideoCategory(__instance);
        }

        private static void Postfix(bool __state)
        {
            if (__state && PgaServices.Controller != null)
            {
                PgaServices.Controller.ResetToBalancedDefaults();
            }
        }
    }
}
