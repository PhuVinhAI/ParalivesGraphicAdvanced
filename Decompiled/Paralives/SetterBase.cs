using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SetterBase
{
	public List<ObjectHierarchyItem> ObjectHierarchy;

	public object Object;

	public Type Type;

	public List<ObjectHierarchyItem> _backupHierarchy;

	private ulong _currentModOverride;

	public ulong CurrentMod
	{
		get
		{
			if (_currentModOverride != 0L)
			{
				return _currentModOverride;
			}
			if (ModManager.Instance.ModBeingEdited == 0L)
			{
				return ModManager.Instance.LocalMod.GUID;
			}
			return ModManager.Instance.ModBeingEdited;
		}
		protected set
		{
			_currentModOverride = value;
		}
	}

	public void SetFieldValue(object objFieldValue)
	{
		if (CurrentMod == 0L)
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIMods_SelectAModToEdit"));
			Debug.LogError("Unsupported change on all the mods, you most select a mod to edit.");
		}
		else
		{
			ObjectHierarchyService.SetFieldValueInObjectHierarchy(ref Object, objFieldValue, ObjectHierarchy, 0, out var _);
			SettingModificationUtils.SetField(AssetManager.Instance.GetOrCreateSettingOfTypeInMod(Type, CurrentMod), objFieldValue, ObjectHierarchy, SetType.Set);
		}
	}

	public void SetFieldArraySize(int newArraySize)
	{
		if (CurrentMod == 0L)
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIMods_SelectAModToEdit"));
			Debug.LogError("Unsupported change on all the mods, you most select a mod to edit.");
			return;
		}
		if (newArraySize < 0)
		{
			newArraySize = 0;
		}
		List<ArrayIndexAndGUID> addedElements = new List<ArrayIndexAndGUID>();
		ObjectHierarchyService.SetFieldArraySizeInObjectHierarchy(ref Object, newArraySize, ObjectHierarchy, 0, ref addedElements);
		if (ModManager.Instance.IsMainModBeingEdited)
		{
			SettingModificationUtils.SetField(AssetManager.Instance.GetOrCreateSettingOfTypeInMod(Type, CurrentMod), newArraySize, ObjectHierarchy, SetType.SetArraySize);
		}
	}

	public void RemoveFieldArrayAtIndex(int index)
	{
		ObjectHierarchyAndSettingModificationUtils.RemoveArrayElementAtIndex(ref Object, Type, CurrentMod, index, ObjectHierarchy);
	}

	public void Reset()
	{
		if (_backupHierarchy == null)
		{
			_backupHierarchy = new List<ObjectHierarchyItem>();
			_backupHierarchy.AddRange(ObjectHierarchy);
		}
		else
		{
			ObjectHierarchy.Clear();
			ObjectHierarchy.AddRange(_backupHierarchy);
		}
	}
}
