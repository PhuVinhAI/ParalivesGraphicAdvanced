using System;
using System.Collections.Generic;
using System.Reflection;

namespace ParalivesGraphicAdvanced.Utilities
{
    public sealed class ReflectionSnapshot
    {
        private sealed class Entry
        {
            public object Target;
            public string[] Names;
            public object Value;
        }

        private readonly List<Entry> _entries = new List<Entry>();
        private readonly HashSet<string> _keys = new HashSet<string>();

        public void Capture(object target, params string[] names)
        {
            if (target == null || names == null || names.Length == 0)
            {
                return;
            }

            string key = RuntimeHelpersKey(target) + "::" + string.Join("|", names);
            if (_keys.Contains(key))
            {
                return;
            }

            object value = ReflectionUtil.GetMemberValue(target, names);
            _entries.Add(new Entry { Target = target, Names = names, Value = value });
            _keys.Add(key);
        }

        public void Restore()
        {
            for (int index = _entries.Count - 1; index >= 0; index--)
            {
                Entry entry = _entries[index];
                ReflectionUtil.SetMemberValue(entry.Target, entry.Value, entry.Names);
            }
        }

        public void Clear()
        {
            _entries.Clear();
            _keys.Clear();
        }

        private static string RuntimeHelpersKey(object target)
        {
            Type type = target as Type;
            if (type != null)
            {
                return "type:" + type.AssemblyQualifiedName;
            }

            return target.GetType().AssemblyQualifiedName + ":" + System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(target);
        }
    }
}
