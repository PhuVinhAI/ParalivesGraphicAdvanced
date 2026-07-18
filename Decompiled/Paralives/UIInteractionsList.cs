using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInteractionsList : UIListItemBase
{
	[Header("References")]
	public UIList UIListInteractionItems;

	public RectTransform RectTransformOfLayoutToRebuildForContentSizeFitter;

	public RectTransformPlacement RectTransformPlacement;

	public TMP_InputField InputFieldSearch;

	public GameObject LabelNoSearchResultsFound;

	public GameObject Header;

	public UIInteractionQueueSocialGroupMoreInfoPanel SocialGroupMoreInfoPanel;

	[Header("Header Item")]
	public GameObject HeaderForItem;

	public TranslatedText LabelParentInteractionUnitName;

	public TranslatedText LabelLotVisitHours;

	public Color ColorOutsideOfVisitHours;

	public GameObject PanelItemButtons;

	[Header("Header Character")]
	public GameObject HeaderForCharacter;

	public TextMeshProUGUI LabelCharacterName;

	public TranslatedText LabelCharacterLifeStage;

	public Image ImageCharacterIcon;

	public GameObject PanelCharacterButtons;

	public GameObject PanelCharacterLifeStage;

	private int _playerIndex;

	private ItemObjectRoot _itemRoot;

	private ulong[] _selectedCharactersGUID;

	private ulong _clickedCharacterGUID;

	private ulong _lotGUID;

	private int _numberOfItems;

	private int _currentNumberOfItems;

	private bool _isRoot;

	private UISwatchSelection _uiSwatchSelection;

	private ulong[] _colorZoneNames;

	private ulong[] _currentSurfaceOverrides;

	private ulong[] _defaultSurfaces;

	private string _nameForNewSwathGroup;

	public UIInteractions UIInteractions { get; set; }

	public int ListDepth { get; set; }

	public InteractionGroup InteractionGroup { get; private set; }

	public void Init(UIInteractions uiInteractions, InteractionGroup interactionGroup, int listDepth, bool isRoot, ItemObjectRoot itemRoot = null, ulong[] selectedCharacterGUID = null, ulong lotGUID = 0uL, ulong clickedCharacterGUID = 0uL)
	{
		UIInteractions = uiInteractions;
		InteractionGroup = interactionGroup;
		ListDepth = listDepth;
		_isRoot = isRoot;
		_itemRoot = itemRoot;
		_lotGUID = lotGUID;
		_selectedCharactersGUID = selectedCharacterGUID;
		_clickedCharacterGUID = clickedCharacterGUID;
		_playerIndex = uiInteractions.PlayerOwnerIndex;
		RefreshList();
	}

	private void Update()
	{
		RefreshList();
	}

	private void RefreshList()
	{
		_currentNumberOfItems = 0;
		Interactions interactionSettings = Settings.Get<Interactions>();
		InteractionManager instance = InteractionManager.Instance;
		Header.SetActive(ListDepth == 0);
		bool searchFilterOn = UIInteractions.HasSearchTerms;
		string searchTerms = (searchFilterOn ? UIInteractions.CurrentSearchTerms.ToLower() : null);
		AddInteractionItemsToList(InteractionGroup);
		if (_isRoot)
		{
			List<InteractionGroupItem> list = new List<InteractionGroupItem>();
			UlongAndGuid[] globalInteractions = interactionSettings.GlobalInteractions;
			foreach (UlongAndGuid ulongAndGuid in globalInteractions)
			{
				InteractionUnit interactionByGUID = interactionSettings.GetInteractionByGUID(ulongAndGuid);
				InteractionRequirementsCheckData checkData = InteractionManager.Instance.CreateInteractionRequirementsCheckData(_selectedCharactersGUID[0], _clickedCharacterGUID, _itemRoot?.InstanceID ?? (-1), _itemRoot?.LotPlacedOnGUID ?? 0);
				if (_itemRoot != null && instance.CanCharacterDoInteraction(interactionByGUID, checkData, CanCharacterDoInteractionState.QueuingInteraction))
				{
					list.Add(new InteractionGroupItem
					{
						Type = InteractionItemType.Interaction,
						Interaction = ulongAndGuid
					});
				}
			}
			InteractionGroup parentGroup = new InteractionGroup
			{
				ChildrenInteractionAndGroups = list.ToArray()
			};
			AddInteractionItemsToList(parentGroup);
		}
		bool active = searchFilterOn && UIListInteractionItems.CurrentItems.Count == 0;
		LabelNoSearchResultsFound.SetActive(active);
		UIListInteractionItems.DeactivateAndPoolAllItemsAtIndexAndAfter(_currentNumberOfItems);
		if (_currentNumberOfItems != _numberOfItems)
		{
			_numberOfItems = _currentNumberOfItems;
			LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransformOfLayoutToRebuildForContentSizeFitter);
		}
		void AddInteractionItemsToList(InteractionGroup interactionGroup)
		{
			if (interactionGroup != null)
			{
				InteractionGroupItem[] childrenInteractionAndGroups = interactionGroup.ChildrenInteractionAndGroups;
				foreach (InteractionGroupItem interactionGroupItem in childrenInteractionAndGroups)
				{
					if (interactionGroupItem.Type == InteractionItemType.Interaction)
					{
						InteractionUnit interactionByGUID2 = interactionSettings.GetInteractionByGUID(interactionGroupItem.Interaction);
						if (interactionByGUID2 == null || (searchFilterOn && (!interactionByGUID2.DisplayName.ToLower().Contains(searchTerms) || (interactionGroupItem.IsNestedNameDifferentThanInteractionName && !interactionGroupItem.DisplayNameOfNestedInteraction.ToLower().Contains(searchTerms)))))
						{
							continue;
						}
					}
					else if (interactionGroupItem.Type == InteractionItemType.Group)
					{
						InteractionGroup interactionGroupByGUID = interactionSettings.GetInteractionGroupByGUID(interactionGroupItem.Group);
						if (interactionGroupByGUID == null)
						{
							continue;
						}
						if (searchFilterOn)
						{
							AddInteractionItemsToList(interactionGroupByGUID);
							continue;
						}
					}
					CheckConditionsAndAddItem(interactionGroupItem, _itemRoot, _selectedCharactersGUID, _lotGUID);
				}
			}
		}
	}

	private void CheckConditionsAndAddItem(InteractionGroupItem child, ItemObjectRoot itemRoot, ulong[] charactersGUID, ulong lotGUID)
	{
		Interactions interactions = Settings.Get<Interactions>();
		bool flag = false;
		string text = "";
		ulong characterGUID = charactersGUID[0];
		ulong otherCharactersGUID = ((charactersGUID.Length > 1) ? charactersGUID[1] : 0);
		if (child.Type == InteractionItemType.Interaction)
		{
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(child.Interaction);
			if (interactionByGUID == null || !CharacterManager.Instance.AnyCharacterHasCharacterRequirement(charactersGUID, interactionByGUID.CharacterRequirement))
			{
				return;
			}
			foreach (InteractionUsabilityRule item in InteractionManager.Instance.GetFaillingInteractionUsabilityRule(interactionByGUID, itemRoot, UIInteractions.PlayerOwnerIndex, characterGUID, otherCharactersGUID, lotGUID))
			{
				if (item.DisplayRule == HowToDisplayIfNotMet.Hide)
				{
					return;
				}
				if (flag)
				{
					text += "\n";
				}
				text += TranslationManager.Get("InteractionUsabilityRuleTooltip_" + item.GreyedOutTooltip);
				flag = true;
			}
		}
		else if (child.Type == InteractionItemType.Group)
		{
			InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(child.Group);
			if (interactionGroupByGUID == null || !InteractionManager.Instance.CanShowInteractionGroupInInteractionList(interactionGroupByGUID, itemRoot, UIInteractions.PlayerOwnerIndex, characterGUID, otherCharactersGUID, lotGUID))
			{
				return;
			}
		}
		UIInteractionsListItem itemAtIndex = UIListInteractionItems.GetItemAtIndex<UIInteractionsListItem>(_currentNumberOfItems);
		if (!itemAtIndex.IsTheSame(child, itemRoot, flag))
		{
			itemAtIndex.Init(this, child, UIListInteractionItems.CurrentItems.Count == 1, itemRoot, flag, text);
		}
		_currentNumberOfItems++;
	}

	public void MoveItem()
	{
		Player player = UIInteractions.PlayerOwner.Player;
		player.ItemStartingPlacement = _itemRoot;
		player.ItemStartingPlacement.MovedItemFromUISelected = true;
		player.IsMovingItemInLivemode = true;
		UIInteractions.Hide();
	}

	public void ChangeSwatch()
	{
		ItemObjectRoot itemRoot = _itemRoot;
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemRoot.CatalogueGUID);
		Swatch swatchByColor = SwatchManager.Instance.GetSwatchByColor(itemRoot.Colors, itemRoot.DefaultSwatchGroup);
		_uiSwatchSelection = UI.Get<UISwatchSelection>(_playerIndex);
		_uiSwatchSelection.Show(swatchByColor.SwatchGroup, swatchByColor.GUID, itemByGUID.SwatchColorZoneCount, itemByGUID.SwatchThumbnailType, itemRoot.Colors, itemRoot.SurfaceOverrides, itemRoot.DefaultSwatchGUID, itemRoot.GetDefaultSurfaces(), PanelItemButtons.GetComponent<RectTransform>(), OnSwatchChanged, null, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: true, allowEdit: true, nameForNewSwathGroup: _nameForNewSwathGroup, colorZoneNames: _colorZoneNames, userChangedSwatchGroupCallback: OnSwatchGroupChanged, userChangeColorZoneName: OnColorZoneNameChange, userChangedSwatchThumbnailType: OnSwatchThumbnailTypeChanged);
		_uiSwatchSelection.SwatchList.SetSwatchPreview(OnSwatchPreview);
	}

	public void DeleteItem()
	{
		SystemManager.Instance.RegisterMessage(new MessageDeleteItem
		{
			ItemToDelete = _itemRoot,
			PlayerIndex = _playerIndex
		});
		UIInteractions.Hide();
	}

	public void AddItemToInventory()
	{
		AssetLotDataItem item = ItemManager.Instance.RootToAsset(_itemRoot);
		InventoryManager.Instance.AddToInventory(item);
		int num = UndoRedoManager.Instance.GenerateID(_playerIndex);
		SystemManager.Instance.RegisterMessage(new MessageDeleteItem
		{
			PlayerIndex = _playerIndex,
			ItemToDelete = _itemRoot,
			GiveMoney = false,
			UndoRedoActionId = num,
			PlayAudio = false
		});
		UndoRedoManager.Instance.AddAction(new AddToInventoryAction
		{
			Item = item,
			ActionID = num
		}, _playerIndex);
		Settings.Get<Audio>().BuildMode.AudioItemAddToInventory.Play();
		NotificationManager.Instance.ShowNotification(new NotificationData
		{
			NotificationGUID = Settings.Get<Items>().ItemAddedToInventoryNotification,
			CatalogueItemGUID = _itemRoot.CatalogueGUID
		});
		UIInteractions.Hide();
	}

	private void OnSwatchChanged(Swatch newSwatch)
	{
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		if (Input.GetKey(KeyCode.LeftAlt) && flag)
		{
			OnDefaultSwatchChanged(newSwatch.GUID);
			return;
		}
		SystemManager.Instance.RegisterMessage(new MessageChangeItemSwatch
		{
			Item = _itemRoot,
			PlayerIndex = _playerIndex,
			Swatch = newSwatch
		});
	}

	private void OnSwatchPreview(Swatch previewedSwatch, bool fromHover, bool fromDisable)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeItemPreview
		{
			Item = _itemRoot,
			PlayerIndex = _playerIndex,
			PreviewSwatch = previewedSwatch
		});
	}

	private void OnDefaultSwatchChanged(ulong swatchGUID)
	{
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(_itemRoot.CatalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		item.DefaultSwatch = swatchGUID;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).SetDefaultSwatch(swatchGUID);
		Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(swatchGUID);
		ItemThumbnailManager.Instance.CreateRequest(_itemRoot.CatalogueGUID, null, swatchByGUID.GetColors(), 0, true);
	}

	private void OnSwatchGroupChanged(ulong groupGUID)
	{
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(_itemRoot.CatalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		item.SwatchGroup = groupGUID;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).SetSwatchGroup(groupGUID);
	}

	private void OnSwatchThumbnailTypeChanged(SwatchThumbnailType thumbnailType)
	{
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(_itemRoot.CatalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		item.SwatchThumbnailType = thumbnailType;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).SetSwatchThumbnailType(thumbnailType);
	}

	private void OnColorZoneNameChange(ulong newName, int index)
	{
		ulong catalogueGUID = _itemRoot.CatalogueGUID;
		(CatalogueItem item, int index) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(catalogueGUID);
		CatalogueItem item = itemAndIndexByGUID.item;
		int item2 = itemAndIndexByGUID.index;
		UlongAndGuid[] array = item.ColorZoneNames;
		int num = (int)(item.SwatchColorZoneCount + 1);
		if (item.ColorZoneNames == null || item.ColorZoneNames.Length != num)
		{
			array = new UlongAndGuid[num];
			if (item.ColorZoneNames != null)
			{
				for (int i = 0; i < item.ColorZoneNames.Length; i++)
				{
					array[i] = item.ColorZoneNames[i];
				}
			}
		}
		array[index].Value = newName;
		item.ColorZoneNames = array;
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).ColorZoneNames_SetArraySize(num);
		Settings.ItemsSetterAPI.AllItems_GetArrayElement(item2, item.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
	}
}
