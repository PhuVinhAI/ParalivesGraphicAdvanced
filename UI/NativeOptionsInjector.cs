using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ParalivesGraphicAdvanced.Core;

namespace ParalivesGraphicAdvanced.UI
{
    public static class NativeOptionsInjector
    {
        private static readonly FieldInfo CurrentCategoryField = AccessTools.Field(typeof(UIOptions), "_currentCategoryGUID");
        private static readonly FieldInfo InspectedObjectsField = AccessTools.Field(typeof(UIOptions), "_currentlyInspectedObjects");

        public static bool IsVideoCategory(UIOptions options)
        {
            if (options == null || Settings.Instance == null || CurrentCategoryField == null)
            {
                return false;
            }

            ulong currentGuid = (ulong)CurrentCategoryField.GetValue(options);
            Setting.OptionMenuCategories categories = Settings.Get<Setting.OptionMenuCategories>();
            if (categories == null || categories.Categories == null)
            {
                return false;
            }

            foreach (Setting.SettingItem category in categories.Categories)
            {
                if (category == null || category.GUID != currentGuid || category.ClassesToInclude == null)
                {
                    continue;
                }

                foreach (Setting.SettingClass settingClass in category.ClassesToInclude)
                {
                    if (settingClass == null || string.IsNullOrEmpty(settingClass.ClassName))
                    {
                        continue;
                    }

                    string name = settingClass.ClassName;
                    if (name == "Video" || name == "Setting.Video" || name.EndsWith(".Video", StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static void Inject(UIOptions options)
        {
            if (PgaServices.Settings == null || !IsVideoCategory(options) || InspectedObjectsField == null)
            {
                return;
            }

            List<object> objects = InspectedObjectsField.GetValue(options) as List<object>;
            if (objects == null)
            {
                return;
            }

            AddUnique(objects, PgaServices.Settings);

            // Mirrors is a small native SettingBase with only quality-relevant fields.
            // Injecting the original object preserves native serialization and the game's array UI for mirror tiers.
            object mirrors = Settings.GetByClassName("Setting.Mirrors");
            AddUnique(objects, mirrors);
        }

        private static void AddUnique(List<object> objects, object value)
        {
            if (value == null)
            {
                return;
            }

            foreach (object existing in objects)
            {
                if (ReferenceEquals(existing, value))
                {
                    return;
                }
            }

            objects.Add(value);
        }
    }
}
