using System;
using System.Collections.Generic;
using System.Reflection;

namespace UnityEngine.AddressableAssets.Initialization;

public static class AddressablesRuntimeProperties
{
	private static Stack<string> s_TokenStack = new Stack<string>(32);

	private static Stack<int> s_TokenStartStack = new Stack<int>(32);

	private static Dictionary<string, string> s_CachedValues = new Dictionary<string, string>();

	private static Assembly[] GetAssemblies()
	{
		return AppDomain.CurrentDomain.GetAssemblies();
	}

	internal static int GetCachedValueCount()
	{
		return s_CachedValues.Count;
	}

	public static void SetPropertyValue(string name, string val)
	{
		s_CachedValues[name] = val;
	}

	public static void ClearCachedPropertyValues()
	{
		s_CachedValues.Clear();
	}

	public static string EvaluateProperty(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		if (s_CachedValues.TryGetValue(name, out var value))
		{
			return value;
		}
		int num = name.LastIndexOf('.');
		if (num < 0)
		{
			return name;
		}
		string name2 = name.Substring(0, num);
		string name3 = name.Substring(num + 1);
		Assembly[] assemblies = GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type type = assemblies[i].GetType(name2, throwOnError: false, ignoreCase: false);
			if (type == null)
			{
				continue;
			}
			try
			{
				PropertyInfo property = type.GetProperty(name3, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
				if (property != null)
				{
					object value2 = property.GetValue(null, null);
					if (value2 != null)
					{
						s_CachedValues.Add(name, value2.ToString());
						return value2.ToString();
					}
				}
				FieldInfo field = type.GetField(name3, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
				if (field != null)
				{
					object value3 = field.GetValue(null);
					if (value3 != null)
					{
						s_CachedValues.Add(name, value3.ToString());
						return value3.ToString();
					}
				}
			}
			catch (Exception)
			{
			}
		}
		return name;
	}

	public static string EvaluateString(string input)
	{
		return EvaluateString(input, '{', '}', EvaluateProperty);
	}

	public static string EvaluateString(string inputString, char startDelimiter, char endDelimiter, Func<string, string> varFunc)
	{
		if (string.IsNullOrEmpty(inputString))
		{
			return string.Empty;
		}
		s_TokenStack.Push(inputString);
		int num = inputString.Length;
		char[] anyOf = new char[2] { startDelimiter, endDelimiter };
		bool flag = startDelimiter == endDelimiter;
		for (int num2 = inputString.IndexOf(startDelimiter); num2 >= 0; num2 = inputString.IndexOfAny(anyOf, num2))
		{
			char c = inputString[num2];
			if (c == startDelimiter && (!flag || s_TokenStartStack.Count == 0))
			{
				s_TokenStartStack.Push(num2);
				num2++;
			}
			else if (c == endDelimiter && s_TokenStartStack.Count > 0)
			{
				int num3 = s_TokenStartStack.Peek();
				string text = inputString.Substring(num3 + 1, num2 - num3 - 1);
				if (num <= num2)
				{
					s_TokenStack.Pop();
				}
				string text2;
				if (s_TokenStack.Contains(text))
				{
					text2 = "#ERROR-CyclicToken#";
				}
				else
				{
					text2 = ((varFunc == null) ? string.Empty : varFunc(text));
					s_TokenStack.Push(text);
				}
				num2 = s_TokenStartStack.Pop();
				num = num2 + text2.Length + 1;
				if (num2 > 0)
				{
					int num4 = num2 + text.Length + 2;
					inputString = ((num4 != inputString.Length) ? (inputString.Substring(0, num2) + text2 + inputString.Substring(num4)) : (inputString.Substring(0, num2) + text2));
				}
				else
				{
					inputString = text2 + inputString.Substring(num2 + text.Length + 2);
				}
			}
		}
		s_TokenStack.Clear();
		s_TokenStartStack.Clear();
		return inputString;
	}
}
