using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ParalivesGraphicAdvanced.Utilities
{
    public static class ReflectionUtil
    {
        public static object GetMemberValue(object target, params string[] names)
        {
            if (target == null)
            {
                return null;
            }

            Type type = target as Type ?? target.GetType();
            object instance = target is Type ? null : target;
            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                 (instance == null ? BindingFlags.Static : BindingFlags.Instance);

            foreach (string name in names)
            {
                PropertyInfo property = type.GetProperty(name, flags);
                if (property != null && property.GetIndexParameters().Length == 0)
                {
                    try
                    {
                        return property.GetValue(instance, null);
                    }
                    catch
                    {
                        // Continue to a field/backing-field candidate.
                    }
                }

                FieldInfo field = type.GetField(name, flags);
                if (field != null)
                {
                    try
                    {
                        return field.GetValue(instance);
                    }
                    catch
                    {
                        // Continue to another candidate.
                    }
                }
            }

            return null;
        }

        public static bool SetMemberValue(object target, object value, params string[] names)
        {
            if (target == null)
            {
                return false;
            }

            Type type = target as Type ?? target.GetType();
            object instance = target is Type ? null : target;
            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                 (instance == null ? BindingFlags.Static : BindingFlags.Instance);

            foreach (string name in names)
            {
                PropertyInfo property = type.GetProperty(name, flags);
                if (property != null && property.GetIndexParameters().Length == 0)
                {
                    MethodInfo setter = property.GetSetMethod(true);
                    if (setter != null)
                    {
                        try
                        {
                            setter.Invoke(instance, new[] { ConvertValue(value, property.PropertyType) });
                            return true;
                        }
                        catch
                        {
                            // Try field/backing field.
                        }
                    }
                }

                FieldInfo field = type.GetField(name, flags);
                if (field != null && !field.IsInitOnly)
                {
                    try
                    {
                        field.SetValue(instance, ConvertValue(value, field.FieldType));
                        return true;
                    }
                    catch
                    {
                        // Try the next candidate.
                    }
                }
            }

            return false;
        }

        public static object Invoke(object target, string methodName, params object[] arguments)
        {
            if (target == null)
            {
                return null;
            }

            Type type = target as Type ?? target.GetType();
            object instance = target is Type ? null : target;
            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                 (instance == null ? BindingFlags.Static : BindingFlags.Instance);
            MethodInfo[] methods = type.GetMethods(flags);
            foreach (MethodInfo method in methods)
            {
                if (method.Name != methodName || method.GetParameters().Length != arguments.Length)
                {
                    continue;
                }

                try
                {
                    return method.Invoke(instance, arguments);
                }
                catch
                {
                    // Try another overload.
                }
            }

            return null;
        }

        public static object EnsureObjectField(object target, string fieldName)
        {
            if (target == null)
            {
                return null;
            }

            BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            FieldInfo field = target.GetType().GetField(fieldName, flags);
            if (field == null)
            {
                return null;
            }

            object value = field.GetValue(target);
            if (value == null)
            {
                try
                {
                    value = Activator.CreateInstance(field.FieldType);
                    field.SetValue(target, value);
                }
                catch
                {
                    return null;
                }
            }

            return value;
        }

        public static IEnumerable Enumerate(object value)
        {
            return value as IEnumerable;
        }

        public static object ConvertValue(object value, Type destinationType)
        {
            if (value == null)
            {
                return destinationType.IsValueType ? Activator.CreateInstance(destinationType) : null;
            }

            Type sourceType = value.GetType();
            if (destinationType.IsAssignableFrom(sourceType))
            {
                return value;
            }

            if (destinationType.IsEnum)
            {
                return Enum.ToObject(destinationType, Convert.ToInt32(value));
            }

            if (sourceType.IsEnum)
            {
                return Convert.ChangeType(Convert.ToInt32(value), destinationType);
            }

            return Convert.ChangeType(value, destinationType);
        }

        public static Type FindType(string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
            {
                return null;
            }

            Type direct = Type.GetType(fullName, false);
            if (direct != null)
            {
                return direct;
            }

            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (Assembly assembly in assemblies)
            {
                try
                {
                    Type type = assembly.GetType(fullName, false);
                    if (type != null)
                    {
                        return type;
                    }
                }
                catch
                {
                    // Some dynamic assemblies may reject type queries.
                }
            }

            return null;
        }
    }
}
