using System;
using System.Collections.Generic;
using UnityEngine;

public class UIModsTagsSelection : UIWindow
{
	[Header("References")]
	public UIList UIListTags;

	public int OffsetSubCategorySizePercentage;

	private IWorkshopAsset _workshopAsset;

	private Action _onEndCallback;

	private Vector2 _fullSize;

	public List<SteamworksService.SteamWorkshopTag> SelectedTags { get; set; }

	public void Awake()
	{
		UIModsTagsSelectionTagItem uIModsTagsSelectionTagItem = UIListTags.ItemModel as UIModsTagsSelectionTagItem;
		_fullSize = uIModsTagsSelectionTagItem.GetComponent<RectTransform>().rect.size;
	}

	public void Init(IWorkshopAsset assetMod, Action onEndCallback)
	{
		_workshopAsset = assetMod;
		_onEndCallback = onEndCallback;
		SelectedTags = new List<SteamworksService.SteamWorkshopTag>();
		SteamworksService.SteamWorkshopTag[] allSteamWorkshopTags = SteamworksService.Instance.AllSteamWorkshopTags;
		int index = 0;
		SteamworksService.SteamWorkshopTag[] array = allSteamWorkshopTags;
		foreach (SteamworksService.SteamWorkshopTag steamWorkshopTag in array)
		{
			string displayName = steamWorkshopTag.DisplayName;
			if (!displayName.StartsWith(assetMod.WorkshopTag))
			{
				continue;
			}
			UIModsTagsSelectionTagItem itemAtIndex = UIListTags.GetItemAtIndex<UIModsTagsSelectionTagItem>(index++);
			bool flag = displayName == assetMod.WorkshopTag + "_" + assetMod.WorkshopTag;
			if (flag)
			{
				SelectedTags.Add(steamWorkshopTag);
			}
			if (assetMod.WorkshopUserTags != null)
			{
				string[] workshopUserTags = assetMod.WorkshopUserTags;
				for (int j = 0; j < workshopUserTags.Length; j++)
				{
					if (workshopUserTags[j] == displayName)
					{
						SelectedTags.Add(steamWorkshopTag);
					}
				}
			}
			string[] array2 = steamWorkshopTag.DisplayName.Split('_');
			bool flag2 = array2.Length > 2 && array2[1] != array2[2] && array2[1] != "General" && array2[0] == "Mod";
			itemAtIndex.GetComponent<RectTransform>().sizeDelta = (flag2 ? new Vector2(_fullSize.x * (float)OffsetSubCategorySizePercentage / 100f, _fullSize.y) : _fullSize);
			itemAtIndex.Init(this, steamWorkshopTag, !flag);
		}
		UIListTags.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void OnClickValidate()
	{
		List<string> list = new List<string>();
		foreach (SteamworksService.SteamWorkshopTag selectedTag in SelectedTags)
		{
			if (selectedTag.DisplayName != _workshopAsset.WorkshopTag + "_" + _workshopAsset.WorkshopTag)
			{
				list.Add(selectedTag.DisplayName);
			}
		}
		_workshopAsset.WorkshopUserTags = list.ToArray();
		_onEndCallback();
		Hide();
	}

	public override void Hide()
	{
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}
}
