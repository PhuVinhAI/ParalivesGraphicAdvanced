using System.Collections.Generic;

namespace Setting;

[GenerateSettingAPI]
public class CharacterCreatorTags : SettingBase
{
	public CharacterCreatorTag[] Tags;

	public ZoomRange[] AllZoomRanges;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] CharacterCreatorMainTags;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CharacterCreatorClothingTag;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CharacterCreatorIdentityTag;

	[Tooltip("Number of children recursions the Unequip All method will call (1 for current tag only, 2 for one level of children).")]
	public int MaxRecursiveLevelForUnequipAll;

	[Tooltip("Number of children recursions the HideAll method will call (1 for current tag only, 2 for one level of children).")]
	public int MaxRecursiveLevelForTemporaryHide;

	public AudioEquipmentCategory DefaultAudioEquipmentCategory = AudioEquipmentCategory.General;

	public CharacterCreatorTag GetTagByGUID(ulong guid)
	{
		CharacterCreatorTag[] tags = Tags;
		foreach (CharacterCreatorTag characterCreatorTag in tags)
		{
			if (characterCreatorTag.GUID == guid)
			{
				return characterCreatorTag;
			}
		}
		return null;
	}

	public (CharacterCreatorTag tag, int index) GetTagAndIndexByGUID(ulong guid)
	{
		for (int i = 0; i < Tags.Length; i++)
		{
			if (Tags[i].GUID == guid)
			{
				return (tag: Tags[i], index: i);
			}
		}
		return (tag: null, index: -1);
	}

	public ZoomRange GetZoomRangeByGUID(ulong guid)
	{
		ZoomRange[] allZoomRanges = AllZoomRanges;
		foreach (ZoomRange zoomRange in allZoomRanges)
		{
			if (zoomRange.GUID == guid)
			{
				return zoomRange;
			}
		}
		return null;
	}

	public bool IsTagOrChildOfRequiredTag(ulong tagGUID, ulong requiredTagGUID)
	{
		if (tagGUID == requiredTagGUID)
		{
			return true;
		}
		CharacterCreatorTag tagByGUID = GetTagByGUID(tagGUID);
		CharacterCreatorTag tagByGUID2 = GetTagByGUID(requiredTagGUID);
		if (tagByGUID == null || tagByGUID2 == null || tagByGUID2.ChildrenTagsInCharacterCreatorUI == null)
		{
			return false;
		}
		UlongAndGuid[] childrenTagsInCharacterCreatorUI = tagByGUID2.ChildrenTagsInCharacterCreatorUI;
		foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
		{
			if (tagGUID == ulongAndGuid)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTagOrChildOfRequiredTagRecursive(ulong tagGUID, ulong requiredTagGUID)
	{
		if (tagGUID == requiredTagGUID)
		{
			return true;
		}
		CharacterCreatorTag tagByGUID = GetTagByGUID(tagGUID);
		CharacterCreatorTag tagByGUID2 = GetTagByGUID(requiredTagGUID);
		if (tagByGUID == null || tagByGUID2 == null || tagByGUID2.ChildrenTagsInCharacterCreatorUI == null)
		{
			return false;
		}
		UlongAndGuid[] childrenTagsInCharacterCreatorUI = tagByGUID2.ChildrenTagsInCharacterCreatorUI;
		foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
		{
			if (IsTagOrChildOfRequiredTagRecursive(tagGUID, ulongAndGuid))
			{
				return true;
			}
		}
		return false;
	}

	public void GetAllChildren(ulong tag, ref List<ulong> listOfTags)
	{
		listOfTags.Add(tag);
		CharacterCreatorTag tagByGUID = GetTagByGUID(tag);
		if (tagByGUID.ChildrenTagsInCharacterCreatorUI != null)
		{
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = tagByGUID.ChildrenTagsInCharacterCreatorUI;
			foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
			{
				GetAllChildren(ulongAndGuid, ref listOfTags);
			}
		}
	}

	public bool ItemHasAllRequiredTags(ulong[] itemTagGUIDs, ulong[] requiredTagGUIDs)
	{
		if (requiredTagGUIDs == null || requiredTagGUIDs.Length == 0)
		{
			return true;
		}
		if (itemTagGUIDs == null || itemTagGUIDs.Length == 0)
		{
			return false;
		}
		foreach (ulong num in requiredTagGUIDs)
		{
			bool flag = false;
			for (int j = 0; j < itemTagGUIDs.Length; j++)
			{
				if (itemTagGUIDs[j] == num)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public ulong GetParent(ulong tagGUID, bool allowMainTag = true)
	{
		CharacterCreatorTag[] tags = Tags;
		foreach (CharacterCreatorTag characterCreatorTag in tags)
		{
			if ((allowMainTag || !CharacterCreatorMainTags.Contains(characterCreatorTag.GUID)) && characterCreatorTag.ChildrenTagsInCharacterCreatorUI != null && characterCreatorTag.ChildrenTagsInCharacterCreatorUI.Contains(tagGUID))
			{
				return characterCreatorTag.GUID;
			}
		}
		return 0uL;
	}

	public Dictionary<ulong, int> GetOrderedTags(ulong topTag, Dictionary<ulong, int> dictionary, int count)
	{
		if (dictionary.ContainsKey(topTag))
		{
			return dictionary;
		}
		dictionary.Add(topTag, count);
		CharacterCreatorTag tagByGUID = GetTagByGUID(topTag);
		if (tagByGUID.ChildrenTagsInCharacterCreatorUI != null)
		{
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = tagByGUID.ChildrenTagsInCharacterCreatorUI;
			foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
			{
				dictionary = GetOrderedTags(ulongAndGuid, dictionary, count++);
			}
		}
		return dictionary;
	}
}
