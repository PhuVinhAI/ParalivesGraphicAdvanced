using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBuildModeItem : UIListItemBase
{
	[Header("References")]
	public Image Thumbnail;

	public Image ThumbnailBackground;

	public Color ThumbnailBackgroundColorCanAfford;

	public Color ThumbnailBackgroundColorCannotAfford;

	public TooltipOpenerSimple Tooltip;

	public TextMeshProUGUI LabelItemName;

	public GameObject PanelItemName;

	public UISwatchThumbnail SwatchThumbnail;

	public GameObject ButtonSwatch;

	public TooltipOpenerBuildModeCatalogItem TooltipOpenerBuildModeCatalogItem;

	public Image ButtonVariant;

	public Sprite ImageVariantItem;

	public Sprite ImageVariantSize;

	public CanvasGroup CanvasGroup;

	public GameObject BundleDonatedCheck;

	public GameObject FromWorkshop;

	private UIBuildModeItemTypes _type;

	private Sprite _thumbnailSprite;

	private FenceData _fence;

	private ulong _fenceGUID;

	private UIBuildModeCatalog _ui;

	private ulong _swatchGroupGUID;

	private ulong _hoveredFirstSwatch;

	private Swatch _swatch;

	private bool _hoveredStateChanged;

	private bool _clickedSwatch;

	private ulong _acceptsNewThumbnail;

	private Color[] _colorsNeededForCurrentThumbnail;

	private Color[] _previousColors;

	private ulong _moldingGUID;

	private Surface _surface;

	private byte _terrainPaintID;

	private ulong _terrainPaintGUID;

	private Vector3[] _sizeVariants;

	private bool _isVariant;

	private bool _fromInventory;

	private bool _inCommunityBundle;

	private ulong[] _surfaceTagOverride;

	private bool _shouldSyncSwatchWithOriginalVariant;

	private ulong _variantSurfaceGUID;

	private ulong[] defaultSurfaces;

	private bool _thumbnailIsNotDefaultAsset;

	public int VariantIndex { get; set; }

	public CatalogueItem ItemData { get; set; }

	public AssetLotDataItem InventoryItem { get; set; }

	public ulong ItemSkin { get; set; }

	public int Price { get; set; }

	public bool IsChoosingSwatch { get; set; }

	public bool IsHovered
	{
		get
		{
			if (!base.IsMouseHovered || _focusableGroup.IsUsingGamePad)
			{
				if (base.IsFocused)
				{
					return _focusableGroup.IsUsingGamePad;
				}
				return false;
			}
			return true;
		}
	}

	public void InitInventoryItem(AssetLotDataItem item)
	{
		_fromInventory = true;
		InventoryItem = item;
		_inCommunityBundle = false;
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		InitItem(null, itemByGUID, displayItemName: false, isVariant: false, 0, isItemVariant: false, 0uL, item.SkinGUID);
		Price = ItemManager.Instance.GetItemModifiedPrice(item.CatalogueGUID, item.SkinGUID, item.ItemStates);
	}

	public void InitCommunityBundleBundleItem(ulong itemGUID, ulong skinGUID, bool hasPriceRule, int price, ComparaisonOperator priceRule, bool wasDonated)
	{
		_inCommunityBundle = true;
		Tooltip.enabled = true;
		TooltipOpenerBuildModeCatalogItem.enabled = false;
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemGUID);
		string textToShow = TranslationManager.Get(ItemManager.Instance.GetSkinnedDisplayName(itemByGUID, skinGUID));
		if (hasPriceRule)
		{
			textToShow = TranslationManager.Get("UIBuildModeItem_CommunityBundlePriceRequirement_" + itemByGUID.DisplayName, price.ToString());
		}
		Tooltip.TextToShow = textToShow;
		BundleDonatedCheck.SetActive(wasDonated);
		InitItem(null, itemByGUID, displayItemName: false, isVariant: false, 0, isItemVariant: false, 0uL, skinGUID);
	}

	public void InitItem(UIBuildModeCatalog uiParent, CatalogueItem item, bool displayItemName, bool isVariant = false, int variantIndex = 0, bool isItemVariant = false, ulong variantSurfaceGUID = 0uL, ulong skinGUID = 0uL)
	{
		_type = UIBuildModeItemTypes.Items;
		_ui = uiParent;
		ItemData = item;
		Price = ItemData.GetPrice();
		_variantSurfaceGUID = variantSurfaceGUID;
		FromWorkshop.SetActive(item.CustomModGUID > 1 && SteamworksService.GetAssetWorkshopStatus(ModManager.Instance.GetAssetModByGUID(item.CustomModGUID)) == SteamworksService.ModWorkshopStatus.WorkshopSubscribed);
		_swatchGroupGUID = ItemData.SwatchGroup;
		ulong gUID = 0uL;
		ulong key = ItemData.GUID;
		if (_ui != null)
		{
			if (_ui.VariantIndex.ContainsKey(ItemData.GUID))
			{
				ulong item2 = _ui.VariantIndex[ItemData.GUID].variantOf;
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item2);
				_shouldSyncSwatchWithOriginalVariant = itemByGUID.SynchronizeSwatchAmongVariants;
				if (_shouldSyncSwatchWithOriginalVariant)
				{
					key = item2;
				}
			}
			if (_ui.NonDefaultSwatchesByItem.ContainsKey(key))
			{
				gUID = _ui.NonDefaultSwatchesByItem[key];
			}
		}
		Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(gUID);
		Swatch swatch = SwatchManager.SwatchSettings.GetSwatchByGUID(ItemData.DefaultSwatch);
		if (swatch == null)
		{
			swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(_swatchGroupGUID);
		}
		if (swatchByGUID != null)
		{
			_swatch = swatchByGUID;
		}
		else if (swatch != null)
		{
			_swatch = swatch;
		}
		else
		{
			_swatch = SwatchManager.Instance.BuildTemporarySwatch(_swatchGroupGUID, SwatchManager.Instance.GetNullColors());
		}
		bool flag = !ItemData.HasSwatches || (swatch != null && _swatch.GUID == swatch.GUID);
		_hoveredFirstSwatch = _swatch.GUID;
		SwatchThumbnail.ShowThumbnail(ItemData.SwatchThumbnailType, ItemData.SwatchGroup);
		SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
		PanelItemName.SetActive(displayItemName);
		if (displayItemName)
		{
			LabelItemName.text = TranslationManager.Get(ItemManager.Instance.GetSkinnedDisplayName(ItemData, skinGUID));
		}
		ButtonVariant.sprite = (isItemVariant ? ImageVariantItem : ImageVariantSize);
		_isVariant = isVariant;
		VariantIndex = variantIndex;
		_sizeVariants = ItemManager.Instance.GetSizeVariants(ItemData);
		Color[] colors = (_colorsNeededForCurrentThumbnail = ((_swatch == null) ? null : _swatch.GetColors()));
		ClearThumbnail();
		Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetItemThumbnailPath(item.GUID));
		_acceptsNewThumbnail = ((variantSurfaceGUID != 0 && isItemVariant) ? variantSurfaceGUID : item.GUID);
		ItemSkin = skinGUID;
		bool flag2 = (_sizeVariants == null || VariantIndex == 0) && flag && skinGUID == 0;
		bool writeFile = flag2 && thumbnailAtPath == null;
		if (variantSurfaceGUID != 0 && isItemVariant)
		{
			SurfaceThumbnailManager.Instance.CreateRequest(variantSurfaceGUID, OnThumbnailCreated, colors, writeFile: false, isFromVariantSurface: true);
		}
		else if (thumbnailAtPath == null || !flag2)
		{
			if (skinGUID == 0L)
			{
				ItemThumbnailManager.Instance.CreateRequest(ItemData.GUID, OnThumbnailCreated, colors, VariantIndex, writeFile);
			}
			else
			{
				ItemThumbnailManager.Instance.CreateRequest(ItemData.GUID, skinGUID, OnSkinnedThumbnailCreated, writeFile: false);
			}
		}
		else
		{
			Sprite thumbnailSprite = (Thumbnail.sprite = thumbnailAtPath);
			_thumbnailSprite = thumbnailSprite;
			_thumbnailIsNotDefaultAsset = true;
		}
		Update();
	}

	public Swatch InitFence(ulong fenceGUID, UIBuildModeCatalog uiParent, bool displayItemName)
	{
		_type = UIBuildModeItemTypes.Fences;
		_fence = Settings.Get<Fences>().GetFenceByGUID(fenceGUID);
		Price = _fence.CostPerMeter;
		Tooltip.TextToShow = _fence.DisplayName;
		PanelItemName.SetActive(displayItemName);
		if (displayItemName)
		{
			LabelItemName.text = TranslationManager.Get(_fence.TranslationKey);
		}
		FromWorkshop.SetActive(_fence.CustomModGUID > 1 && SteamworksService.GetAssetWorkshopStatus(ModManager.Instance.GetAssetModByGUID(_fence.CustomModGUID)) == SteamworksService.ModWorkshopStatus.WorkshopSubscribed);
		_fenceGUID = fenceGUID;
		_ui = uiParent;
		_swatchGroupGUID = _fence.SwatchGroup;
		ulong gUID = 0uL;
		if (_ui.NonDefaultSwatchesByItem.ContainsKey(_fence.GUID))
		{
			gUID = _ui.NonDefaultSwatchesByItem[_fence.GUID];
		}
		Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(gUID);
		bool flag = swatchByGUID == null;
		if (swatchByGUID == null)
		{
			_swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(_swatchGroupGUID);
			if (_fence.DefaultSwatch != 0L)
			{
				Swatch swatchByGUID2 = SwatchManager.SwatchSettings.GetSwatchByGUID(_fence.DefaultSwatch);
				if (swatchByGUID2 != null)
				{
					_swatch = swatchByGUID2;
				}
			}
			if (_swatch == null)
			{
				_swatch = SwatchManager.Instance.BuildTemporarySwatch(_swatchGroupGUID, SwatchManager.Instance.GetNullColors());
			}
		}
		else
		{
			_swatch = swatchByGUID;
		}
		_colorsNeededForCurrentThumbnail = _swatch.GetColors();
		_hoveredFirstSwatch = _swatch.GUID;
		SwatchThumbnail.ShowThumbnail(_fence.SwatchThumbnailType, _fence.SwatchGroup);
		SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
		ClearThumbnail();
		Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetFenceThumbnailPath(fenceGUID));
		_acceptsNewThumbnail = _fenceGUID;
		if (thumbnailAtPath == null || !flag)
		{
			FenceThumbnailManager.Instance.CreateRequest(fenceGUID, _swatch.GetColors(), OnThumbnailCreated, thumbnailAtPath == null && flag);
		}
		else
		{
			Thumbnail.sprite = thumbnailAtPath;
			_thumbnailIsNotDefaultAsset = true;
		}
		Update();
		return _swatch;
	}

	public void InitTerrainPaint(Terrain3DMeshItem terrainMesh, UIBuildModeCatalog uiParent, bool displayItemName)
	{
		_type = UIBuildModeItemTypes.TerrainPaint;
		_ui = uiParent;
		PanelItemName.SetActive(displayItemName);
		if (displayItemName)
		{
			LabelItemName.text = TranslationManager.Get(terrainMesh.TranslationKey);
		}
		_terrainPaintID = terrainMesh.UniqueByteIdentifier;
		_terrainPaintGUID = terrainMesh.GUID;
		Tooltip.TranslationKeyOfTextToShow = terrainMesh.TranslationKey;
		Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetTerrainPaintThumbnailPath(_terrainPaintID));
		if (thumbnailAtPath == null)
		{
			_thumbnailSprite = null;
		}
		else
		{
			ClearThumbnail();
			Sprite thumbnailSprite = (Thumbnail.sprite = thumbnailAtPath);
			_thumbnailSprite = thumbnailSprite;
			_thumbnailIsNotDefaultAsset = true;
		}
		Update();
	}

	public void InitMolding(ulong moldingGUID, UIBuildModeCatalog uiParent, bool displayItemName)
	{
		_type = UIBuildModeItemTypes.Moldings;
		MoldingElement moldingByGUID = Settings.Get<Moldings>().GetMoldingByGUID(moldingGUID);
		string textToShow = ((moldingGUID == 0L) ? "NONE" : moldingByGUID.DisplayName);
		Tooltip.TextToShow = textToShow;
		Price = ((moldingByGUID != null) ? ((int)moldingByGUID.PricePerMeter) : 0);
		PanelItemName.SetActive(displayItemName);
		if (displayItemName)
		{
			LabelItemName.text = TranslationManager.Get(moldingByGUID.TranslationKey);
		}
		FromWorkshop.SetActive(moldingGUID != 0 && moldingByGUID.CustomModGUID > 1 && SteamworksService.GetAssetWorkshopStatus(ModManager.Instance.GetAssetModByGUID(moldingByGUID.CustomModGUID)) == SteamworksService.ModWorkshopStatus.WorkshopSubscribed);
		_moldingGUID = moldingGUID;
		_ui = uiParent;
		if (moldingByGUID != null)
		{
			_swatchGroupGUID = moldingByGUID.SwatchGroup;
			_swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(_swatchGroupGUID);
			if (moldingByGUID.DefaultSwatch != 0L)
			{
				Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(moldingByGUID.DefaultSwatch);
				if (swatchByGUID != null)
				{
					_swatch = swatchByGUID;
				}
			}
			if (_swatch == null)
			{
				_swatch = SwatchManager.Instance.BuildTemporarySwatch(_swatchGroupGUID, SwatchManager.Instance.GetNullColors());
			}
			_colorsNeededForCurrentThumbnail = _swatch.GetColors();
			_hoveredFirstSwatch = _swatch.GUID;
			SwatchThumbnail.ShowThumbnail(SwatchThumbnailType.OneColor, moldingByGUID.SwatchGroup);
			SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
		}
		Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetMoldingThumbnailPath(moldingGUID));
		if (thumbnailAtPath != null)
		{
			ClearThumbnail();
			Sprite thumbnailSprite = (Thumbnail.sprite = thumbnailAtPath);
			_thumbnailSprite = thumbnailSprite;
			_thumbnailIsNotDefaultAsset = true;
		}
		Update();
	}

	public void InitSurface(Surface surface, UIBuildModeCatalog ui, ulong groupGUID, bool displayItemName, ulong[] tagOverride)
	{
		PanelItemName.SetActive(displayItemName);
		if (displayItemName)
		{
			LabelItemName.text = surface.DisplayName;
		}
		FromWorkshop.SetActive(surface.CustomModGUID > 1 && SteamworksService.GetAssetWorkshopStatus(ModManager.Instance.GetAssetModByGUID(surface.CustomModGUID)) == SteamworksService.ModWorkshopStatus.WorkshopSubscribed);
		_type = UIBuildModeItemTypes.Surfaces;
		_swatchGroupGUID = groupGUID;
		_surface = surface;
		_surfaceTagOverride = tagOverride;
		_ui = ui;
		ulong gUID = 0uL;
		if (_ui.NonDefaultSwatchesByItem.ContainsKey(_surface.GUID))
		{
			gUID = _ui.NonDefaultSwatchesByItem[_surface.GUID];
		}
		Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(gUID);
		bool flag = swatchByGUID == null;
		if (swatchByGUID == null)
		{
			_swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(groupGUID);
			if (_surface.DefaultSwatch != 0L)
			{
				Swatch swatchByGUID2 = SwatchManager.SwatchSettings.GetSwatchByGUID(_surface.DefaultSwatch);
				if (swatchByGUID2 != null)
				{
					_swatch = swatchByGUID2;
				}
			}
			if (_swatch == null)
			{
				_swatch = SwatchManager.Instance.BuildTemporarySwatch(_swatchGroupGUID, SwatchManager.Instance.GetNullColors());
			}
		}
		else
		{
			_swatch = swatchByGUID;
		}
		_colorsNeededForCurrentThumbnail = _swatch.GetColors();
		_hoveredFirstSwatch = _swatch.GUID;
		SwatchThumbnail.ShowThumbnail(surface.SwatchThumbnailType, surface.DefaultSwatchGroup);
		SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
		ClearThumbnail();
		Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSurfaceThumbnailPath(surface.GUID));
		_acceptsNewThumbnail = surface.GUID;
		bool writeFile = flag && thumbnailAtPath == null;
		if (thumbnailAtPath == null || !flag)
		{
			SurfaceThumbnailManager.Instance.CreateRequest(surface.GUID, OnThumbnailCreated, _swatch.GetColors(), writeFile);
		}
		else
		{
			Thumbnail.sprite = thumbnailAtPath;
			_thumbnailIsNotDefaultAsset = true;
		}
		Tooltip.TextToShow = surface.DisplayName;
		ButtonSwatch.SetActive(value: false);
		Update();
	}

	private void Update()
	{
		if (IsHovered != _hoveredStateChanged)
		{
			UpdateHover(IsHovered);
			_hoveredStateChanged = IsHovered;
		}
		bool flag = ItemData != null && ((ItemData.ItemVariants != null && ItemData.ItemVariants.Length != 0) || (_ui != null && _ui.VariantIndex.ContainsKey(ItemData.GUID))) && !_fromInventory;
		ButtonVariant.gameObject.SetActive(!_inCommunityBundle && !_fromInventory && ItemData != null && IsHovered && !_isVariant && (flag || _sizeVariants != null));
		if (_inCommunityBundle)
		{
			return;
		}
		Tooltip.enabled = false;
		if (TooltipOpenerBuildModeCatalogItem.IsHovered)
		{
			TooltipOpenerBuildModeCatalogItem.ResetData();
			if (_type == UIBuildModeItemTypes.Items)
			{
				TooltipOpenerBuildModeCatalogItem.Item = ItemData;
				TooltipOpenerBuildModeCatalogItem.ItemSkinGUID = (_fromInventory ? InventoryItem.SkinGUID : 0);
				TooltipOpenerBuildModeCatalogItem.ItemPrice = Price;
			}
			if (_type == UIBuildModeItemTypes.Surfaces)
			{
				TooltipOpenerBuildModeCatalogItem.Surface = _surface;
			}
			if (_type == UIBuildModeItemTypes.Fences)
			{
				TooltipOpenerBuildModeCatalogItem.Fence = _fence;
			}
			if (_type == UIBuildModeItemTypes.Moldings)
			{
				TooltipOpenerBuildModeCatalogItem.Molding = Settings.Get<Moldings>().GetMoldingByGUID(_moldingGUID);
			}
			if (_type == UIBuildModeItemTypes.TerrainPaint)
			{
				TooltipOpenerBuildModeCatalogItem.TerrainMeshItem = Settings.Get<Setting.Terrain>().GetTerrain3DMeshByGUID(_terrainPaintID);
			}
			TooltipOpenerBuildModeCatalogItem.ColorsForThumbnail = _colorsNeededForCurrentThumbnail;
			if (_isVariant)
			{
				TooltipOpenerBuildModeCatalogItem.ContentRectToPlaceTooltipFrom = base.transform.GetComponent<RectTransform>();
			}
		}
		if (!_fromInventory)
		{
			ThumbnailBackground.color = (MoneyManager.Instance.CanPurchase(Price) ? ThumbnailBackgroundColorCanAfford : ThumbnailBackgroundColorCannotAfford);
		}
	}

	protected override void OnListItemClicked()
	{
		if ((_type == UIBuildModeItemTypes.Items || _type == UIBuildModeItemTypes.Moldings || _type == UIBuildModeItemTypes.Surfaces || _type == UIBuildModeItemTypes.Fences) && IsChoosingSwatch)
		{
			IsChoosingSwatch = false;
		}
		else
		{
			if (_inCommunityBundle)
			{
				return;
			}
			base.OnListItemClicked();
			if (_fromInventory)
			{
				ClickedFromInventory();
				return;
			}
			UI.GetOrNull<UISwatchSelection>(_ui.PlayerOwnerIndex)?.Hide();
			bool flag = _type == UIBuildModeItemTypes.Items && _ui.PlayerOwner.Player.ItemInPlacement != null && UI.Get<UISwatchSelection>(0).IsVisible;
			_ui.IsCurrentItemInPlacementFromUIOrDuplicate = true;
			if (_ui.IsItemInPlacementToCancel || flag)
			{
				_ui.HasClickedSecondItem = true;
			}
			if (_type == UIBuildModeItemTypes.Items)
			{
				bool flag2 = false;
				if (_isVariant && _ui.VariantIndex.ContainsKey(ItemData.GUID))
				{
					CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(_ui.VariantIndex[ItemData.GUID].variantOf);
					flag2 = itemByGUID.IgnoreRememberIndexForCategory;
					if (flag2)
					{
						if (_ui.SavedVariantsIndexByIgnoredItemGUID.ContainsKey(itemByGUID.GUID))
						{
							if (_ui.SavedVariantsIndexByIgnoredItemGUID[itemByGUID.GUID] != VariantIndex)
							{
								_ui.SavedVariantsIndexByIgnoredItemGUID[itemByGUID.GUID] = VariantIndex;
								_ui.PlayerOwner.Player.BuildModeCatalogueListDirty = true;
							}
						}
						else
						{
							_ui.SavedVariantsIndexByIgnoredItemGUID.Add(itemByGUID.GUID, VariantIndex);
							_ui.PlayerOwner.Player.BuildModeCatalogueListDirty = true;
						}
					}
				}
				UlongAndGuid[] array = Settings.Get<Items>().GetItemByGUID(ItemData.GUID).Tag;
				if (array != null)
				{
					UlongAndGuid[] array2 = array;
					foreach (UlongAndGuid ulongAndGuid in array2)
					{
						_ui.ChangePlayerState(ulongAndGuid, fromItem: true);
						_ui.UpdateModes(ulongAndGuid);
						if (!_isVariant || flag2)
						{
							continue;
						}
						BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(ulongAndGuid);
						if (!tagByGUID.RememberVariantsIndexForThisTag && (tagByGUID.SizeVariants == null || tagByGUID.SizeVariants.Length == 0 || !tagByGUID.RememberVariantsIndexForThisTag))
						{
							continue;
						}
						if (_ui.SavedVariantsIndexByTagGUID.ContainsKey(ulongAndGuid))
						{
							if (_ui.SavedVariantsIndexByTagGUID[ulongAndGuid] != VariantIndex)
							{
								_ui.SavedVariantsIndexByTagGUID[ulongAndGuid] = VariantIndex;
								_ui.PlayerOwner.Player.BuildModeCatalogueListDirty = true;
							}
						}
						else
						{
							_ui.SavedVariantsIndexByTagGUID.Add(ulongAndGuid, VariantIndex);
							_ui.PlayerOwner.Player.BuildModeCatalogueListDirty = true;
						}
					}
				}
				if (Input.GetKey(KeyCode.LeftControl))
				{
					_acceptsNewThumbnail = ItemData.GUID;
					Color[] colors = (_colorsNeededForCurrentThumbnail = ((_swatch == null) ? null : _swatch.GetColors()));
					ItemThumbnailManager.Instance.CreateRequest(ItemData.GUID, OnThumbnailCreated, colors, VariantIndex);
					return;
				}
				if (!MoneyManager.Instance.CanPurchase(ItemData.GetPrice()))
				{
					UI.Get<UIFloatingText>(_ui.PlayerOwnerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("InteractionUsabilityRuleTooltip_NotEnoughMoney"));
					return;
				}
				SystemManager.Instance.RegisterMessage(new MessageCreateItemForPlacement
				{
					CatalogueItemGUID = ItemData.GUID,
					NeedToConsumeMouseUp = false,
					PlayerIndex = _ui.PlayerOwnerIndex,
					SizeVariantIndex = VariantIndex,
					SwatchGUID = ((_swatch == null) ? 0 : _swatch.GUID)
				});
			}
			else if (_type == UIBuildModeItemTypes.Fences)
			{
				ulong buildModeCatalogTag = Settings.Get<Fences>().GetFenceByGUID(_fenceGUID).BuildModeCatalogTag;
				_ui.ChangePlayerState(buildModeCatalogTag, fromItem: true);
				_ui.UpdateModes(buildModeCatalogTag);
				if (Input.GetKey(KeyCode.LeftControl))
				{
					_acceptsNewThumbnail = _fenceGUID;
					Color[] colors2 = (_colorsNeededForCurrentThumbnail = ((_swatch == null) ? null : _swatch.GetColors()));
					FenceThumbnailManager.Instance.CreateRequest(_fenceGUID, colors2, OnThumbnailCreated);
				}
				else
				{
					_ui.ItemList.UIList.DeselectAllItems();
					_ui.SelectFence(_fenceGUID, _swatch);
					base.IsOn = true;
				}
			}
			else if (_type == UIBuildModeItemTypes.Moldings)
			{
				if (Input.GetKey(KeyCode.LeftControl))
				{
					_acceptsNewThumbnail = _moldingGUID;
					_colorsNeededForCurrentThumbnail = null;
					GenericThumbnailManager.Instance.CreateMoldingRequest(_moldingGUID, OnThumbnailCreated);
					return;
				}
				MoldingElement moldingByGUID = Settings.Get<Moldings>().GetMoldingByGUID(_moldingGUID);
				if (moldingByGUID != null)
				{
					UlongAndGuid[] tags = moldingByGUID.Tags;
					if (tags != null)
					{
						UlongAndGuid[] array2 = tags;
						foreach (UlongAndGuid ulongAndGuid2 in array2)
						{
							_ui.ChangePlayerState(ulongAndGuid2, fromItem: true);
							_ui.UpdateModes(ulongAndGuid2);
						}
					}
				}
				_ui.PlayerOwner.Player.State = GameStates.Molding;
				_ui.PlayerOwner.Player.SelectedMolding = _moldingGUID;
				if (_moldingGUID != 0L)
				{
					_ui.PlayerOwner.Player.SelectedColors = _swatch.GetColors();
				}
				_ui.ItemList.UIList.DeselectAllItems();
				base.IsOn = true;
			}
			else if (_type == UIBuildModeItemTypes.Surfaces)
			{
				ulong[] array3 = Settings.Get<Surfaces>().GetSurfaceByGUID(_surface.GUID).BuildModeTags.ToUlongArray();
				if (_surfaceTagOverride != null)
				{
					array3 = _surfaceTagOverride;
				}
				if (array3 != null)
				{
					ulong[] array4 = array3;
					foreach (ulong tagGUID in array4)
					{
						_ui.ChangePlayerState(tagGUID, fromItem: true);
						_ui.UpdateModes(tagGUID);
					}
				}
				if (Input.GetKey(KeyCode.LeftControl))
				{
					_acceptsNewThumbnail = _surface.GUID;
					Color[] colors3 = (_colorsNeededForCurrentThumbnail = ((_swatch == null) ? null : _swatch.GetColors()));
					SurfaceThumbnailManager.Instance.CreateRequest(_surface.GUID, OnThumbnailCreated, colors3);
				}
				else
				{
					_ui.ItemList.UIList.DeselectAllItems();
					base.IsOn = true;
					_ui.SelectSurface(_surface.GUID, _swatch);
				}
			}
			else if (_type == UIBuildModeItemTypes.TerrainPaint)
			{
				if (Input.GetKey(KeyCode.LeftControl))
				{
					_acceptsNewThumbnail = _terrainPaintID;
					_colorsNeededForCurrentThumbnail = null;
					GenericThumbnailManager.Instance.CreateTerrainRequest(_terrainPaintID, OnThumbnailCreated);
				}
				else
				{
					_ui.ItemList.UIList.DeselectAllItems();
					base.IsOn = true;
					_ui.PlayerOwner.Player.State = GameStates.Terrain;
					_ui.PlayerOwner.Player.CurrentTerrainTool = TerrainTools.Terrain3DMesh;
					_ui.PlayerOwner.Player.SelectedTerrain3dMeshGUID = _terrainPaintID;
				}
			}
		}
	}

	public override void OnDeactivateForPool()
	{
		_acceptsNewThumbnail = 0uL;
		base.OnDeactivateForPool();
		ItemData = null;
		_fenceGUID = 0uL;
		_swatchGroupGUID = 0uL;
		_hoveredFirstSwatch = 0uL;
		_swatch = null;
		_acceptsNewThumbnail = 0uL;
		_moldingGUID = 0uL;
		_surface = null;
		_inCommunityBundle = false;
		ClearThumbnail();
		Thumbnail.sprite = null;
		_thumbnailSprite = null;
	}

	public void OnThumbnailCreated(ulong guid, Texture2D texture, Color[] colors)
	{
		if (guid == _acceptsNewThumbnail && (colors == null || _colorsNeededForCurrentThumbnail == null || SwatchManager.Instance.CompareColors(colors, _colorsNeededForCurrentThumbnail)))
		{
			ClearThumbnail();
			_thumbnailSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
			Thumbnail.sprite = _thumbnailSprite;
			_thumbnailIsNotDefaultAsset = true;
		}
	}

	public void OnSkinnedThumbnailCreated(ulong guid, Texture2D texture, ulong skinGUID)
	{
		if (guid == _acceptsNewThumbnail && ItemSkin == skinGUID)
		{
			ClearThumbnail();
			_thumbnailSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
			Thumbnail.sprite = _thumbnailSprite;
			_thumbnailIsNotDefaultAsset = true;
		}
	}

	public void OnSwatchClicked()
	{
		IsChoosingSwatch = true;
		_ui.HasClickedSwatchButton = true;
		UISwatchSelection uISwatchSelection = UI.Get<UISwatchSelection>(_ui.PlayerOwner.Player.PlayerIndex);
		uISwatchSelection.UIBuildModeItem = this;
		_previousColors = _swatch.GetColors();
		if (_type == UIBuildModeItemTypes.Fences)
		{
			uISwatchSelection.Show(_swatchGroupGUID, _swatch.GUID, _fence.SwatchColorZoneCount, _fence.SwatchThumbnailType, _swatch.GetColors(), null, _fence.DefaultSwatch, null, base.transform.GetComponent<RectTransform>(), SwatchSelectedCallback, OnCancelSwatch, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: true, allowEdit: true, ChangeSwatchGroup, _fence.DisplayName, _fence.ColorZoneNames.ToUlongArray(), ChangeColorZoneName, ChangeSwatchThumbnailType);
		}
		if (_type == UIBuildModeItemTypes.Surfaces)
		{
			uISwatchSelection.Show(_swatchGroupGUID, _swatch.GUID, _surface.SwatchColorZoneCount, _surface.SwatchThumbnailType, _swatch.GetColors(), null, _surface.DefaultSwatch, null, base.transform.GetComponent<RectTransform>(), SwatchSelectedCallback, OnCancelSwatch, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: true, allowEdit: true, ChangeSwatchGroup, _surface.DisplayName, _surface.ColorZoneNames.ToUlongArray(), ChangeColorZoneName, ChangeSwatchThumbnailType);
		}
		if (_type == UIBuildModeItemTypes.Items)
		{
			uISwatchSelection.Show(_swatchGroupGUID, _swatch.GUID, ItemData.SwatchColorZoneCount, ItemData.SwatchThumbnailType, _swatch.GetColors(), null, ItemData.DefaultSwatch, null, base.transform.GetComponent<RectTransform>(), SwatchSelectedCallback, OnCancelSwatch, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: true, allowEdit: true, ChangeSwatchGroup, ItemData.DisplayName, ItemData.ColorZoneNames.ToUlongArray(), ChangeColorZoneName, ChangeSwatchThumbnailType);
		}
		if (_type == UIBuildModeItemTypes.Moldings)
		{
			MoldingElement moldingByGUID = Settings.Get<Moldings>().GetMoldingByGUID(_moldingGUID);
			uISwatchSelection.Show(_swatchGroupGUID, _swatch.GUID, moldingByGUID.SwatchColorZoneCount, moldingByGUID.SwatchThumbnailType, _swatch.GetColors(), null, moldingByGUID.DefaultSwatch, null, base.transform.GetComponent<RectTransform>(), SwatchSelectedCallback, OnCancelSwatch, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: true, allowEdit: true, ChangeSwatchGroup, moldingByGUID.DisplayName, moldingByGUID.ColorZoneNames.ToUlongArray(), ChangeColorZoneName, ChangeSwatchThumbnailType);
		}
		uISwatchSelection.SwatchList.SetSwatchPreview(OnSwatchPreview);
		uISwatchSelection.SwatchList.OnSelectedCurrentSwatch(SelectedCurrentSwatch);
		OnClick();
	}

	private void SetSwatch(Swatch newSwatch)
	{
		_hoveredFirstSwatch = newSwatch.GUID;
		SwatchThumbnail.UpdateThumbnailColors(newSwatch.GetColors(), 0uL);
		_swatch = newSwatch;
	}

	private void SwatchSelectedCallback(Swatch newSwatch)
	{
		SetSwatch(newSwatch);
		if (_ui.PlayerOwner.Player.ItemInPlacement != null)
		{
			_ui.IsItemInPlacementToCancel = true;
		}
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		if (Input.GetKey(KeyCode.LeftAlt) && flag)
		{
			_colorsNeededForCurrentThumbnail = newSwatch.GetColors();
			switch (_type)
			{
			case UIBuildModeItemTypes.Items:
			{
				(CatalogueItem, int) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(ItemData.GUID);
				itemAndIndexByGUID.Item1.DefaultSwatch = newSwatch.GUID;
				Settings.ItemsSetterAPI.AllItems_GetArrayElement(itemAndIndexByGUID.Item2, ItemData.GUID).SetDefaultSwatch(newSwatch.GUID);
				_acceptsNewThumbnail = ItemData.GUID;
				ItemThumbnailManager.Instance.CreateRequest(ItemData.GUID, OnThumbnailCreated, newSwatch.GetColors(), VariantIndex);
				break;
			}
			case UIBuildModeItemTypes.Fences:
			{
				(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(_fence.GUID);
				fenceAndIndexByGUID.Item1.DefaultSwatch = newSwatch.GUID;
				Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, _fence.GUID).SetDefaultSwatch(newSwatch.GUID);
				_acceptsNewThumbnail = _fenceGUID;
				FenceThumbnailManager.Instance.CreateRequest(_fenceGUID, newSwatch.GetColors(), OnThumbnailCreated);
				break;
			}
			case UIBuildModeItemTypes.Moldings:
			{
				(MoldingElement, int) moldingAndIndexByGUID = Settings.Get<Moldings>().GetMoldingAndIndexByGUID(_moldingGUID);
				moldingAndIndexByGUID.Item1.DefaultSwatch = newSwatch.GUID;
				Settings.MoldingsSetterAPI.AllMoldings_GetArrayElement(moldingAndIndexByGUID.Item2, _moldingGUID).SetDefaultSwatch(newSwatch.GUID);
				break;
			}
			case UIBuildModeItemTypes.Surfaces:
			{
				(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(_surface.GUID);
				surfaceAndIndexByGUID.Item1.DefaultSwatch = newSwatch.GUID;
				Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, _surface.GUID).SetDefaultSwatch(newSwatch.GUID);
				_acceptsNewThumbnail = _surface.GUID;
				SurfaceThumbnailManager.Instance.CreateRequest(_surface.GUID, OnThumbnailCreated, newSwatch.GetColors(), writeFile: false);
				break;
			}
			}
			return;
		}
		if (_type == UIBuildModeItemTypes.Items || _type == UIBuildModeItemTypes.Moldings || _type == UIBuildModeItemTypes.Surfaces || _type == UIBuildModeItemTypes.Fences)
		{
			if (!UI.Get<UIStyleCreation>(_ui.PlayerOwnerIndex).IsVisible)
			{
				IsChoosingSwatch = false;
				_ui.HasClickedSwatchButton = false;
				OnListItemClicked();
			}
		}
		else
		{
			OnClick();
		}
		switch (_type)
		{
		case UIBuildModeItemTypes.Items:
		{
			ulong key = ((_ui.VariantIndex.ContainsKey(ItemData.GUID) && _shouldSyncSwatchWithOriginalVariant) ? _ui.VariantIndex[ItemData.GUID].variantOf : ItemData.GUID);
			if (_ui.NonDefaultSwatchesByItem.ContainsKey(key))
			{
				_ui.NonDefaultSwatchesByItem[key] = newSwatch.GUID;
			}
			else
			{
				_ui.NonDefaultSwatchesByItem.Add(key, newSwatch.GUID);
			}
			ulong num = 0uL;
			UlongAndGuid[] array = ItemData.Tag;
			foreach (UlongAndGuid ulongAndGuid in array)
			{
				BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(ulongAndGuid);
				if (tagByGUID != null && tagByGUID.RememberSwatchIndexForThisTag)
				{
					num = ulongAndGuid;
				}
			}
			if (num != 0L)
			{
				int indexOfSwatchInSwatchGroup = SwatchManager.Instance.GetIndexOfSwatchInSwatchGroup(ItemData.SwatchGroup, newSwatch.GUID);
				_ui.RefreshNonDefaultSwatchesOfSimilarItemsInCategory(num, VariantIndex, indexOfSwatchInSwatchGroup);
			}
			break;
		}
		case UIBuildModeItemTypes.Fences:
		{
			ulong gUID2 = _fence.GUID;
			if (_ui.NonDefaultSwatchesByItem.ContainsKey(gUID2))
			{
				_ui.NonDefaultSwatchesByItem[gUID2] = newSwatch.GUID;
			}
			else
			{
				_ui.NonDefaultSwatchesByItem.Add(gUID2, newSwatch.GUID);
			}
			break;
		}
		case UIBuildModeItemTypes.Surfaces:
		{
			ulong gUID = _surface.GUID;
			if (_ui.NonDefaultSwatchesByItem.ContainsKey(gUID))
			{
				_ui.NonDefaultSwatchesByItem[gUID] = newSwatch.GUID;
			}
			else
			{
				_ui.NonDefaultSwatchesByItem.Add(gUID, newSwatch.GUID);
			}
			break;
		}
		}
		if (_isVariant)
		{
			_clickedSwatch = true;
			_ui.PlayerOwner.Player.BuildModeCatalogueListDirty = true;
		}
	}

	public void SelectedCurrentSwatch(Swatch swatch)
	{
		_swatch = swatch;
		if (_type == UIBuildModeItemTypes.Surfaces)
		{
			_ui.SelectSurface(_surface.GUID, swatch);
		}
		UpdateThumbnail(swatch);
	}

	public void ConfirmNewSwatch(Swatch swatch)
	{
		SetSwatch(swatch);
		OnClick();
		IsChoosingSwatch = false;
		_ui.HasClickedSwatchButton = false;
		OnListItemClicked();
		UpdateThumbnail(swatch);
	}

	public void OnCancelSwatch(Swatch swatch)
	{
		if (SwatchManager.SwatchSettings.GetSwatchByGUID(swatch.GUID) == null)
		{
			swatch.SwatchColors = _previousColors.ToSwatchColors();
		}
		Color[] colors = swatch.GetColors();
		UpdateThumbnail(swatch);
		SwatchThumbnail.UpdateThumbnailColors(colors, 0uL);
	}

	public void UpdateHover(bool isHovering)
	{
		if (_type == UIBuildModeItemTypes.Fences)
		{
			ButtonSwatch.SetActive(isHovering);
			if (ButtonSwatch.activeInHierarchy)
			{
				SwatchThumbnail.ShowThumbnail(_fence.SwatchThumbnailType, _swatchGroupGUID);
				SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
			}
		}
		if (_type == UIBuildModeItemTypes.Surfaces)
		{
			ButtonSwatch.SetActive(isHovering);
			if (ButtonSwatch.activeInHierarchy)
			{
				SwatchThumbnail.ShowThumbnail(_surface.SwatchThumbnailType, _swatchGroupGUID);
				SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
			}
		}
		if (_type == UIBuildModeItemTypes.Items)
		{
			ButtonSwatch.SetActive(isHovering && ItemData.HasSwatches && !_fromInventory && !_inCommunityBundle);
			if (ButtonSwatch.activeInHierarchy)
			{
				SwatchThumbnail.ShowThumbnail(ItemData.SwatchThumbnailType, _swatchGroupGUID);
				SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
			}
		}
		if (_type == UIBuildModeItemTypes.Moldings)
		{
			ButtonSwatch.SetActive(isHovering && _moldingGUID != 0);
			if (ButtonSwatch.activeInHierarchy)
			{
				SwatchThumbnail.ShowThumbnail(SwatchThumbnailType.OneColor, _swatchGroupGUID);
				SwatchThumbnail.UpdateThumbnailColors(_swatch.GetColors(), 0uL);
			}
		}
	}

	public void OnSwatchPreview(Swatch previewSwatch, bool fromHover, bool fromDisable)
	{
		if (_type == UIBuildModeItemTypes.Moldings)
		{
			return;
		}
		Swatch swatch = null;
		swatch = ((previewSwatch != null) ? previewSwatch : SwatchManager.SwatchSettings.GetSwatchByGUID(_hoveredFirstSwatch));
		ulong num = swatch?.GUID ?? 0;
		Color[] array = (_colorsNeededForCurrentThumbnail = ((swatch != null) ? swatch.GetColors() : ((_swatch == null) ? SwatchManager.Instance.GetNullColors() : _swatch.GetColors())));
		bool flag = true;
		Sprite sprite = null;
		if (_type == UIBuildModeItemTypes.Fences)
		{
			ClearThumbnail();
			sprite = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetFenceThumbnailPath(_fenceGUID));
			flag = sprite != null && _fence.DefaultSwatch == num;
			_thumbnailIsNotDefaultAsset = true;
		}
		if (_type == UIBuildModeItemTypes.Surfaces)
		{
			ClearThumbnail();
			sprite = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSurfaceThumbnailPath(_surface.GUID));
			flag = sprite != null && _surface.DefaultSwatch == num;
			_thumbnailIsNotDefaultAsset = true;
		}
		if (_type == UIBuildModeItemTypes.Items)
		{
			ClearThumbnail();
			sprite = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetItemThumbnailPath(ItemData.GUID));
			_thumbnailIsNotDefaultAsset = true;
			ulong num2 = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(ItemData.SwatchGroup)?.GUID ?? 0;
			if (ItemData.DefaultSwatch != 0L)
			{
				num2 = ItemData.DefaultSwatch;
			}
			flag = sprite != null && num2 == num;
		}
		if (flag && _variantSurfaceGUID == 0L)
		{
			Thumbnail.sprite = sprite;
			_thumbnailSprite = Thumbnail.sprite;
			_thumbnailIsNotDefaultAsset = true;
			return;
		}
		if (_type == UIBuildModeItemTypes.Fences)
		{
			_acceptsNewThumbnail = _fenceGUID;
			FenceThumbnailManager.Instance.CreateRequest(_fenceGUID, array, OnThumbnailCreated, writeFile: false);
		}
		if (_type == UIBuildModeItemTypes.Surfaces)
		{
			_acceptsNewThumbnail = _surface.GUID;
			SurfaceThumbnailManager.Instance.CreateRequest(_surface.GUID, OnThumbnailCreated, array, writeFile: false);
			if (!fromHover)
			{
				_ui.SelectSurface(_surface.GUID, swatch);
			}
		}
		if (_type == UIBuildModeItemTypes.Items)
		{
			_acceptsNewThumbnail = ((_variantSurfaceGUID == 0L) ? ItemData.GUID : _variantSurfaceGUID);
			_colorsNeededForCurrentThumbnail = array;
			if (_clickedSwatch)
			{
				_clickedSwatch = false;
			}
			else if (_variantSurfaceGUID == 0L)
			{
				ItemThumbnailManager.Instance.CreateRequest(ItemData.GUID, OnThumbnailCreated, array, VariantIndex, writeFile: false);
			}
			else
			{
				SurfaceThumbnailManager.Instance.CreateRequest(_variantSurfaceGUID, OnThumbnailCreated, array, writeFile: false, isFromVariantSurface: true);
			}
		}
	}

	private void ChangeSwatchGroup(ulong groupGUID)
	{
		_swatchGroupGUID = groupGUID;
		if (_fenceGUID != 0L)
		{
			(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(_fenceGUID);
			fenceAndIndexByGUID.Item1.SwatchGroup = groupGUID;
			Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, _fenceGUID).SetSwatchGroup(groupGUID);
		}
		if (_surface != null)
		{
			(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(_surface.GUID);
			surfaceAndIndexByGUID.Item1.DefaultSwatchGroup = groupGUID;
			Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, _surface.GUID).SetDefaultSwatchGroup(groupGUID);
		}
		if (ItemData != null)
		{
			(CatalogueItem, int) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(ItemData.GUID);
			itemAndIndexByGUID.Item1.SwatchGroup = groupGUID;
			Settings.ItemsSetterAPI.AllItems_GetArrayElement(itemAndIndexByGUID.Item2, ItemData.GUID).SetSwatchGroup(groupGUID);
		}
		if (_moldingGUID != 0L)
		{
			(MoldingElement, int) moldingAndIndexByGUID = Settings.Get<Moldings>().GetMoldingAndIndexByGUID(_moldingGUID);
			moldingAndIndexByGUID.Item1.SwatchGroup = groupGUID;
			Settings.MoldingsSetterAPI.AllMoldings_GetArrayElement(moldingAndIndexByGUID.Item2, _moldingGUID).SetSwatchGroup(groupGUID);
		}
	}

	private void ChangeColorZoneName(ulong newName, int index)
	{
		if (_fenceGUID != 0L)
		{
			(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(_fenceGUID);
			UlongAndGuid[] array = fenceAndIndexByGUID.Item1.ColorZoneNames;
			int num = (int)(fenceAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
			if (fenceAndIndexByGUID.Item1.ColorZoneNames == null || fenceAndIndexByGUID.Item1.ColorZoneNames.Length != num)
			{
				array = new UlongAndGuid[num];
				if (fenceAndIndexByGUID.Item1.ColorZoneNames != null)
				{
					for (int i = 0; i < fenceAndIndexByGUID.Item1.ColorZoneNames.Length; i++)
					{
						array[i] = fenceAndIndexByGUID.Item1.ColorZoneNames[i];
					}
				}
			}
			array[index] = newName;
			fenceAndIndexByGUID.Item1.ColorZoneNames = array;
			Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, _fenceGUID).ColorZoneNames_SetArraySize(num);
			Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, _fenceGUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
		}
		if (_surface != null)
		{
			(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(_surface.GUID);
			UlongAndGuid[] array2 = surfaceAndIndexByGUID.Item1.ColorZoneNames;
			int num2 = (int)(surfaceAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
			if (surfaceAndIndexByGUID.Item1.ColorZoneNames == null || surfaceAndIndexByGUID.Item1.ColorZoneNames.Length != num2)
			{
				array2 = new UlongAndGuid[num2];
				if (surfaceAndIndexByGUID.Item1.ColorZoneNames != null)
				{
					for (int j = 0; j < surfaceAndIndexByGUID.Item1.ColorZoneNames.Length; j++)
					{
						array2[j] = surfaceAndIndexByGUID.Item1.ColorZoneNames[j];
					}
				}
			}
			array2[index] = newName;
			surfaceAndIndexByGUID.Item1.ColorZoneNames = array2;
			Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, _surface.GUID).ColorZoneNames_SetArraySize(num2);
			Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, _surface.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
		}
		if (ItemData != null)
		{
			(CatalogueItem, int) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(ItemData.GUID);
			UlongAndGuid[] array3 = itemAndIndexByGUID.Item1.ColorZoneNames;
			int num3 = (int)(itemAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
			if (itemAndIndexByGUID.Item1.ColorZoneNames == null || itemAndIndexByGUID.Item1.ColorZoneNames.Length != num3)
			{
				array3 = new UlongAndGuid[num3];
				if (itemAndIndexByGUID.Item1.ColorZoneNames != null)
				{
					for (int k = 0; k < itemAndIndexByGUID.Item1.ColorZoneNames.Length; k++)
					{
						array3[k] = itemAndIndexByGUID.Item1.ColorZoneNames[k];
					}
				}
			}
			array3[index] = newName;
			itemAndIndexByGUID.Item1.ColorZoneNames = array3;
			Settings.ItemsSetterAPI.AllItems_GetArrayElement(itemAndIndexByGUID.Item2, ItemData.GUID).ColorZoneNames_SetArraySize(num3);
			Settings.ItemsSetterAPI.AllItems_GetArrayElement(itemAndIndexByGUID.Item2, ItemData.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
		}
		if (_moldingGUID == 0L)
		{
			return;
		}
		(MoldingElement, int) moldingAndIndexByGUID = Settings.Get<Moldings>().GetMoldingAndIndexByGUID(_moldingGUID);
		UlongAndGuid[] array4 = moldingAndIndexByGUID.Item1.ColorZoneNames;
		int num4 = (int)(moldingAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
		if (moldingAndIndexByGUID.Item1.ColorZoneNames == null || moldingAndIndexByGUID.Item1.ColorZoneNames.Length != num4)
		{
			array4 = new UlongAndGuid[num4];
			if (moldingAndIndexByGUID.Item1.ColorZoneNames != null)
			{
				for (int l = 0; l < moldingAndIndexByGUID.Item1.ColorZoneNames.Length; l++)
				{
					array4[l] = moldingAndIndexByGUID.Item1.ColorZoneNames[l];
				}
			}
		}
		array4[index] = newName;
		moldingAndIndexByGUID.Item1.ColorZoneNames = array4;
		Settings.MoldingsSetterAPI.AllMoldings_GetArrayElement(moldingAndIndexByGUID.Item2, _moldingGUID).ColorZoneNames_SetArraySize(num4);
		Settings.MoldingsSetterAPI.AllMoldings_GetArrayElement(moldingAndIndexByGUID.Item2, _moldingGUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
	}

	private void ChangeSwatchThumbnailType(SwatchThumbnailType thumbnailType)
	{
		if (_fenceGUID != 0L)
		{
			(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(_fenceGUID);
			fenceAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
			Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, _fenceGUID).SetSwatchThumbnailType(thumbnailType);
		}
		if (_surface != null)
		{
			(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(_surface.GUID);
			surfaceAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
			Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, _surface.GUID).SetSwatchThumbnailType(thumbnailType);
		}
		if (ItemData != null)
		{
			(CatalogueItem, int) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(ItemData.GUID);
			itemAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
			Settings.ItemsSetterAPI.AllItems_GetArrayElement(itemAndIndexByGUID.Item2, ItemData.GUID).SetSwatchThumbnailType(thumbnailType);
		}
		if (_moldingGUID != 0L)
		{
			(MoldingElement, int) moldingAndIndexByGUID = Settings.Get<Moldings>().GetMoldingAndIndexByGUID(_moldingGUID);
			moldingAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
			Settings.MoldingsSetterAPI.AllMoldings_GetArrayElement(moldingAndIndexByGUID.Item2, _moldingGUID).SetSwatchThumbnailType(thumbnailType);
		}
	}

	public void OnClickVariant()
	{
		if (_ui.IsItemInPlacementToCancel)
		{
			_ui.HasClickedSecondItem = true;
		}
		if (_sizeVariants != null)
		{
			UI.Get<UIVariantItemSelection>(_ui.PlayerOwnerIndex).ShowSizeVariants(_ui, ItemData, _sizeVariants, base.transform.GetComponent<RectTransform>());
		}
		if (_ui.VariantIndex.ContainsKey(ItemData.GUID))
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(_ui.VariantIndex[ItemData.GUID].variantOf);
			UI.Get<UIVariantItemSelection>(_ui.PlayerOwnerIndex).ShowItemVariants(_ui, itemByGUID.ItemVariants, base.transform.GetComponent<RectTransform>());
		}
	}

	private void UpdateThumbnail(Swatch swatch, bool writeFile = false)
	{
		if (swatch == null)
		{
			return;
		}
		Color[] colors = (_colorsNeededForCurrentThumbnail = swatch.GetColors());
		switch (_type)
		{
		case UIBuildModeItemTypes.Items:
			if (ItemData != null)
			{
				_acceptsNewThumbnail = ((_variantSurfaceGUID == 0L) ? ItemData.GUID : _variantSurfaceGUID);
				if (_variantSurfaceGUID == 0L)
				{
					ItemThumbnailManager.Instance.CreateRequest(ItemData.GUID, OnThumbnailCreated, colors, VariantIndex, writeFile);
				}
				else
				{
					SurfaceThumbnailManager.Instance.CreateRequest(_variantSurfaceGUID, OnThumbnailCreated, colors, writeFile, isFromVariantSurface: true);
				}
			}
			break;
		case UIBuildModeItemTypes.Fences:
			if (_fence != null)
			{
				_acceptsNewThumbnail = _fenceGUID;
				FenceThumbnailManager.Instance.CreateRequest(_fenceGUID, colors, OnThumbnailCreated, writeFile);
			}
			break;
		case UIBuildModeItemTypes.Surfaces:
			if (_surface != null)
			{
				_acceptsNewThumbnail = _surface.GUID;
				SurfaceThumbnailManager.Instance.CreateRequest(_surface.GUID, OnThumbnailCreated, colors, writeFile);
			}
			break;
		}
	}

	private void ClickedFromInventory()
	{
		if (base.Interactable)
		{
			UIInventory uIInventory = UI.Get<UIInventory>(0);
			if (uIInventory.GiftingCallback != null)
			{
				InventoryManager.Instance.RemoveFromInventory(InventoryItem);
				uIInventory.GiftingCallback(InventoryItem.CatalogueGUID);
				uIInventory.Hide();
			}
		}
	}

	public void ClearThumbnail()
	{
		if (!_thumbnailIsNotDefaultAsset)
		{
			return;
		}
		if (_thumbnailSprite != null)
		{
			if (_thumbnailSprite.texture != null)
			{
				Object.Destroy(_thumbnailSprite.texture);
			}
			Object.Destroy(_thumbnailSprite);
		}
		if (Thumbnail.sprite != null)
		{
			if (Thumbnail.sprite.texture != null)
			{
				Object.Destroy(Thumbnail.sprite.texture);
			}
			Object.Destroy(Thumbnail.sprite);
		}
	}

	public override void OnF12SearchReferences()
	{
		if (_type == UIBuildModeItemTypes.Surfaces)
		{
			SettingSearchManager.Instance.CreateRequest(_surface.GUID, "Surfaces");
			return;
		}
		if (_type == UIBuildModeItemTypes.Items)
		{
			SettingSearchManager.Instance.CreateDirectRequest(ItemData.GUID, base.OnF12SearchCompleted);
		}
		if (_type == UIBuildModeItemTypes.Fences)
		{
			SettingSearchManager.Instance.CreateDirectRequest(_fenceGUID, base.OnF12SearchCompleted);
		}
		if (_type == UIBuildModeItemTypes.Moldings)
		{
			SettingSearchManager.Instance.CreateDirectRequest(_moldingGUID, base.OnF12SearchCompleted);
		}
		if (_type == UIBuildModeItemTypes.TerrainPaint)
		{
			SettingSearchManager.Instance.CreateDirectRequest(_terrainPaintGUID, base.OnF12SearchCompleted);
		}
	}

	public override void OnCtrlTTranslate()
	{
		if (_type == UIBuildModeItemTypes.Items)
		{
			TranslationManager.OpenEditTranslationPopup(_ui.PlayerOwnerIndex, "Item_" + ItemData.DisplayName);
		}
		if (_type == UIBuildModeItemTypes.Fences)
		{
			TranslationManager.OpenEditTranslationPopup(_ui.PlayerOwnerIndex, Settings.Get<Fences>().GetFenceByGUID(_fenceGUID).TranslationKey);
		}
		if (_type == UIBuildModeItemTypes.Moldings)
		{
			TranslationManager.OpenEditTranslationPopup(_ui.PlayerOwnerIndex, Settings.Get<Moldings>().GetMoldingByGUID(_moldingGUID).TranslationKey);
		}
		if (_type == UIBuildModeItemTypes.TerrainPaint)
		{
			TranslationManager.OpenEditTranslationPopup(_ui.PlayerOwnerIndex, Settings.Get<Setting.Terrain>().GetTerrain3DMeshByGUID(_terrainPaintID).TranslationKey);
		}
		if (_type == UIBuildModeItemTypes.Surfaces)
		{
			TranslationManager.OpenEditTranslationPopup(_ui.PlayerOwnerIndex, _surface.TranslationKey);
		}
	}
}
