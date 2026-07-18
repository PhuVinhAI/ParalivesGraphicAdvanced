using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class BuildModeCatalogTags : SettingBase
{
	public BuildModeCatalogTag[] Tags;

	public bool DisplayItemNamesInCatalogue;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] BuildModeMainTags;

	[Header("Shortcuts")]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong WallModeTag;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong LotPerimeterModeTag;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong TerrainTools;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong Catalogue;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong Search;

	[Header("UI")]
	public float UIScaleThresholdForLowerUI;

	[Header("Room references")]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] BedroomTags;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] BathroomTags;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] DoorTags;

	[Header("Debug")]
	[Tooltip("If false, items that are not in any catalogue categories will not show up in search either")]
	[Dangerous(true, 0f)]
	public bool ShowNonCategorizedItems = true;

	public BuildModeCatalogTag GetTagByGUID(ulong guid)
	{
		BuildModeCatalogTag[] tags = Tags;
		foreach (BuildModeCatalogTag buildModeCatalogTag in tags)
		{
			if (buildModeCatalogTag.GUID == guid)
			{
				return buildModeCatalogTag;
			}
		}
		return null;
	}

	public string GetSlotDisplayName(ulong guid)
	{
		BuildModeCatalogTag tagByGUID = GetTagByGUID(guid);
		if (tagByGUID != null)
		{
			return tagByGUID.DisplayName;
		}
		return "No Tag";
	}

	public (BuildModeCatalogTag tag, int index) GetTagAndIndexByGUID(ulong GUID)
	{
		for (int i = 0; i < Tags.Length; i++)
		{
			if (Tags[i].GUID == GUID)
			{
				return (tag: Tags[i], index: i);
			}
		}
		return (tag: null, index: -1);
	}

	public bool ItemHasAllRequiredTags(UlongAndGuid[] itemTagGUIDs, ulong[] requiredTagGUIDs)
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
			if (GetTagByGUID(num).ShowsChildAndGrandchildOfParentTag)
			{
				foreach (ulong parentTag in GetParentTags(num))
				{
					if (flag)
					{
						break;
					}
					UlongAndGuid[] array = itemTagGUIDs;
					foreach (UlongAndGuid ulongAndGuid in array)
					{
						if (flag)
						{
							break;
						}
						if (IsTagOrChildOfTag(ulongAndGuid, parentTag, force: true))
						{
							flag = true;
							break;
						}
					}
				}
			}
			else
			{
				UlongAndGuid[] array = itemTagGUIDs;
				foreach (UlongAndGuid ulongAndGuid2 in array)
				{
					if (IsTagOrChildOfTag(ulongAndGuid2, num))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTagOrChildOfTag(ulong tagGUID, ulong comparingToTagGUID, bool force = false)
	{
		if (tagGUID == comparingToTagGUID)
		{
			return true;
		}
		BuildModeCatalogTag tagByGUID = GetTagByGUID(comparingToTagGUID);
		if (tagByGUID == null || tagByGUID.ChildTags == null)
		{
			return false;
		}
		UlongAndGuid[] childTags = tagByGUID.ChildTags;
		foreach (UlongAndGuid ulongAndGuid in childTags)
		{
			if ((tagByGUID.ShowsItemsOfChildTags || force) && IsTagOrChildOfTag(tagGUID, ulongAndGuid))
			{
				return true;
			}
		}
		return false;
	}

	public bool CompareTagToTags(ulong mustHaveTag, UlongAndGuid[] tags)
	{
		if (mustHaveTag == 0L || tags == null)
		{
			return false;
		}
		if (tags.Contains(mustHaveTag))
		{
			return true;
		}
		BuildModeCatalogTag tagByGUID = GetTagByGUID(mustHaveTag);
		if (tagByGUID == null)
		{
			return false;
		}
		if (tagByGUID.ChildTags != null)
		{
			UlongAndGuid[] childTags = tagByGUID.ChildTags;
			foreach (UlongAndGuid value in childTags)
			{
				if (tags.Contains(value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CompareTagsToTags(ulong[] mustHaveTags, UlongAndGuid[] tags)
	{
		if (mustHaveTags == null || tags == null)
		{
			return false;
		}
		foreach (UlongAndGuid ulongAndGuid in tags)
		{
			if (mustHaveTags.Contains<ulong>(ulongAndGuid))
			{
				return true;
			}
		}
		return false;
	}

	public bool CompareTagsToTags(UlongAndGuid[] mustHaveTags, UlongAndGuid[] tags)
	{
		if (mustHaveTags == null || tags == null)
		{
			return false;
		}
		foreach (UlongAndGuid value in tags)
		{
			if (mustHaveTags.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	public List<ulong> GetParentTags(ulong tagGUID)
	{
		List<ulong> list = new List<ulong>();
		BuildModeCatalogTag[] tags = Tags;
		foreach (BuildModeCatalogTag buildModeCatalogTag in tags)
		{
			if (buildModeCatalogTag.ChildTags == null)
			{
				continue;
			}
			UlongAndGuid[] childTags = buildModeCatalogTag.ChildTags;
			for (int j = 0; j < childTags.Length; j++)
			{
				if (childTags[j] == tagGUID)
				{
					list.Add(buildModeCatalogTag.GUID);
				}
			}
		}
		return list;
	}

	public string GetTagsText(UlongAndGuid[] tags, bool getLastTagOnly = false)
	{
		string text = "";
		if (tags == null)
		{
			return text;
		}
		foreach (UlongAndGuid ulongAndGuid in tags)
		{
			BuildModeCatalogTag tagByGUID = GetTagByGUID(ulongAndGuid);
			if (tagByGUID != null && !tagByGUID.DisplayName.CustomStartsWith("_"))
			{
				string text2 = TranslationManager.Get("ItemTag_" + tagByGUID.DisplayName);
				if (!(text2 == "ItemTag_" + tagByGUID.DisplayName))
				{
					text = ((!getLastTagOnly) ? (text + text2 + ", ") : (text2 + ", "));
				}
			}
		}
		if (text != "")
		{
			text = text.Substring(0, text.Length - 2);
		}
		return text;
	}
}
