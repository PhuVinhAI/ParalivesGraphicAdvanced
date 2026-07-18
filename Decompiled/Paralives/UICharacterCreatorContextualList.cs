using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterCreatorContextualList : UIContainer
{
	[Header("References")]
	public UICharacterCreator UICharacterCreator;

	public UIList UIList;

	public ScrollRect ScrollRect;

	private ulong _currentCharacterGUID;

	private ulong _lastTagsHash;

	public UICharacterCreatorGlobalSwatches ActiveCharacterCreatorGlobalSwatches { get; set; }

	public UICharacterCreatorContextualListEquipments EquipmentGrid { get; set; }

	public UICharacterCreatorDecalPositions UIDecalPositions { get; set; }

	private void OnEnable()
	{
		_lastTagsHash = 0uL;
	}

	private void Update()
	{
		RefreshListContent();
	}

	public void RefreshListContent()
	{
		Player player = UICharacterCreator.PlayerOwner.Player;
		ulong currentCharacterCreatorTagsHash = player.GetCurrentCharacterCreatorTagsHash();
		if (currentCharacterCreatorTagsHash == _lastTagsHash && _currentCharacterGUID == player.GetSelectedCharacterGUID())
		{
			return;
		}
		_lastTagsHash = currentCharacterCreatorTagsHash;
		_currentCharacterGUID = UICharacterCreator.PlayerOwner.Player.GetSelectedCharacterGUID();
		if (_currentCharacterGUID == 0L)
		{
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(_currentCharacterGUID);
		if (character == null)
		{
			return;
		}
		ulong[] characterCreatorCurrentTagGUIDs = player.CharacterCreatorCurrentTagGUIDs;
		bool flag = (base.IsVisible = characterCreatorCurrentTagGUIDs.Length != 0);
		if (!base.IsVisible)
		{
			return;
		}
		CharacterCreatorTags tagSettings = Settings.Get<CharacterCreatorTags>();
		CharacterCreatorTag tagByGUID = tagSettings.GetTagByGUID(characterCreatorCurrentTagGUIDs[0]);
		_ = character.Visual;
		ulong currentCharacterModelGUID = character.Data.CurrentCharacterModelGUID;
		CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
		Settings.Get<Equipment>();
		UIList.DeactivateAndPoolAllItems();
		bool showLimbSelection = tagByGUID.ShowLimbSelection;
		UICharacterCreatorContextualListHeader uICharacterCreatorContextualListHeader = null;
		ActiveCharacterCreatorGlobalSwatches = null;
		if (flag)
		{
			ulong[] array = characterCreatorCurrentTagGUIDs;
			foreach (ulong num in array)
			{
				CharacterCreatorTag tagByGUID2 = tagSettings.GetTagByGUID(num);
				if (tagByGUID2.IsGlobal)
				{
					ulong num2 = num;
					if (tagByGUID2.GlobalColorReferenceOverride != 0L)
					{
						num2 = tagByGUID2.GlobalColorReferenceOverride;
						tagByGUID2 = tagSettings.GetTagByGUID(num2);
					}
					UICharacterCreatorContextualListHeader uICharacterCreatorContextualListHeader2 = UIList.CreateItem<UICharacterCreatorContextualListHeader>();
					uICharacterCreatorContextualListHeader2.translationText.Key = "UICharacterCreator_ColorHeader";
					uICharacterCreatorContextualListHeader2.translationText.SetParameters(FormatService.AddSpacesBetweenUpperCamelCaseWords(tagByGUID2.GetColorHeader()));
					uICharacterCreatorContextualListHeader2.Init(player.PlayerIndex, num2, CharacterCreatorRandomizerManager.RandomizerType.Color);
					uICharacterCreatorContextualListHeader2.SupportsAssymetry = showLimbSelection;
					if (showLimbSelection)
					{
						uICharacterCreatorContextualListHeader = uICharacterCreatorContextualListHeader2;
					}
					ActiveCharacterCreatorGlobalSwatches = UIList.CreateItem<UICharacterCreatorGlobalSwatches>();
					ActiveCharacterCreatorGlobalSwatches.InitGlobalSwatch(tagByGUID2, UICharacterCreator.PlayerOwnerIndex, uICharacterCreatorContextualListHeader);
					LayoutRebuilder.ForceRebuildLayoutImmediate(ActiveCharacterCreatorGlobalSwatches.RectTransform);
				}
				characterCreatorCamera.AutozoomCharacterCreatorCamera(UICharacterCreator.PlayerOwner.Player.PlayerIndex, tagByGUID2.ZoomRange, tagByGUID2.IsCloseZoom);
			}
		}
		bool showChildCategoryItems = tagByGUID.ShowChildCategoryItems;
		List<EquipmentItem> availableEquipment = EquipmentManager.Instance.GetAvailableEquipment(character, tagByGUID);
		if (showChildCategoryItems)
		{
			UICharacterCreatorContextualListHeader uICharacterCreatorContextualListHeader3 = UIList.CreateItem<UICharacterCreatorContextualListHeader>();
			uICharacterCreatorContextualListHeader3.translationText.Key = tagByGUID.TranslationKey;
			uICharacterCreatorContextualListHeader3.Init(player.PlayerIndex, tagByGUID.GUID, CharacterCreatorRandomizerManager.RandomizerType.Equipment);
			uICharacterCreatorContextualListHeader3.SupportsAssymetry = showLimbSelection;
			ulong topTag = 0uL;
			for (ulong parent = tagSettings.GetParent(tagByGUID.GUID); parent != 0L; parent = tagSettings.GetParent(parent))
			{
				if (tagSettings.CharacterCreatorMainTags.Contains(parent))
				{
					topTag = parent;
				}
			}
			Dictionary<ulong, int> orderedTags = tagSettings.GetOrderedTags(topTag, new Dictionary<ulong, int>(), 0);
			availableEquipment.Sort(delegate(EquipmentItem a, EquipmentItem b)
			{
				UlongAndGuid ulongAndGuid = a.Tags[0];
				UlongAndGuid ulongAndGuid2 = b.Tags[0];
				bool showLimbSelection2 = tagSettings.GetTagByGUID(ulongAndGuid).ShowLimbSelection;
				bool showLimbSelection3 = tagSettings.GetTagByGUID(ulongAndGuid2).ShowLimbSelection;
				if (showLimbSelection2 && !showLimbSelection3)
				{
					return 1;
				}
				if (!showLimbSelection2 && showLimbSelection3)
				{
					return -1;
				}
				int num6 = orderedTags[ulongAndGuid];
				int value = orderedTags[ulongAndGuid2];
				return num6.CompareTo(value);
			});
		}
		RectTransform rectTransform = null;
		bool flag3 = false;
		bool flag4 = false;
		UIDecalPositions = null;
		EquipmentGrid = null;
		ulong num3 = 0uL;
		for (int num4 = 0; num4 < availableEquipment.Count; num4++)
		{
			EquipmentItem equipmentItem = availableEquipment[num4];
			if (equipmentItem.IsDecal && !flag4)
			{
				flag4 = true;
				UIDecalPositions = UIList.CreateItem<UICharacterCreatorDecalPositions>();
				UIDecalPositions.transform.SetAsFirstSibling();
				UIDecalPositions.Init(player.PlayerIndex, currentCharacterModelGUID, tagByGUID.TagDecalSection);
				LayoutRebuilder.ForceRebuildLayoutImmediate(UIDecalPositions.RectTransform);
			}
			if (equipmentItem.Tags[0] != num3)
			{
				CharacterCreatorTag tagByGUID3 = tagSettings.GetTagByGUID(equipmentItem.Tags[0]);
				showLimbSelection = tagByGUID3.ShowLimbSelection;
				if (tagByGUID3.ShowLimbSelection)
				{
					EquipmentGrid = null;
					flag3 = false;
					uICharacterCreatorContextualListHeader = null;
				}
				num3 = equipmentItem.Tags[0];
				if (!flag3)
				{
					flag3 = true;
					if (!tagByGUID.ShowChildCategoryItems || showLimbSelection)
					{
						UICharacterCreatorContextualListHeader uICharacterCreatorContextualListHeader4 = UIList.CreateItem<UICharacterCreatorContextualListHeader>();
						uICharacterCreatorContextualListHeader4.Init(UICharacterCreator.PlayerOwner.Player.PlayerIndex, tagByGUID3.GUID, CharacterCreatorRandomizerManager.RandomizerType.Equipment);
						uICharacterCreatorContextualListHeader4.translationText.Key = tagByGUID3.TranslationKey;
						uICharacterCreatorContextualListHeader4.SupportsAssymetry = showLimbSelection;
						if (showLimbSelection)
						{
							uICharacterCreatorContextualListHeader = uICharacterCreatorContextualListHeader4;
							InitAsymmetryWidget(character, tagByGUID3.GUID, uICharacterCreatorContextualListHeader);
						}
					}
					EquipmentGrid = UIList.CreateItem<UICharacterCreatorContextualListEquipments>();
				}
			}
			UIEquipmentItem uIEquipmentItem = EquipmentGrid.UIList.CreateItem<UIEquipmentItem>();
			if (UIDecalPositions != null && equipmentItem.IsDecal)
			{
				uIEquipmentItem.UICharacterCreatorDecalPositions = UIDecalPositions;
			}
			bool flag5 = uIEquipmentItem.Init(equipmentItem, UICharacterCreator.PlayerOwnerIndex, uICharacterCreatorContextualListHeader, 0uL, null, ActiveCharacterCreatorGlobalSwatches, null, 0uL);
			bool isSecondaryItem = uIEquipmentItem.IsSecondaryItem;
			if (rectTransform == null && flag5 && !isSecondaryItem)
			{
				rectTransform = uIEquipmentItem.GetComponent<RectTransform>();
			}
		}
		if (EquipmentGrid != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(EquipmentGrid.RectTransform);
		}
		UICharacterCreatorContextualListPresets uICharacterCreatorContextualListPresets = null;
		bool flag6 = false;
		Preset preset = Settings.Get<Preset>();
		if (!flag)
		{
			return;
		}
		PresetItem[] presets = preset.Presets;
		foreach (PresetItem presetItem in presets)
		{
			if (presetItem.CharacterModelGUID != currentCharacterModelGUID)
			{
				continue;
			}
			if (presetItem.CharacterCreatorTag == 0L)
			{
				if (Application.isEditor)
				{
					Debug.LogError("Slider " + presetItem.DisplayName + " shown in catalogue but has no tags");
				}
			}
			else if (!flag || tagSettings.ItemHasAllRequiredTags(new ulong[1] { presetItem.CharacterCreatorTag }, characterCreatorCurrentTagGUIDs))
			{
				if (!flag6)
				{
					flag6 = true;
					UICharacterCreatorContextualListHeader uICharacterCreatorContextualListHeader5 = UIList.CreateItem<UICharacterCreatorContextualListHeader>();
					uICharacterCreatorContextualListHeader5.translationText.Key = "UICharacterCreator_PresetsHeader";
					uICharacterCreatorContextualListHeader5.translationText.SetParameters(TranslationManager.Get(tagByGUID.TranslationKey));
					uICharacterCreatorContextualListHeader5.Init(player.PlayerIndex, tagByGUID.GUID, CharacterCreatorRandomizerManager.RandomizerType.Preset);
					uICharacterCreatorContextualListHeader5.SupportsAssymetry = false;
					uICharacterCreatorContextualListPresets = UIList.CreateItem<UICharacterCreatorContextualListPresets>();
				}
				uICharacterCreatorContextualListPresets.UIList.CreateItem<UIPresetItem>().Init(presetItem, _currentCharacterGUID);
			}
		}
		if (uICharacterCreatorContextualListPresets != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(uICharacterCreatorContextualListPresets.RectTransform);
		}
		RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i]);
		}
		if (rectTransform != null)
		{
			Canvas.ForceUpdateCanvases();
			float y = ScrollRect.content.sizeDelta.y;
			float num5 = y + rectTransform.anchoredPosition.y;
			ScrollRect.verticalNormalizedPosition = num5 / y;
		}
	}

	private void InitAsymmetryWidget(AssetCharacter character, ulong currentTag, UICharacterCreatorContextualListHeader asymmetricalWidget)
	{
		Equipment equipment = Settings.Get<Equipment>();
		List<SaveDataCharacterEquipment> currentEquipment = character.GetCurrentCharacterModel().CurrentEquipment;
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>();
		List<SaveDataCharacterEquipment> list2 = new List<SaveDataCharacterEquipment>();
		foreach (SaveDataCharacterEquipment item in currentEquipment)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(item.EquipmentGUID);
			if (equipmentByGUID == null || equipmentByGUID.Tags == null)
			{
				continue;
			}
			UlongAndGuid[] tags = equipmentByGUID.Tags;
			for (int i = 0; i < tags.Length; i++)
			{
				if (tags[i] == currentTag)
				{
					if (item.Side == BodySides.Left)
					{
						list.Add(item);
					}
					else if (item.Side == BodySides.Right)
					{
						list2.Add(item);
					}
				}
			}
		}
		bool isLeft = true;
		bool isRight = true;
		if (list.Count > list2.Count)
		{
			isRight = false;
		}
		else if (list2.Count > list.Count)
		{
			isLeft = false;
		}
		else if (list.Count != 0)
		{
			foreach (SaveDataCharacterEquipment item2 in list)
			{
				bool flag = false;
				bool flag2 = false;
				foreach (SaveDataCharacterEquipment item3 in list2)
				{
					if (item3.EquipmentGUID == item2.EquipmentGUID)
					{
						flag2 = true;
						flag = EquipmentManager.Instance.IsEquipmentMismatched(item2.EquipmentGUID, character);
						if (flag)
						{
							break;
						}
					}
				}
				if (!flag2)
				{
					flag = true;
				}
				if (flag)
				{
					isRight = false;
					break;
				}
			}
		}
		asymmetricalWidget.InitAssymetry(isLeft, isRight);
	}
}
