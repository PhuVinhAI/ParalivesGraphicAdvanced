using System;
using UnityEngine;

public class InspectorFilterManager
{
	private static readonly Lazy<InspectorFilterManager> lazy = new Lazy<InspectorFilterManager>(() => new InspectorFilterManager());

	private const string _playerPrefsKey = "InspectorFilters";

	public static InspectorFilterManager Instance => lazy.Value;

	public InspectorFilters InspectorFilters { get; set; }

	private InspectorFilterManager()
	{
		Load();
	}

	private void Load()
	{
		if (PlayerPrefs.HasKey("InspectorFilters"))
		{
			string json = PlayerPrefs.GetString("InspectorFilters");
			InspectorFilters = JsonUtility.FromJson<InspectorFilters>(json);
		}
		else
		{
			InspectorFilters = new InspectorFilters();
		}
	}

	public void Save()
	{
		string value = JsonUtility.ToJson(InspectorFilters, prettyPrint: false);
		PlayerPrefs.SetString("InspectorFilters", value);
	}

	public bool IsGUIDAccepted(ulong guid, InspectorFilterTypes inspectorFilterType)
	{
		return IsAcceptedInGUIDArray(GetUlongArray(inspectorFilterType));
		bool IsAcceptedInGUIDArray(ulong[] array)
		{
			if (array == null || array.Length == 0)
			{
				return true;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == guid)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool AreGUIDsAccepted(ulong[] guids, InspectorFilterTypes inspectorFilterType)
	{
		ulong[] ulongArray = GetUlongArray(inspectorFilterType);
		if (ulongArray == null || ulongArray.Length == 0)
		{
			return true;
		}
		if (guids == null)
		{
			return false;
		}
		foreach (ulong guid in guids)
		{
			if (IsGUIDAccepted(guid, inspectorFilterType))
			{
				return true;
			}
		}
		return false;
	}

	private ulong[] GetUlongArray(InspectorFilterTypes inspectorFilterType)
	{
		return inspectorFilterType switch
		{
			InspectorFilterTypes.CharacterModelGUID => InspectorFilters.CharacterModels, 
			InspectorFilterTypes.CharacterCreatorTag => InspectorFilters.CharacterCreatorTags, 
			InspectorFilterTypes.CharacterYOffset => InspectorFilters.CharacterYOffsets, 
			_ => null, 
		};
	}
}
