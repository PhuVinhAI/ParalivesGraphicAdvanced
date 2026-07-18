using System;
using System.Collections.Generic;
using UnityEngine;

public static class ObjectHierarchyAndSettingModificationUtils
{
	public static void RemoveArrayElementAtIndex(ref object sourceObject, Type sourceObjectType, ulong modGuid, int arrayIndexToRemove, List<ObjectHierarchyItem> objectHierarchy, bool saveSettingAsset = true)
	{
		if (modGuid == 0L)
		{
			Debug.LogError("Unsupported change on all the mods, you most select a mod to edit.");
		}
		else
		{
			if (arrayIndexToRemove < 0)
			{
				return;
			}
			ObjectHierarchyService.RemoveArrayElementAtIndexInObjectHierarchy(ref sourceObject, arrayIndexToRemove, objectHierarchy, 0, out var removedGUID);
			if (saveSettingAsset)
			{
				AssetSetting orCreateSettingOfTypeInMod = AssetManager.Instance.GetOrCreateSettingOfTypeInMod(sourceObjectType, modGuid);
				if (ModManager.Instance.IsMainModBeingEdited)
				{
					SettingModificationUtils.SetField(orCreateSettingOfTypeInMod, arrayIndexToRemove, objectHierarchy, SetType.RemoveAtIndex);
				}
				else if (removedGUID != 0L)
				{
					SettingModificationUtils.SetField(orCreateSettingOfTypeInMod, removedGUID, objectHierarchy, SetType.RemoveByGUID);
				}
				else
				{
					Debug.LogError($"Unsupported remove array element at index on none-ClassGUIDAttribute class, {sourceObjectType}");
				}
			}
		}
	}
}
