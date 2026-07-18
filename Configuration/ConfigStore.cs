using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace ParalivesGraphicAdvanced.Configuration
{
    public sealed class ConfigStore
    {
        private readonly ConfigFile _config;
        private readonly AdvancedGraphicsSettings _settings;
        private readonly ManualLogSource _logger;
        private readonly Dictionary<FieldInfo, object> _entries = new Dictionary<FieldInfo, object>();
        private readonly MethodInfo _bindMethod;

        public ConfigStore(ConfigFile config, AdvancedGraphicsSettings settings, ManualLogSource logger)
        {
            _config = config;
            _settings = settings;
            _logger = logger;
            _bindMethod = FindBindMethod();
        }

        public void BindAndLoad()
        {
            if (_bindMethod == null)
            {
                _logger.LogError("Unable to locate BepInEx ConfigFile.Bind<T>; advanced settings will not persist.");
                return;
            }

            string section = "General";
            FieldInfo[] fields = typeof(AdvancedGraphicsSettings).GetFields(BindingFlags.Instance | BindingFlags.Public);
            foreach (FieldInfo field in fields)
            {
                if (!IsSupported(field.FieldType))
                {
                    continue;
                }

                HeaderAttribute header = (HeaderAttribute)Attribute.GetCustomAttribute(field, typeof(HeaderAttribute));
                if (header != null && !string.IsNullOrEmpty(header.header))
                {
                    section = header.header;
                }

                global::TooltipAttribute tooltip = (global::TooltipAttribute)Attribute.GetCustomAttribute(field, typeof(global::TooltipAttribute));
                string description = tooltip != null ? tooltip.Text : string.Empty;
                object defaultValue = field.GetValue(_settings);

                try
                {
                    MethodInfo genericBind = _bindMethod.MakeGenericMethod(field.FieldType);
                    object entry = genericBind.Invoke(_config, new object[] { section, field.Name, defaultValue, description });
                    _entries[field] = entry;

                    PropertyInfo valueProperty = entry.GetType().GetProperty("Value", BindingFlags.Instance | BindingFlags.Public);
                    if (valueProperty != null)
                    {
                        field.SetValue(_settings, valueProperty.GetValue(entry, null));
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogWarning("Failed to bind config field " + field.Name + ": " + exception.Message);
                }
            }
        }

        public void SaveAll()
        {
            foreach (KeyValuePair<FieldInfo, object> pair in _entries)
            {
                try
                {
                    PropertyInfo valueProperty = pair.Value.GetType().GetProperty("Value", BindingFlags.Instance | BindingFlags.Public);
                    if (valueProperty != null)
                    {
                        valueProperty.SetValue(pair.Value, pair.Key.GetValue(_settings), null);
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogWarning("Failed to save config field " + pair.Key.Name + ": " + exception.Message);
                }
            }

            _config.Save();
        }

        public void SaveField(string fieldName)
        {
            FieldInfo field = typeof(AdvancedGraphicsSettings).GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
            if (field == null || !_entries.ContainsKey(field))
            {
                return;
            }

            object entry = _entries[field];
            PropertyInfo valueProperty = entry.GetType().GetProperty("Value", BindingFlags.Instance | BindingFlags.Public);
            if (valueProperty != null)
            {
                valueProperty.SetValue(entry, field.GetValue(_settings), null);
                _config.Save();
            }
        }

        private static bool IsSupported(Type type)
        {
            if (typeof(Delegate).IsAssignableFrom(type))
            {
                return false;
            }

            return type.IsEnum || type == typeof(bool) || type == typeof(byte) || type == typeof(short) ||
                   type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(double) ||
                   type == typeof(string);
        }

        private static MethodInfo FindBindMethod()
        {
            MethodInfo[] methods = typeof(ConfigFile).GetMethods(BindingFlags.Instance | BindingFlags.Public);
            foreach (MethodInfo method in methods)
            {
                if (method.Name != "Bind" || !method.IsGenericMethodDefinition)
                {
                    continue;
                }

                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length == 4 && parameters[0].ParameterType == typeof(string) &&
                    parameters[1].ParameterType == typeof(string) && parameters[3].ParameterType == typeof(string))
                {
                    return method;
                }
            }

            return null;
        }
    }
}
