using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Unity.Mathematics;
using UnityEngine;

public static class SettingCompilationUtils
{
	private static Dictionary<int, (string, object)> _objectStack;

	public static CodeProfiler CompileSettingsProfiler;

	private static Dictionary<Type, Dictionary<ulong, int>> _cachedGUIDIndexes = new Dictionary<Type, Dictionary<ulong, int>>();

	public static object Compile(AssetSetting[] settingAssets)
	{
		Type settingType = settingAssets[0].SettingType;
		object obj = Activator.CreateInstance(settingType);
		_objectStack = new Dictionary<int, (string, object)>();
		_objectStack[0] = (string.Empty, obj);
		CompileSettingsProfiler = new CodeProfiler();
		CompileSettingsProfiler.Start("Compile " + settingType.ToString(), "Compile", 32, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
		for (int i = 0; i < settingAssets.Length; i++)
		{
			FirstPassCompileRecursive(settingAssets[i].RootManifestItem);
		}
		for (int j = 1; j < settingAssets.Length; j++)
		{
			SecondPassCompileRecursive(settingAssets[j].RootManifestItem);
		}
		CompileSettingsProfiler.StopOneLevel();
		_cachedGUIDIndexes.Clear();
		return obj;
	}

	private static void ClearGUIDIndexesCacheForType(Type type)
	{
		if (_cachedGUIDIndexes.ContainsKey(type))
		{
			_cachedGUIDIndexes[type].Clear();
		}
	}

	private static int GetCachedGUIDIndex(Type arrayElementType, ulong guid, Array array)
	{
		if (!_cachedGUIDIndexes.ContainsKey(arrayElementType))
		{
			_cachedGUIDIndexes[arrayElementType] = new Dictionary<ulong, int>();
		}
		if (_cachedGUIDIndexes[arrayElementType].ContainsKey(guid))
		{
			CompileSettingsProfiler.Start("GetCachedGUIDIndex - found in cache", "GetCachedGUIDIndex", 61, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
			int result = _cachedGUIDIndexes[arrayElementType][guid];
			CompileSettingsProfiler.StopOneLevel();
			return result;
		}
		ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(arrayElementType, typeof(ClassGUIDAttribute));
		if (classGUIDAttribute == null)
		{
			return -1;
		}
		FieldInfo field = arrayElementType.GetField(classGUIDAttribute.GUIDFieldName);
		if (field.FieldType != typeof(ulong))
		{
			return -1;
		}
		int result2 = -1;
		CompileSettingsProfiler.Start("Creating cache", "GetCachedGUIDIndex", 76, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
		for (int i = 0; i < array.Length; i++)
		{
			object value = array.GetValue(i);
			ulong num = (ulong)field.GetValue(value);
			_cachedGUIDIndexes[arrayElementType][num] = i;
			if (num == guid)
			{
				result2 = i;
			}
		}
		CompileSettingsProfiler.StopOneLevel();
		return result2;
	}

	private static void FirstPassCompileRecursive(ManifestItem item, string path = "")
	{
		try
		{
			foreach (ManifestItem child in item.Children)
			{
				bool flag = true;
				switch (child.Operation)
				{
				case ManifestOperation.SetField:
					flag = CompileField(child);
					break;
				case ManifestOperation.SetDictionaryElementAtKey:
					CompileDictionaryElement(child);
					break;
				case ManifestOperation.SetArraySize:
					CompileSetArraySize(child);
					break;
				case ManifestOperation.SetArrayElementAtIndex:
					CompileSetArrayElementAtIndex(child);
					break;
				case ManifestOperation.SetArrayElementByGUID:
					if (!CompileSetArrayElementByGUID(child))
					{
						CompileAddArrayElementByGUID(child);
					}
					break;
				case ManifestOperation.AddArrayElement:
					CompileAddArrayElement(child);
					break;
				case ManifestOperation.AddArrayElementByGUID:
					CompileAddArrayElementByGUID(child);
					break;
				case ManifestOperation.RemoveArrayElementAtIndex:
					CompileRemoveArrayElementAtIndex(child);
					break;
				}
				if (flag)
				{
					FirstPassCompileRecursive(child, path + "/" + child.FieldName);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"Exception during compilation of manifest item with field name {item.FieldName} and argument {item.Argument} at path {path}. Exception: {ex}");
		}
	}

	private static void SecondPassCompileRecursive(ManifestItem item)
	{
		foreach (ManifestItem child in item.Children)
		{
			bool flag = true;
			switch (child.Operation)
			{
			case ManifestOperation.SetField:
				flag = CompileField(child, allowAssignmentOfPrimitiveValues: false);
				break;
			case ManifestOperation.SetDictionaryElementAtKey:
				CompileDictionaryElement(child, allowAssignmentOfPrimitiveValues: false);
				break;
			case ManifestOperation.SetArrayElementAtIndex:
				CompileSetArrayElementAtIndex(child, allowAssignmentOfPrimitiveValues: false);
				break;
			case ManifestOperation.SetArrayElementByGUID:
				CompileSetArrayElementByGUID(child);
				break;
			case ManifestOperation.RemoveArrayElementAtIndex:
				CompileRemoveArrayElementAtIndex(child);
				break;
			case ManifestOperation.RemoveArrayElementByGUID:
				CompileRemoveArrayElementByGUID(child);
				break;
			}
			if (flag)
			{
				SecondPassCompileRecursive(child);
			}
		}
	}

	private static bool CompileField(ManifestItem manifestItem, bool allowAssignmentOfPrimitiveValues = true)
	{
		if (manifestItem.Indendation - 1 >= _objectStack.Count)
		{
			throw new Exception("There is more indentations than objects in the stack of ManifestItem " + manifestItem.FieldName + " " + manifestItem.Argument);
		}
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		FieldInfo field = item.GetType().GetField(manifestItem.FieldName);
		if (field == null)
		{
			return false;
		}
		Type fieldType = field.FieldType;
		bool num = fieldType.IsClass && !fieldType.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>));
		bool isArray = fieldType.IsArray;
		if (num || isArray)
		{
			object obj = field.GetValue(item);
			if (obj == null)
			{
				obj = (isArray ? Array.CreateInstance(fieldType.GetElementType(), 0) : Activator.CreateInstance(fieldType));
				field.SetValue(item, obj);
			}
			_objectStack[manifestItem.Indendation] = (manifestItem.FieldName, obj);
		}
		else if (allowAssignmentOfPrimitiveValues)
		{
			try
			{
				if (fieldType.IsPrimitive || fieldType.IsEnum || fieldType.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>)))
				{
					field.SetValue(item, ParseObjectFromString(manifestItem.Argument, fieldType));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to parse value {manifestItem.Argument} for field {manifestItem.FieldName} of type {fieldType}. Exception: {ex}");
				throw ex;
			}
		}
		return true;
	}

	private static void CompileDictionaryElement(ManifestItem manifestItem, bool allowAssignmentOfPrimitiveValues = true)
	{
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		Type type2 = type;
		Type[] genericArguments = type2.GetGenericArguments();
		Type fieldType = genericArguments[0];
		Type type3 = genericArguments[1];
		bool num = type3.IsClass && !type3.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>));
		object obj = ParseObjectFromString(manifestItem.FieldName, fieldType);
		object obj2 = null;
		if (num || type3.IsArray)
		{
			if ((bool)type2.GetMethod("ContainsKey").Invoke(item, new object[1] { obj }))
			{
				obj2 = type2.GetMethod("get_Item").Invoke(item, new object[1] { obj });
			}
			if (obj2 == null)
			{
				obj2 = Activator.CreateInstance(type3);
			}
			_objectStack[manifestItem.Indendation] = (string.Empty, obj2);
		}
		else if (allowAssignmentOfPrimitiveValues)
		{
			obj2 = ParseObjectFromString(manifestItem.Argument, type3);
		}
		type.GetProperty("Item").SetValue(item, obj2, new object[1] { obj });
	}

	private static void CompileAddArrayElement(ManifestItem manifestItem)
	{
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			bool num = elementType.IsClass && !elementType.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>));
			Array array = (Array)item;
			Resize(ref array, array.Length + 1);
			if (num)
			{
				object obj = Activator.CreateInstance(elementType);
				array.SetValue(obj, array.Length - 1);
				_objectStack[manifestItem.Indendation] = (manifestItem.FieldName, obj);
			}
			else
			{
				object value = ParseObjectFromString(manifestItem.FieldName, elementType);
				array.SetValue(value, array.Length - 1);
			}
			item = array;
			string item2 = _objectStack[manifestItem.Indendation - 1].Item1;
			_objectStack[manifestItem.Indendation - 1] = (item2, item);
			object item3 = _objectStack[manifestItem.Indendation - 2].Item2;
			item3.GetType().GetField(item2).SetValue(item3, item);
		}
		else if (item is IList && type.IsGenericType)
		{
			Type type2 = type.GetGenericArguments()[0];
			if (type2.IsClass && !type2.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>)))
			{
				object obj2 = Activator.CreateInstance(type2);
				type.GetMethod("Add").Invoke(item, new object[1] { obj2 });
			}
			else
			{
				object obj3 = ParseObjectFromString(manifestItem.FieldName, type2);
				type.GetMethod("Add").Invoke(item, new object[1] { obj3 });
			}
		}
	}

	private static void CompileAddArrayElementByGUID(ManifestItem manifestItem)
	{
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			Array array = (Array)item;
			Resize(ref array, array.Length + 1);
			object obj = Activator.CreateInstance(elementType);
			array.SetValue(obj, array.Length - 1);
			_objectStack[manifestItem.Indendation] = (manifestItem.FieldName, obj);
			item = array;
			string item2 = _objectStack[manifestItem.Indendation - 1].Item1;
			_objectStack[manifestItem.Indendation - 1] = (item2, item);
			object item3 = _objectStack[manifestItem.Indendation - 2].Item2;
			item3.GetType().GetField(item2).SetValue(item3, item);
		}
		else if (item is IList && type.IsGenericType)
		{
			Type type2 = type.GetGenericArguments()[0];
			if (type2.IsClass && !type2.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>)))
			{
				object obj2 = Activator.CreateInstance(type2);
				type.GetMethod("Add").Invoke(item, new object[1] { obj2 });
			}
			else
			{
				object obj3 = ParseObjectFromString(manifestItem.FieldName, type2);
				type.GetMethod("Add").Invoke(item, new object[1] { obj3 });
			}
		}
	}

	private static void CompileSetArraySize(ManifestItem manifestItem)
	{
		if (manifestItem.Indendation - 1 >= _objectStack.Count)
		{
			throw new Exception("There is more indentations than objects in the stack of ManifestItem " + manifestItem.FieldName + " " + manifestItem.Argument);
		}
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		int.TryParse(manifestItem.FieldName, out var result);
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			Array array = (Array)item;
			Array array2 = Array.CreateInstance(elementType, result);
			for (int i = 0; i < array2.Length; i++)
			{
				if (i < array.Length)
				{
					array2.SetValue(array.GetValue(i), i);
				}
				else if (elementType == typeof(string))
				{
					array2.SetValue(string.Empty, i);
				}
				else
				{
					array2.SetValue(Activator.CreateInstance(elementType), i);
				}
			}
			item = array2;
			string item2 = _objectStack[manifestItem.Indendation - 1].Item1;
			_objectStack[manifestItem.Indendation - 1] = (item2, item);
			object item3 = _objectStack[manifestItem.Indendation - 2].Item2;
			item3.GetType().GetField(item2).SetValue(item3, item);
		}
		else
		{
			if (!(item is IList) || !type.IsGenericType)
			{
				return;
			}
			Type type2 = type.GetGenericArguments()[0];
			IList list = item as IList;
			while (list.Count > result)
			{
				list.RemoveAt(result);
			}
			int num = result - list.Count;
			for (int j = 0; j < num; j++)
			{
				if (type2 == typeof(string))
				{
					MethodInfo method = type.GetMethod("Add");
					object obj = item;
					object[] parameters = new string[1] { string.Empty };
					method.Invoke(obj, parameters);
				}
				else
				{
					type.GetMethod("Add").Invoke(item, new object[1] { Activator.CreateInstance(type2) });
				}
			}
		}
	}

	private static void CompileSetArrayElementAtIndex(ManifestItem manifestItem, bool allowAssignmentOfPrimitiveValues = true)
	{
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		int result = -1;
		int.TryParse(manifestItem.FieldName, out result);
		if (result < 0)
		{
			return;
		}
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			bool flag = elementType.IsClass && !elementType.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>));
			Array array = (Array)item;
			if (result < array.Length)
			{
				if (flag)
				{
					object value = array.GetValue(result);
					_objectStack[manifestItem.Indendation] = (string.Empty, value);
				}
				else if (allowAssignmentOfPrimitiveValues)
				{
					object value2 = ParseObjectFromString(manifestItem.Argument, elementType);
					array.SetValue(value2, result);
					item = array;
					string item2 = _objectStack[manifestItem.Indendation - 1].Item1;
					_objectStack[manifestItem.Indendation - 1] = (item2, item);
					object item3 = _objectStack[manifestItem.Indendation - 2].Item2;
					item3.GetType().GetField(item2).SetValue(item3, item);
				}
			}
		}
		else
		{
			if (!(item is IList) || !type.IsGenericType)
			{
				return;
			}
			Type type2 = type.GetGenericArguments()[0];
			bool flag2 = type2.IsClass && !type2.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>));
			IList list = item as IList;
			if (result < list.Count)
			{
				object obj = (flag2 ? Activator.CreateInstance(type2) : ParseObjectFromString(manifestItem.Argument, type2));
				if (flag2)
				{
					_objectStack[manifestItem.Indendation] = (string.Empty, obj);
				}
				list[result] = obj;
			}
		}
	}

	private static bool CompileSetArrayElementByGUID(ManifestItem manifestItem)
	{
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		ulong result = 0uL;
		ulong.TryParse(manifestItem.FieldName, out result);
		if (result == 0L)
		{
			return false;
		}
		if (type.IsArray)
		{
			CompileSettingsProfiler.Start("CompileSetArrayElementByGUID Array", "CompileSetArrayElementByGUID", 496, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
			CompileSettingsProfiler.Start("Find index of element with desired GUID", "CompileSetArrayElementByGUID", 497, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
			Type elementType = type.GetElementType();
			bool num = elementType.IsClass && !elementType.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>));
			CompileSettingsProfiler.StopOneLevel();
			if (!num)
			{
				CompileSettingsProfiler.StopOneLevel();
				return false;
			}
			Array array = (Array)item;
			if (elementType.IsArray || elementType.IsPrimitive)
			{
				CompileSettingsProfiler.StopOneLevel();
				return false;
			}
			CompileSettingsProfiler.Start("Get ClassGUID attribute", "CompileSetArrayElementByGUID", 519, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
			ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(elementType, typeof(ClassGUIDAttribute));
			if (classGUIDAttribute == null)
			{
				CompileSettingsProfiler.StopOneLevel();
				CompileSettingsProfiler.StopOneLevel();
				return false;
			}
			CompileSettingsProfiler.StopOneLevel();
			CompileSettingsProfiler.Start("Get GUID field info and value", "CompileSetArrayElementByGUID", 529, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
			if (elementType.GetField(classGUIDAttribute.GUIDFieldName).FieldType != typeof(ulong))
			{
				CompileSettingsProfiler.StopOneLevel();
				CompileSettingsProfiler.StopOneLevel();
				return false;
			}
			CompileSettingsProfiler.StopOneLevel();
			CompileSettingsProfiler.Start("GetCachedGUIDIndex", "CompileSetArrayElementByGUID", 539, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
			int cachedGUIDIndex = GetCachedGUIDIndex(elementType, result, array);
			CompileSettingsProfiler.StopOneLevel();
			if (cachedGUIDIndex < 0 || cachedGUIDIndex >= array.Length)
			{
				CompileSettingsProfiler.StopOneLevel();
				return false;
			}
			CompileSettingsProfiler.Start("Get the correct array element", "CompileSetArrayElementByGUID", 568, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingCompilationUtils.cs");
			object value = array.GetValue(cachedGUIDIndex);
			_objectStack[manifestItem.Indendation] = (string.Empty, value);
			CompileSettingsProfiler.StopOneLevel();
			CompileSettingsProfiler.StopOneLevel();
		}
		else if (item is IList && type.IsGenericType)
		{
			Type type2 = type.GetGenericArguments()[0];
			if (!type2.IsClass || type2.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>)))
			{
				return false;
			}
			IList list = item as IList;
			int num2 = -1;
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				object obj = list[num3];
				Type type3 = obj.GetType();
				if (type3.IsArray || type3.IsPrimitive)
				{
					return false;
				}
				ClassGUIDAttribute classGUIDAttribute2 = (ClassGUIDAttribute)Attribute.GetCustomAttribute(type3, typeof(ClassGUIDAttribute));
				if (classGUIDAttribute2 == null)
				{
					return false;
				}
				FieldInfo field = type3.GetField(classGUIDAttribute2.GUIDFieldName);
				if (field.FieldType != typeof(ulong))
				{
					return false;
				}
				if ((ulong)field.GetValue(obj) == result)
				{
					num2 = num3;
					break;
				}
			}
			if (num2 < 0 || num2 >= list.Count)
			{
				return false;
			}
			object item2 = list[num2];
			_objectStack[manifestItem.Indendation] = (string.Empty, item2);
		}
		return true;
	}

	private static void CompileRemoveArrayElementAtIndex(ManifestItem manifestItem)
	{
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		int result = -1;
		int.TryParse(manifestItem.Argument, out result);
		Debug.Log($"Remove array element at index {result} (args : {manifestItem.Argument}) on {item}, currentObjectType:{type}");
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			Array array = (Array)item;
			if (result < 0 || result >= array.Length)
			{
				return;
			}
			Array array2 = Array.CreateInstance(elementType, array.Length - 1);
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (i != result)
				{
					array2.SetValue(array.GetValue(i), num++);
				}
			}
			item = array2;
			string item2 = _objectStack[manifestItem.Indendation - 1].Item1;
			_objectStack[manifestItem.Indendation - 1] = (item2, item);
			object item3 = _objectStack[manifestItem.Indendation - 2].Item2;
			item3.GetType().GetField(item2).SetValue(item3, item);
		}
		else if (item is IList && type.IsGenericType)
		{
			IList list = item as IList;
			if (result >= 0 && result < list.Count)
			{
				list.RemoveAt(result);
			}
		}
	}

	private static void CompileRemoveArrayElementByGUID(ManifestItem manifestItem)
	{
		object item = _objectStack[manifestItem.Indendation - 1].Item2;
		Type type = item.GetType();
		ulong.TryParse(manifestItem.FieldName, out var result);
		if (result == 0L)
		{
			return;
		}
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			Array array = (Array)item;
			ClearGUIDIndexesCacheForType(elementType);
			int num = -1;
			for (int i = 0; i < array.Length; i++)
			{
				object value = array.GetValue(i);
				Type type2 = value.GetType();
				if (type2.IsArray || type2.IsPrimitive)
				{
					return;
				}
				ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(elementType, typeof(ClassGUIDAttribute));
				if (classGUIDAttribute == null)
				{
					return;
				}
				FieldInfo field = type2.GetField(classGUIDAttribute.GUIDFieldName);
				if (field.FieldType != typeof(ulong))
				{
					return;
				}
				if ((ulong)field.GetValue(value) == result)
				{
					num = i;
					break;
				}
			}
			if (num < 0 || num >= array.Length)
			{
				return;
			}
			Array array2 = Array.CreateInstance(elementType, array.Length - 1);
			int num2 = 0;
			for (int j = 0; j < array.Length; j++)
			{
				if (j != num)
				{
					array2.SetValue(array.GetValue(j), num2++);
				}
			}
			item = array2;
			string item2 = _objectStack[manifestItem.Indendation - 1].Item1;
			_objectStack[manifestItem.Indendation - 1] = (item2, item);
			object item3 = _objectStack[manifestItem.Indendation - 2].Item2;
			item3.GetType().GetField(item2).SetValue(item3, item);
		}
		else
		{
			if (!(item is IList) || !type.IsGenericType)
			{
				return;
			}
			Type type3 = type.GetGenericArguments()[0];
			if (!type3.IsClass || type3.GetInterfaces().Any((Type type5) => type5.IsGenericType && type5.GetGenericTypeDefinition() == typeof(IEquatable<>)))
			{
				return;
			}
			IList list = item as IList;
			ClearGUIDIndexesCacheForType(type3);
			int num3 = -1;
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				object obj = list[num4];
				Type type4 = obj.GetType();
				if (type4.IsArray || type4.IsPrimitive)
				{
					return;
				}
				ClassGUIDAttribute classGUIDAttribute2 = (ClassGUIDAttribute)Attribute.GetCustomAttribute(type4, typeof(ClassGUIDAttribute));
				if (classGUIDAttribute2 == null)
				{
					return;
				}
				FieldInfo field2 = type4.GetField(classGUIDAttribute2.GUIDFieldName);
				if (field2.FieldType != typeof(ulong))
				{
					return;
				}
				if ((ulong)field2.GetValue(obj) == result)
				{
					num3 = num4;
					break;
				}
			}
			if (num3 >= 0 && num3 < list.Count)
			{
				list.RemoveAt(num3);
			}
		}
	}

	private static object ParseObjectFromString(string value, Type fieldType)
	{
		if (value == null)
		{
			return null;
		}
		if (fieldType == typeof(float))
		{
			return float.Parse(value, CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(int) || fieldType.IsEnum)
		{
			return int.Parse(value, CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(byte))
		{
			return byte.Parse(value, CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(string))
		{
			return value.Replace("\\n", "\n");
		}
		if (fieldType == typeof(bool))
		{
			return bool.Parse(value);
		}
		if (fieldType == typeof(ulong))
		{
			return ulong.Parse(value);
		}
		if (fieldType == typeof(int2))
		{
			int[] array = ParseIntArray(value);
			return new int2(array[0], array[1]);
		}
		if (fieldType == typeof(int3))
		{
			int[] array2 = ParseIntArray(value);
			return new int3(array2[0], array2[1], array2[2]);
		}
		if (fieldType == typeof(int4))
		{
			int[] array3 = ParseIntArray(value);
			return new int4(array3[0], array3[1], array3[2], array3[3]);
		}
		if (fieldType == typeof(float2))
		{
			float[] array4 = ParseFloatArray(value);
			return new float2(array4[0], array4[1]);
		}
		if (fieldType == typeof(float3))
		{
			float[] array5 = ParseFloatArray(value);
			return new float3(array5[0], array5[1], array5[2]);
		}
		if (fieldType == typeof(float4))
		{
			float[] array6 = ParseFloatArray(value);
			return new float4(array6[0], array6[1], array6[2], array6[3]);
		}
		if (fieldType == typeof(Vector2))
		{
			float[] array7 = ParseFloatArray(value);
			return new Vector2(array7[0], array7[1]);
		}
		if (fieldType == typeof(Vector3))
		{
			float[] array8 = ParseFloatArray(value);
			return new Vector3(array8[0], array8[1], array8[2]);
		}
		if (fieldType == typeof(Vector4))
		{
			float[] array9 = ParseFloatArray(value);
			return new Vector4(array9[0], array9[1], array9[2], array9[3]);
		}
		if (fieldType == typeof(bool2))
		{
			bool[] array10 = ParseBoolArray(value);
			return new bool2(array10[0], array10[1]);
		}
		if (fieldType == typeof(bool3))
		{
			bool[] array11 = ParseBoolArray(value);
			return new bool3(array11[0], array11[1], array11[2]);
		}
		if (fieldType == typeof(bool4))
		{
			bool[] array12 = ParseBoolArray(value);
			return new bool4(array12[0], array12[1], array12[2], array12[3]);
		}
		if (fieldType == typeof(Color))
		{
			float[] array13 = ParseFloatArray(value);
			return new Color(array13[0], array13[1], array13[2], array13[3]);
		}
		if (fieldType == typeof(Quaternion))
		{
			float[] array14 = ParseFloatArray(value);
			return new Quaternion(array14[0], array14[1], array14[2], array14[3]);
		}
		return null;
	}

	private static int[] ParseIntArray(string value)
	{
		string[] array = value.Split(' ');
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = int.Parse(array[i], CultureInfo.InvariantCulture);
		}
		return array2;
	}

	private static float[] ParseFloatArray(string value)
	{
		string[] array = value.Split(' ');
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = float.Parse(array[i], CultureInfo.InvariantCulture);
		}
		return array2;
	}

	private static bool[] ParseBoolArray(string value)
	{
		string[] array = value.Split(' ');
		bool[] array2 = new bool[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = bool.Parse(array[i]);
		}
		return array2;
	}

	private static void Resize(ref Array array, int newSize)
	{
		Array array2 = Array.CreateInstance(array.GetType().GetElementType(), newSize);
		Array.Copy(array, array2, Math.Min(array.Length, array2.Length));
		array = array2;
	}
}
