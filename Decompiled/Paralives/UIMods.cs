using System.Collections.Generic;
using UnityEngine;

public class UIMods : UIWindow
{
	[Header("References")]
	public UIList ItemList;

	public ParaToggle ToggleAllMods;

	public TranslatedText LabelHeaderAllMods;

	public GameObject HeaderAllMods;

	public RectTransform MoreOptionsButton;

	public static bool Dirty;

	private void Start()
	{
		RefreshUI();
	}

	private void Update()
	{
		if (Dirty)
		{
			RefreshUI();
			Dirty = false;
		}
	}

	public void RefreshUI()
	{
		int index = 0;
		if (Application.isEditor)
		{
			ItemList.GetItemAtIndex<UIModsItem>(index++).Init(this, ModManager.MainModGUID);
		}
		List<AssetMod> list = new List<AssetMod>();
		bool flag = PlayerPrefs.GetInt("EnableAllMods") == 1;
		ToggleAllMods.IsOn = flag;
		int num = 0;
		foreach (ulong mod in ModManager.Instance.Mods)
		{
			AssetMod assetMod = (AssetMod)AssetManager.Instance.GetAsset(mod);
			assetMod.SetModWorkshopStatus();
			if (!assetMod.IsSystemMod && !assetMod.IsMainMod)
			{
				if (flag)
				{
					list.Add(assetMod);
				}
				num++;
			}
		}
		HeaderAllMods.SetActive(num != 0);
		if (flag)
		{
			if (num == 1)
			{
				LabelHeaderAllMods.Key = "UIMods_Header1ModEnabled";
				LabelHeaderAllMods.SetParameters("1");
			}
			else
			{
				LabelHeaderAllMods.Key = "UIMods_HeaderModsEnabled";
				LabelHeaderAllMods.SetParameters(num.ToString());
			}
		}
		else
		{
			LabelHeaderAllMods.Key = "UIMods_HeaderNoModEnabled";
		}
		list.Sort((AssetMod a, AssetMod b) => a.FileNameNoExtension.CompareTo(b.FileNameNoExtension));
		foreach (AssetMod item in list)
		{
			ItemList.GetItemAtIndex<UIModsItem>(index++).Init(this, item.GUID);
		}
		ItemList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void OnCreateNewModButtonClicked()
	{
		UI.Get<UIForm>(base.PlayerOwnerIndex).Show("UIMods_NewModTitle", new UIFormItemData
		{
			LabelKey = "UIMods_NewModLabel",
			SetAction = OnCreateNewModNameInputed,
			CharacterLimit = 64
		});
		RefreshUI();
	}

	private void OnCreateNewModNameInputed(int fieldIndexEditedInUIForm, string newModName)
	{
		if (!(newModName.Trim() == string.Empty))
		{
			ModManager.Instance.CreateNewEmptyMod(newModName, isSystemMod: false, "", userCreatedMod: true);
			RefreshUI();
		}
	}

	public void OnBrowseNewModsToInstallButtonClicked()
	{
		SteamworksService.Instance.OpenURL("https://steamcommunity.com/workshop/browse/?appid=1118520&searchtext=&childpublishedfileid=0&browsesort=trend&section=readytouseitems&admin_view=1&requiredtags%5B%5D=Modpacks&created_date_range_filter_start=0&created_date_range_filter_end=0&updated_date_range_filter_start=0&updated_date_range_filter_end=0");
	}

	public void OnToggleAllMods()
	{
		ModManager.Instance.ToggleAllMods();
		Dirty = true;
	}

	public void OnClickMoreOptions()
	{
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex);
		UIContextMenuItemData uIContextMenuItemData = new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIMods_EnableAllMods"),
			ClickAction = OnEnableAllMods
		};
		UIContextMenuItemData uIContextMenuItemData2 = new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIMods_DisableAllMods"),
			ClickAction = OnDisableAllMods
		};
		UIContextMenuItemData uIContextMenuItemData3 = new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIMods_UninstallAllMods"),
			ClickAction = OnUninstallAllMods
		};
		UIContextMenuItemData[] items = new UIContextMenuItemData[3] { uIContextMenuItemData, uIContextMenuItemData2, uIContextMenuItemData3 };
		uIContextMenuWidget.Show(MoreOptionsButton, items);
	}

	private void OnEnableAllMods()
	{
		ToggleEnableOnAllMods(isOn: true);
	}

	private void OnDisableAllMods()
	{
		ToggleEnableOnAllMods(isOn: false);
	}

	private void ToggleEnableOnAllMods(bool isOn)
	{
		foreach (UIListItemBase currentItem in ItemList.CurrentItems)
		{
			UIModsItem uIModsItem = currentItem as UIModsItem;
			if (!uIModsItem.AssetMod.IsMainMod)
			{
				ModManager.Instance.SetIsModEnabled(uIModsItem.AssetMod.GUID, isOn);
			}
		}
	}

	private void OnUninstallAllMods()
	{
		UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_DeleteAndSub", "UIMods_DeleteAndUnsubAllModsConfirmation", OnUninstallAllModsCallback, defaultIsYes: true, null, 0uL, 0uL);
	}

	private void OnUninstallAllModsCallback()
	{
		ModManager.Instance.UnsubscribeToAllMods();
		RefreshUI();
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnShow()
	{
		RefreshUI();
	}
}
