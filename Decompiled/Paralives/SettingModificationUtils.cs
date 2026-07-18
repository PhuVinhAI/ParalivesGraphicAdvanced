using System;
using System.Collections.Generic;
using System.Globalization;
using Unity.Mathematics;
using UnityEngine;

public class SettingModificationUtils
{
	public static int PreviousArrayElementIndex;

	public static void SetField(AssetSetting assetSetting, object objFieldValue, List<ObjectHierarchyItem> objectHierarchy, SetType setType)
	{
		Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg($"<b>SetField- objFieldValue:{objFieldValue} setType:{setType}</b>", "SetField", 16, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingModificationUtils.cs");
		UIInspectorComponentVisual.LogManifestItemHierarchy(assetSetting.RootManifestItem);
		UIInspectorComponentVisual.LogHierarchy(objectHierarchy);
		SetFieldRecursive(assetSetting, assetSetting.RootManifestItem, objFieldValue, objectHierarchy, 0, setType, ModManager.Instance.IsMainModBeingEditedConsideringLanguageTranslations);
	}

	public static void SetField(ManifestItem parentManifestItem, object objFieldValue, List<ObjectHierarchyItem> objectHierarchy, SetType setType, bool isMainMod)
	{
		SetFieldRecursive(null, parentManifestItem, objFieldValue, objectHierarchy, 0, setType, isMainMod);
	}

	private static void SetFieldRecursive(AssetSetting assetSetting, ManifestItem parentManifestItem, object objFieldValue, List<ObjectHierarchyItem> objectHierarchy, int currentObjectHierarchyIndex, SetType setType, bool isMainMod)
	{
		Logger<UIInspectorComponentVisual>.GetLogger()?.LogMsg($"SetFieldRecursive- parentManifestItem:{parentManifestItem.FieldName} objFieldValue:{objFieldValue} currentObjectHierarchyIndex:{currentObjectHierarchyIndex} setType:{setType}", "SetFieldRecursive", 30, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\SettingModificationUtils.cs");
		ObjectHierarchyItem objectHierarchyItem = objectHierarchy[currentObjectHierarchyIndex];
		bool flag = currentObjectHierarchyIndex == objectHierarchy.Count - 1;
		ManifestItem manifestItem = null;
		if (objectHierarchyItem.IsArrayElement)
		{
			string text = objectHierarchyItem.ArrayIndex.ToString();
			foreach (ManifestItem child in parentManifestItem.Children)
			{
				if (isMainMod)
				{
					if (child.Operation == ManifestOperation.SetArrayElementAtIndex && child.FieldName == text)
					{
						manifestItem = child;
						break;
					}
				}
				else if (objectHierarchyItem.GUID == 0L)
				{
					if (child.Operation == ManifestOperation.AddArrayElement && child.FieldName == text)
					{
						manifestItem = child;
						break;
					}
				}
				else if (child.FieldName == objectHierarchyItem.GUID.ToString() && (child.Operation == ManifestOperation.SetArrayElementByGUID || child.Operation == ManifestOperation.AddArrayElementByGUID))
				{
					manifestItem = child;
					break;
				}
			}
		}
		else
		{
			foreach (ManifestItem child2 in parentManifestItem.Children)
			{
				if (child2.FieldName == objectHierarchyItem.FieldName)
				{
					manifestItem = child2;
					break;
				}
			}
		}
		if (manifestItem == null)
		{
			ManifestItem manifestItem2 = ((!objectHierarchyItem.IsArrayElement) ? new ManifestItem(ManifestOperation.SetField, currentObjectHierarchyIndex + 1, parentManifestItem, objectHierarchyItem.FieldName) : ((!isMainMod) ? new ManifestItem(ManifestOperation.SetArrayElementByGUID, currentObjectHierarchyIndex + 1, parentManifestItem, objectHierarchyItem.GUID.ToString()) : new ManifestItem(ManifestOperation.SetArrayElementAtIndex, currentObjectHierarchyIndex + 1, parentManifestItem, objectHierarchyItem.ArrayIndex.ToString())));
			if (manifestItem2 != null)
			{
				parentManifestItem.Children.Add(manifestItem2);
				manifestItem = manifestItem2;
			}
		}
		if (flag)
		{
			switch (setType)
			{
			case SetType.Set:
			{
				Type type = objFieldValue.GetType();
				manifestItem.Argument = ObjectToString(objFieldValue, type);
				break;
			}
			case SetType.SetArraySize:
				if (isMainMod)
				{
					SetArraySize(manifestItem, (int)objFieldValue, currentObjectHierarchyIndex + 1);
				}
				else
				{
					AddArrayElementAtIndexOnMods(manifestItem, (int)objFieldValue, currentObjectHierarchyIndex + 1);
				}
				break;
			case SetType.RemoveAtIndex:
				if (isMainMod)
				{
					RemoveArrayElementAtIndexOnMainMod(manifestItem, (int)objFieldValue, currentObjectHierarchyIndex + 1);
				}
				else
				{
					RemoveArrayElementAtIndexOnMods(manifestItem, (int)objFieldValue, currentObjectHierarchyIndex + 1);
				}
				break;
			case SetType.RemoveByGUID:
				RemoveArrayElementByGUIDOnMods(manifestItem, (ulong)objFieldValue, currentObjectHierarchyIndex + 1);
				break;
			case SetType.ReorderArrayElement:
				ReorderArrayElementAtIndex(manifestItem, (int)objFieldValue, currentObjectHierarchyIndex + 1);
				break;
			case SetType.AddArrayAtGUID:
				AddArrayElementAtGUIDOnMods(manifestItem, (ulong)objFieldValue, currentObjectHierarchyIndex + 1);
				break;
			default:
				Debug.LogError($"Missing case for setType: {setType}");
				break;
			}
			if (assetSetting != null)
			{
				AssetManager.DirtyAssetSettings.AddUnique(assetSetting);
			}
		}
		else
		{
			SetFieldRecursive(assetSetting, manifestItem, objFieldValue, objectHierarchy, currentObjectHierarchyIndex + 1, setType, isMainMod);
		}
	}

	private static void AddArrayElementAtIndexOnMods(ManifestItem parentManifestItem, int arraySize, int currentObjectHierarchyIndex)
	{
		Debug.LogError("AddArrayElementAtIndexOnMods unsupported.");
	}

	private static void SetArrayElementAtGUIDOnMods(ManifestItem parentManifestItem, ulong guid, int currentObjectHierarchyIndex)
	{
		ManifestItem item = new ManifestItem(ManifestOperation.SetArrayElementByGUID, currentObjectHierarchyIndex + 1, parentManifestItem, guid.ToString());
		parentManifestItem.Children.Add(item);
	}

	private static void AddArrayElementAtGUIDOnMods(ManifestItem parentManifestItem, ulong guid, int currentObjectHierarchyIndex)
	{
		ManifestItem item = new ManifestItem(ManifestOperation.AddArrayElementByGUID, currentObjectHierarchyIndex + 1, parentManifestItem, guid.ToString());
		parentManifestItem.Children.Add(item);
	}

	private static void SetArraySize(ManifestItem parentManifestItem, int arraySize, int currentObjectHierarchyIndex)
	{
		ManifestItem manifestItem = null;
		foreach (ManifestItem child in parentManifestItem.Children)
		{
			if (child.Operation == ManifestOperation.SetArraySize)
			{
				manifestItem = child;
			}
		}
		if (manifestItem == null)
		{
			manifestItem = new ManifestItem(ManifestOperation.SetArraySize, currentObjectHierarchyIndex + 1, parentManifestItem, arraySize.ToString());
			parentManifestItem.Children.Insert(0, manifestItem);
		}
		manifestItem.FieldName = arraySize.ToString();
		for (int i = 0; i < parentManifestItem.Children.Count; i++)
		{
			ManifestItem manifestItem2 = parentManifestItem.Children[i];
			if (manifestItem2.Operation == ManifestOperation.SetArrayElementAtIndex && int.Parse(manifestItem2.FieldName) >= arraySize)
			{
				parentManifestItem.Children.RemoveAt(i);
				i--;
			}
		}
	}

	private static void RemoveArrayElementAtIndexOnMainMod(ManifestItem parentManifestItem, int arrayIndexToRemove, int currentObjectHierarchyIndex)
	{
		ManifestItem manifestItem = null;
		foreach (ManifestItem child in parentManifestItem.Children)
		{
			if (child.Operation == ManifestOperation.SetArraySize)
			{
				manifestItem = child;
			}
		}
		if (manifestItem == null)
		{
			manifestItem = new ManifestItem(ManifestOperation.SetArraySize, currentObjectHierarchyIndex + 1, parentManifestItem, "0");
			parentManifestItem.Children.Insert(0, manifestItem);
		}
		else
		{
			manifestItem.FieldName = (int.Parse(manifestItem.FieldName) - 1).ToString();
		}
		for (int i = 0; i < parentManifestItem.Children.Count; i++)
		{
			ManifestItem manifestItem2 = parentManifestItem.Children[i];
			if (manifestItem2.Operation == ManifestOperation.SetArrayElementAtIndex)
			{
				int num = int.Parse(manifestItem2.FieldName);
				if (num == arrayIndexToRemove)
				{
					parentManifestItem.Children.RemoveAt(i);
					i--;
				}
				else if (num >= arrayIndexToRemove)
				{
					manifestItem2.FieldName = (num - 1).ToString();
				}
			}
		}
	}

	private static void RemoveArrayElementAtIndexOnMods(ManifestItem parentManifestItem, int arrayIndexToRemove, int currentObjectHierarchyIndex)
	{
		ManifestItem item = new ManifestItem(ManifestOperation.RemoveArrayElementAtIndex, currentObjectHierarchyIndex + 1, parentManifestItem, "", arrayIndexToRemove.ToString());
		parentManifestItem.Children.Add(item);
	}

	private static void RemoveArrayElementByGUIDOnMods(ManifestItem parentManifestItem, ulong guidToRemove, int currentObjectHierarchyIndex)
	{
		ManifestItem manifestItem = null;
		ManifestItem manifestItem2 = null;
		string text = guidToRemove.ToString();
		foreach (ManifestItem child in parentManifestItem.Children)
		{
			if (child.Operation == ManifestOperation.AddArrayElementByGUID && child.FieldName == text)
			{
				manifestItem = child;
			}
			else if (child.Operation == ManifestOperation.SetArrayElementByGUID && child.FieldName == text)
			{
				manifestItem2 = child;
			}
		}
		if (manifestItem == null || manifestItem2 != null)
		{
			ManifestItem item = new ManifestItem(ManifestOperation.RemoveArrayElementByGUID, currentObjectHierarchyIndex + 1, parentManifestItem, text);
			parentManifestItem.Children.Add(item);
		}
		if (manifestItem != null)
		{
			UIInspectorComponentVisual.LogManifestItemHierarchy(manifestItem);
			parentManifestItem.Children.Remove(manifestItem);
		}
		if (manifestItem2 != null)
		{
			UIInspectorComponentVisual.LogManifestItemHierarchy(manifestItem2);
			parentManifestItem.Children.Remove(manifestItem2);
		}
	}

	private static void ReorderArrayElementAtIndex(ManifestItem parentManifestItem, int newArrayIndex, int currentObjectHierarchyIndex)
	{
		foreach (ManifestItem child in parentManifestItem.Children)
		{
			_ = child.Operation;
			_ = 2;
		}
		for (int i = 0; i < parentManifestItem.Children.Count; i++)
		{
			ManifestItem manifestItem = parentManifestItem.Children[i];
			if (manifestItem.Operation == ManifestOperation.SetArrayElementAtIndex)
			{
				int num = int.Parse(manifestItem.FieldName);
				if (newArrayIndex > PreviousArrayElementIndex && num > PreviousArrayElementIndex && num <= newArrayIndex)
				{
					manifestItem.FieldName = (num - 1).ToString();
				}
				else if (newArrayIndex < PreviousArrayElementIndex && num < PreviousArrayElementIndex && num >= newArrayIndex)
				{
					manifestItem.FieldName = (num + 1).ToString();
				}
				if (num == PreviousArrayElementIndex)
				{
					manifestItem.FieldName = newArrayIndex.ToString();
				}
			}
		}
	}

	private static string ObjectToString(object obj, Type fieldType)
	{
		if (fieldType == typeof(float))
		{
			return ((float)obj).ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(int) || fieldType.IsEnum)
		{
			return ((int)obj).ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(byte))
		{
			return ((byte)obj).ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(string))
		{
			return FormatService.MakeStringLineBreaksFileWritingFriendly(obj.ToString());
		}
		if (fieldType == typeof(bool))
		{
			return obj.ToString();
		}
		if (fieldType == typeof(ulong))
		{
			return obj.ToString();
		}
		if (fieldType == typeof(int2))
		{
			int2 int5 = (int2)obj;
			return int5.x.ToString(CultureInfo.InvariantCulture) + " " + int5.y.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(int3))
		{
			int3 int6 = (int3)obj;
			return int6.x.ToString(CultureInfo.InvariantCulture) + " " + int6.y.ToString(CultureInfo.InvariantCulture) + " " + int6.z.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(int4))
		{
			int4 int7 = (int4)obj;
			return int7.x.ToString(CultureInfo.InvariantCulture) + " " + int7.y.ToString(CultureInfo.InvariantCulture) + " " + int7.z.ToString(CultureInfo.InvariantCulture) + " " + int7.w.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(float2))
		{
			float2 float5 = (float2)obj;
			return float5.x.ToString(CultureInfo.InvariantCulture) + " " + float5.y.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(float3))
		{
			float3 float6 = (float3)obj;
			return float6.x.ToString(CultureInfo.InvariantCulture) + " " + float6.y.ToString(CultureInfo.InvariantCulture) + " " + float6.z.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(float4))
		{
			float4 float7 = (float4)obj;
			return float7.x.ToString(CultureInfo.InvariantCulture) + " " + float7.y.ToString(CultureInfo.InvariantCulture) + " " + float7.z.ToString(CultureInfo.InvariantCulture) + " " + float7.w.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(Vector2))
		{
			Vector2 vector = (Vector2)obj;
			return vector.x.ToString(CultureInfo.InvariantCulture) + " " + vector.y.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(Vector3))
		{
			Vector3 vector2 = (Vector3)obj;
			return vector2.x.ToString(CultureInfo.InvariantCulture) + " " + vector2.y.ToString(CultureInfo.InvariantCulture) + " " + vector2.z.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(Vector4))
		{
			Vector4 vector3 = (Vector4)obj;
			return vector3.x.ToString(CultureInfo.InvariantCulture) + " " + vector3.y.ToString(CultureInfo.InvariantCulture) + " " + vector3.z.ToString(CultureInfo.InvariantCulture) + " " + vector3.w.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(bool2))
		{
			bool2 bool5 = (bool2)obj;
			return $"{bool5.x} {bool5.y}";
		}
		if (fieldType == typeof(bool3))
		{
			bool3 bool6 = (bool3)obj;
			return $"{bool6.x} {bool6.y} {bool6.z}";
		}
		if (fieldType == typeof(bool4))
		{
			bool4 bool7 = (bool4)obj;
			return $"{bool7.x} {bool7.y} {bool7.z} {bool7.w}";
		}
		if (fieldType == typeof(Color))
		{
			Color color = (Color)obj;
			return color.r.ToString(CultureInfo.InvariantCulture) + " " + color.g.ToString(CultureInfo.InvariantCulture) + " " + color.b.ToString(CultureInfo.InvariantCulture) + " " + color.a.ToString(CultureInfo.InvariantCulture);
		}
		if (fieldType == typeof(Quaternion))
		{
			Quaternion quaternion2 = (Quaternion)obj;
			return quaternion2.x.ToString(CultureInfo.InvariantCulture) + " " + quaternion2.y.ToString(CultureInfo.InvariantCulture) + " " + quaternion2.z.ToString(CultureInfo.InvariantCulture) + " " + quaternion2.w.ToString(CultureInfo.InvariantCulture);
		}
		return null;
	}
}
