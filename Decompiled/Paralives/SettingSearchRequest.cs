using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Unity.Mathematics;

public class SettingSearchRequest : RequestBase
{
	public delegate void SearchCompleted(List<string> results);

	public Thread CurrentThread;

	public SettingSearchRequestPhase Phase;

	public ulong SearchGUID;

	public List<string> Results = new List<string>();

	public event SearchCompleted OnSearchCompleted;

	public void SearchReference()
	{
		Type[] array = (from classType in Assembly.GetAssembly(typeof(SettingBase)).GetTypes()
			where classType.IsClass && !classType.IsAbstract && classType.IsSubclassOf(typeof(SettingBase))
			select classType).ToArray();
		foreach (Type obj in array)
		{
			SettingBase obj2 = Settings.Get(obj);
			string searchString = obj.ToString();
			RecursivelySearchReference(obj2, SearchGUID, searchString);
		}
		Results.Sort(delegate(string a, string b)
		{
			if (a.CustomEndsWith(">GUID"))
			{
				return -1;
			}
			return b.CustomEndsWith(">GUID") ? 1 : a.CompareTo(b);
		});
		Phase = SettingSearchRequestPhase.Ending;
	}

	private void RecursivelySearchReference(object obj, ulong GUID, string searchString, int index = -1)
	{
		FieldInfo[] fields = obj.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			Type fieldType = fieldInfo.FieldType;
			object value = fieldInfo.GetValue(obj);
			if (value == null || fieldType == typeof(int2) || fieldType == typeof(bool2) || fieldType == typeof(float3) || fieldType == typeof(float2) || fieldType == typeof(bool3) || fieldType == typeof(float4))
			{
				continue;
			}
			bool flag = fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>);
			bool isArray = fieldType.IsArray;
			bool num = fieldType == typeof(ulong);
			bool flag2 = fieldType.IsValueType && !fieldType.IsPrimitive && fieldType != typeof(string) && !fieldType.IsEnum;
			bool flag3 = fieldType == typeof(string);
			bool isClass = fieldType.IsClass;
			if (num && (ulong)value == GUID)
			{
				Results.Add(searchString + ">" + fieldInfo.Name);
			}
			else
			{
				if (flag3)
				{
					continue;
				}
				if (isArray || flag)
				{
					IEnumerable enumerable = (IEnumerable)value;
					if (enumerable == null)
					{
						continue;
					}
					int num2 = 0;
					bool flag4 = false;
					foreach (object item in enumerable)
					{
						if (num2 == 0)
						{
							flag4 = item.GetType() == typeof(ulong);
						}
						if (flag4)
						{
							if ((ulong)item == GUID)
							{
								Results.Add(searchString + ">" + fieldInfo.Name + ":" + num2);
							}
						}
						else
						{
							string displayName = GetDisplayName(item);
							RecursivelySearchReference(item, GUID, searchString + ">" + fieldInfo.Name + ":" + num2 + "|" + displayName);
						}
						num2++;
					}
				}
				else if (flag2 || isClass)
				{
					string displayName2 = GetDisplayName(value);
					RecursivelySearchReference(value, GUID, searchString + ">" + fieldInfo.Name + ":" + index + "|" + displayName2);
				}
			}
		}
	}

	private string GetDisplayName(object obj)
	{
		if (obj == null)
		{
			return "";
		}
		FieldInfo[] fields = obj.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.Name == "DisplayName")
			{
				object value = fieldInfo.GetValue(obj);
				if (value != null)
				{
					return value.ToString();
				}
			}
		}
		return "";
	}

	public void OnSearchCompletedCallback()
	{
		this.OnSearchCompleted?.Invoke(Results);
	}
}
