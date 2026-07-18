using System;
using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;

public class UICharactersProfiler : UIContainer
{
	[Header("References")]
	public UIDeveloperTools UIDeveloperTools;

	public UIList UIList;

	public TextMeshProUGUI LabelCharacterCount;

	public TranslatedText LabelCharacterCountTranslatedText;

	public ParaButton ButtonHouseholdNPCDeadOrSocialServiceOrAll;

	public TextMeshProUGUI LabelHouseholdNPCDeadOrSocialServiceOrAll;

	public ParaButton ButtonLoadedUnloadedOrAll;

	public TextMeshProUGUI LabelLoadedUnloadedOrAll;

	public ParaButton ButtonVisibleInvisibleOrAll;

	public TextMeshProUGUI LabelVisibleInvisibleOrAll;

	[Header("Panel Actions")]
	public GameObject PanelActions;

	public TextMeshProUGUI LabelSelectedCount;

	public TranslatedText LabelSelectedCountTranslatedText;

	public ParaButton ButtonMoreOptions;

	public TMP_InputField SearchField;

	private string _search = "";

	private CharacterFilterNatureType _filterNatureType;

	private CharacterFilterLoadedType _filterLoadedType;

	private CharacterFilterVisibilityType _filterVisibilityType;

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		int index = 0;
		int num = 0;
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (assetCharacter.IsDummy || (!Application.isEditor && assetCharacter.DoNotLoadVisual))
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			bool isInHousehold = assetCharacter.IsInHousehold;
			if (_search != "")
			{
				bool flag = false;
				if (assetCharacter.Data.FullName.ToLower().Contains(_search))
				{
					flag = true;
				}
				else if (!isInHousehold)
				{
					TownAutonomyRule townAutonomyRuleByGUID = Settings.Get<Autonomy>().GetTownAutonomyRuleByGUID(assetCharacter.Data.CurrentTownAutonomyRule);
					if (townAutonomyRuleByGUID != null && townAutonomyRuleByGUID.DisplayName.ToLower().Contains(_search))
					{
						flag = true;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			if ((_filterNatureType == CharacterFilterNatureType.All || ((!assetCharacter.Data.IsDead || _filterNatureType == CharacterFilterNatureType.Dead) && (!isInHousehold || _filterNatureType == CharacterFilterNatureType.Household) && (isInHousehold || _filterNatureType == CharacterFilterNatureType.NPC))) && (_filterLoadedType == CharacterFilterLoadedType.LoadedAndUnloaded || ((_filterLoadedType != CharacterFilterLoadedType.Loaded || assetCharacter.IsVisualLoaded) && (_filterLoadedType != CharacterFilterLoadedType.Unloaded || !assetCharacter.IsVisualLoaded))) && (_filterVisibilityType == CharacterFilterVisibilityType.VisibleAndInvisible || ((_filterVisibilityType != CharacterFilterVisibilityType.Visible || (!(loadedCharacterVisual == null) && loadedCharacterVisual.IsVisible)) && (_filterVisibilityType != CharacterFilterVisibilityType.Invisible || !(loadedCharacterVisual != null) || !loadedCharacterVisual.IsVisible))))
			{
				UICharactersProfilerItem itemAtIndex = UIList.GetItemAtIndex<UICharactersProfilerItem>(index++);
				itemAtIndex.Init(assetCharacter);
				if (itemAtIndex.IsOn)
				{
					num++;
				}
			}
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		LabelCharacterCountTranslatedText.SetParameters(index.ToString());
		LabelHouseholdNPCDeadOrSocialServiceOrAll.text = _filterNatureType.ToString();
		LabelLoadedUnloadedOrAll.text = _filterLoadedType.ToString();
		LabelVisibleInvisibleOrAll.text = _filterVisibilityType.ToString();
		PanelActions.SetActive(num > 0);
		if (num > 0)
		{
			LabelCharacterCountTranslatedText.SetParameters(num.ToString());
		}
	}

	public void OnButtonHouseholdNPCDeadOrSocialServiceOrAll()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (CharacterFilterNatureType type in Enum.GetValues(typeof(CharacterFilterNatureType)))
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = type.ToString(),
				IsOn = (type == _filterNatureType),
				ClickAction = delegate
				{
					_filterNatureType = type;
				}
			});
		}
		UI.Get<UIContextMenuWidget>(0).Show(ButtonHouseholdNPCDeadOrSocialServiceOrAll.GetComponent<RectTransform>(), itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnButtonLoadedUnloadedOrAll()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (CharacterFilterLoadedType type in Enum.GetValues(typeof(CharacterFilterLoadedType)))
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = type.ToString(),
				IsOn = (type == _filterLoadedType),
				ClickAction = delegate
				{
					_filterLoadedType = type;
				}
			});
		}
		UI.Get<UIContextMenuWidget>(0).Show(ButtonLoadedUnloadedOrAll.GetComponent<RectTransform>(), itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnButtonVisibleInvisibleOrAll()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (CharacterFilterVisibilityType type in Enum.GetValues(typeof(CharacterFilterVisibilityType)))
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = type.ToString(),
				IsOn = (type == _filterVisibilityType),
				ClickAction = delegate
				{
					_filterVisibilityType = type;
				}
			});
		}
		UI.Get<UIContextMenuWidget>(0).Show(ButtonVisibleInvisibleOrAll.GetComponent<RectTransform>(), itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnButtonSelect()
	{
		bool flag = false;
		foreach (UICharactersProfilerItem currentItem in UIList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				if (!flag)
				{
					PlayerManager.Instance.Players[0].SelectedCharactersGUID.Clear();
					flag = true;
				}
				PlayerManager.Instance.Players[0].SelectedCharactersGUID.AddUnique(currentItem.Character.GUID);
			}
		}
	}

	public void OnButtonFind()
	{
		if (PlayerManager.Instance.Players[0].IsInIntro)
		{
			return;
		}
		foreach (UICharactersProfilerItem currentItem in UIList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				PlayerManager.Instance.Players[0].CameraCurrentCharacterFollowTarget = currentItem.Character.GUID;
				break;
			}
		}
	}

	public void OnButtonMoreOptions()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = "Switch to this household",
			ClickAction = delegate
			{
				OnButtonSwitchToSelectedCharacterHousehold();
			}
		});
		list.Add(new UIContextMenuItemData
		{
			ItemName = "Show household members",
			ClickAction = delegate
			{
				OnButtonShowHouseholdMembers();
			}
		});
		list.Add(new UIContextMenuItemData
		{
			ItemName = "Delete character",
			ClickAction = delegate
			{
				UI.Get<UIPrompt>(UIDeveloperTools.PlayerOwnerIndex).ShowYesNo("UIPrompt_Delete", "UIPrompt_DeleteParaFromExistanceWarning", OnButtonDelete, defaultIsYes: false, null, Settings.Get<Audio>().CharacterCreator.AudioDeletePara, 0uL);
			}
		});
		list.Add(new UIContextMenuItemData
		{
			ItemName = "Activate logs for this character",
			ClickAction = delegate
			{
				OnButtonPrintAutonomy();
			}
		});
		UI.Get<UIContextMenuWidget>(UIDeveloperTools.PlayerOwnerIndex).Show(ButtonMoreOptions.GetComponent<RectTransform>(), itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnSearchBarTextChange(string searchText)
	{
		_search = searchText.ToLower();
	}

	public void OnButtonDelete()
	{
		foreach (UICharactersProfilerItem currentItem in UIList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				CharacterManager.Instance.DeleteCharacter(0, currentItem.Character.GUID);
			}
		}
	}

	public void OnButtonSwitchToSelectedCharacterHousehold()
	{
		foreach (UICharactersProfilerItem currentItem in UIList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				AssetHousehold assetHousehold = HouseholdManager.Instance.GetHouseholdOfCharacter(currentItem.Character.GUID);
				if (assetHousehold == null)
				{
					assetHousehold = HouseholdManager.Instance.RefreshHousehold(currentItem.Character.GUID);
				}
				List<ulong> ownedLots = assetHousehold.Data.OwnedLots;
				if (ownedLots.Count > 0)
				{
					LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(ownedLots[0]);
					LotManager.Instance.ChangeHousehold(lotPerimeterZoneObjectByGUID);
				}
				else
				{
					SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = assetHousehold.GUID;
				}
				UIDeveloperTools.PlayerOwner.Player.SelectedCharactersGUID = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
				break;
			}
		}
	}

	public void OnButtonShowHouseholdMembers()
	{
		foreach (UICharactersProfilerItem currentItem in UIList.CurrentItems)
		{
			AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(currentItem.Character.GUID);
			if (!currentItem.IsOn)
			{
				continue;
			}
			foreach (UICharactersProfilerItem currentItem2 in UIList.CurrentItems)
			{
				AssetHousehold householdOfCharacter2 = HouseholdManager.Instance.GetHouseholdOfCharacter(currentItem2.Character.GUID);
				if (householdOfCharacter == householdOfCharacter2)
				{
					currentItem2.IsOn = true;
				}
			}
		}
	}

	public void OnButtonPrintAutonomy()
	{
		LoggerData.LogForCharacterGuid.Clear();
		foreach (UICharactersProfilerItem currentItem in UIList.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				LoggerData.LogForCharacterGuid.Add(currentItem.Character.GUID);
			}
		}
	}
}
