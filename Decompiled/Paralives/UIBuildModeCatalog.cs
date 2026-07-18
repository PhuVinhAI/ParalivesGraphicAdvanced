using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBuildModeCatalog : UIWindow
{
	[Header("References")]
	public UIGenericCategories GenericUI;

	public UIBuildModeItemList ItemList;

	public GameObject CancelItemPlacement;

	[Header("Search")]
	public GameObject SearchArea;

	public GameObject ImageSearch;

	public GameObject ButtonClearSearch;

	public TMP_InputField InputFieldSearch;

	[Header("Terrain tools")]
	public GameObject GameObjectTerrainTools;

	public Slider SliderTerrainBrushSize;

	public GameObject PanelSliderTerrainBrushIntensity;

	public Slider SliderTerrainBrushIntensity;

	[Header("Items")]
	public RectTransform ItemsTransform;

	public GridLayoutGroup ItemsLayout;

	public RectTransform MainPanel;

	public RectTransform[] BarsToSubstract;

	[Header("Modes")]
	public GameObject ModeContainer;

	public UIBuildModeCatalogModes[] Modes;

	[Header("Half wall")]
	public TMP_InputField HalfWallHeightInputField;

	public RectTransform HalfWallHeightInputTextRectTransform;

	public RectTransform HalfWallHeightInputPlaceholderRectTransform;

	[Header("UI Scale adaptation")]
	public RectTransform Level1ForNormalUI;

	public RectTransform MainPanelForNormalUI;

	public RectTransform Level1ForLoweredUI;

	public RectTransform MainPanelForLoweredUI;

	public RectTransform ActualLevel1;

	public RectTransform ActualMainPanel;

	[Header("Early Access Warning")]
	public GameObject EarlyAccessWarningPadding;

	public GameObject EarlyAccessWarningPanel;

	public TranslatedText EarlyAccessWarningLabel;

	private bool _canUpdateHalfWallHeight = true;

	private bool _lastFrameIsEditingTown;

	public ulong SnapToSurface { get; set; }

	public bool HasClickedCancel { get; set; }

	public bool IsItemInPlacementToCancel { get; set; }

	public bool HasClickedSecondItem { get; set; }

	public bool HasClickedSwatchButton { get; set; }

	public bool IsCurrentItemInPlacementFromUIOrDuplicate { get; set; }

	public Dictionary<ulong, int> SavedVariantsIndexByTagGUID { get; set; } = new Dictionary<ulong, int>();

	public Dictionary<ulong, int> SavedVariantsIndexByIgnoredItemGUID { get; set; } = new Dictionary<ulong, int>();

	public Dictionary<ulong, (ulong variantOf, int index)> VariantIndex { get; set; } = new Dictionary<ulong, (ulong, int)>();

	public Dictionary<ulong, ulong> NonDefaultSwatchesByItem { get; set; } = new Dictionary<ulong, ulong>();

	private Player Player => base.PlayerOwner.Player;

	protected override void InternalOnShow()
	{
		base.InternalOnShow();
		float uIScaleThresholdForLowerUI = Settings.Get<BuildModeCatalogTags>().UIScaleThresholdForLowerUI;
		if (Settings.Get<Accessibility>().UIScale * 0.01f >= uIScaleThresholdForLowerUI)
		{
			ActualLevel1.anchorMin = Level1ForLoweredUI.anchorMin;
			ActualLevel1.anchorMax = Level1ForLoweredUI.anchorMax;
			ActualLevel1.anchoredPosition = Level1ForLoweredUI.anchoredPosition;
			ActualLevel1.sizeDelta = Level1ForLoweredUI.sizeDelta;
			ActualMainPanel.anchorMin = MainPanelForLoweredUI.anchorMin;
			ActualMainPanel.anchorMax = MainPanelForLoweredUI.anchorMax;
			ActualMainPanel.anchoredPosition = MainPanelForLoweredUI.anchoredPosition;
			ActualMainPanel.sizeDelta = MainPanelForLoweredUI.sizeDelta;
		}
		else
		{
			ActualLevel1.anchorMin = Level1ForNormalUI.anchorMin;
			ActualLevel1.anchorMax = Level1ForNormalUI.anchorMax;
			ActualLevel1.anchoredPosition = Level1ForNormalUI.anchoredPosition;
			ActualLevel1.sizeDelta = Level1ForNormalUI.sizeDelta;
			ActualMainPanel.anchorMin = MainPanelForNormalUI.anchorMin;
			ActualMainPanel.anchorMax = MainPanelForNormalUI.anchorMax;
			ActualMainPanel.anchoredPosition = MainPanelForNormalUI.anchoredPosition;
			ActualMainPanel.sizeDelta = MainPanelForNormalUI.sizeDelta;
		}
		Update();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		UpdateSearch();
		UpdateItemContainerHeight();
		CancelItemPlacement.SetActive(Player.ItemInPlacement != null);
		if (Player.ItemInPlacement == null)
		{
			HasClickedCancel = false;
			IsCurrentItemInPlacementFromUIOrDuplicate = false;
		}
		if (_canUpdateHalfWallHeight)
		{
			HalfWallHeightInputField.SetTextWithoutNotify(base.PlayerOwner.Player.CurrentHalfWallHeight.ToString() ?? "");
		}
		IsItemInPlacementToCancel = Player.ItemInPlacement != null && IsAnyItemHovered();
		Player player = Player;
		bool flag = player.State == GameStates.Terrain;
		GameObjectTerrainTools.SetActive(flag);
		if (flag)
		{
			Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
			(float Min, float Max) brushRadiusRange = terrain.GetBrushRadiusRange(player.CurrentTerrainTool);
			float item = brushRadiusRange.Min;
			float item2 = brushRadiusRange.Max;
			player.CurrentTerrainBrushSize = Mathf.Clamp(player.CurrentTerrainBrushSize, item, item2);
			SliderTerrainBrushSize.SetValueWithoutNotify(Mathf.InverseLerp(item, item2, player.CurrentTerrainBrushSize));
			bool flag2 = player.CurrentTerrainTool == TerrainTools.Height;
			PanelSliderTerrainBrushIntensity.SetActive(flag2);
			if (flag2)
			{
				SliderTerrainBrushIntensity.SetValueWithoutNotify(Mathf.InverseLerp(terrain.MinBrushIntensity, terrain.MaxBrushIntensity, player.CurrentTerrainBrushIntensity));
			}
		}
		if (Player.BuildModeCatalogueListDirty)
		{
			UpdateUI();
			return;
		}
		if (Player.BuildModeCatalogueModesDirty)
		{
			UpdateDirtyModes();
		}
		if (_lastFrameIsEditingTown != player.IsEditingTown)
		{
			UpdateUI();
			_lastFrameIsEditingTown = player.IsEditingTown;
		}
	}

	public void OnTerrainBrushSizeSliderDragged()
	{
		var (a, b) = Settings.Get<Setting.Terrain>().GetBrushRadiusRange(Player.CurrentTerrainTool);
		Player.CurrentTerrainBrushSize = Mathf.Lerp(a, b, SliderTerrainBrushSize.value);
	}

	public void OnTerrainIntensitySliderDragged()
	{
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		Player.CurrentTerrainBrushIntensity = Mathf.Lerp(terrain.MinBrushIntensity, terrain.MaxBrushIntensity, SliderTerrainBrushIntensity.value);
	}

	private void UpdateUI()
	{
		Player.BuildModeCatalogueListDirty = false;
		UI.GetOrNull<UISwatchSelection>(base.PlayerOwnerIndex)?.Hide();
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		List<UIGenericCategoriesData> list = new List<UIGenericCategoriesData>();
		UlongAndGuid[] buildModeMainTags = buildModeCatalogTags.BuildModeMainTags;
		foreach (UlongAndGuid tagGUID in buildModeMainTags)
		{
			BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(tagGUID);
			if (tagByGUID != null)
			{
				list.Add(new UIGenericCategoriesData
				{
					Tag = tagGUID,
					DisplayName = tagByGUID.DisplayName,
					Icon = tagByGUID.Icon,
					BackgroundColor = tagByGUID.UIBackgroundColor,
					IsOn = (tagGUID == Player.BuildModeCatalogueTags[0]),
					Action = delegate
					{
						SelectTag(0, tagGUID);
					},
					PlayerOwnerIndex = base.PlayerOwnerIndex
				});
			}
		}
		GenericUI.FillList(0, list);
		list.Clear();
		ulong tagGUID2 = 0uL;
		int num = 0;
		string text = "";
		for (int num2 = 0; num2 < Player.BuildModeCatalogueTags.Length - 1; num2++)
		{
			ulong num3 = Player.BuildModeCatalogueTags[num2];
			if (num3 == 0L)
			{
				break;
			}
			BuildModeCatalogTag tagByGUID2 = buildModeCatalogTags.GetTagByGUID(num3);
			if (tagByGUID2 == null)
			{
				break;
			}
			UlongAndGuid[] childTags = tagByGUID2.ChildTags;
			if (childTags == null || childTags.Length == 0)
			{
				break;
			}
			if (tagByGUID2.HasEarlyAccessWarning)
			{
				text = "UIBannerEarlyAccessWarning_" + tagByGUID2.DisplayName;
			}
			int level = num2 + 1;
			ulong num4 = 0uL;
			buildModeMainTags = childTags;
			foreach (UlongAndGuid ulongAndGuid in buildModeMainTags)
			{
				BuildModeCatalogTag childTagData = buildModeCatalogTags.GetTagByGUID(ulongAndGuid);
				if (childTagData != null && (!childTagData.OnlyShowWhenInUnityEditorOrEditTownCheat || Application.isEditor || PlayerManager.Instance.Players[0].IsEditingTown) && (!childTagData.OnlyShowWhenInEditTownCheat || PlayerManager.Instance.Players[0].IsEditingTown))
				{
					bool flag = childTagData.GUID == Player.BuildModeCatalogueTags[level];
					list.Add(new UIGenericCategoriesData
					{
						Tag = ulongAndGuid,
						DisplayName = childTagData.DisplayName,
						Icon = childTagData.Icon,
						IsOn = flag,
						BackgroundColor = childTagData.UIBackgroundColor,
						VideoRef = childTagData.VideoRef,
						Action = delegate
						{
							SelectTag(level, childTagData.GUID);
						},
						PlayerOwnerIndex = base.PlayerOwnerIndex
					});
					if (childTagData.HasEarlyAccessWarning && flag)
					{
						text = "UIBannerEarlyAccessWarning_" + childTagData.DisplayName;
					}
					if (childTagData.AutoSelected && (!Player.BuildModeCataloguePressedBack || !childTagData.BackExitsTag))
					{
						num4 = childTagData.GUID;
					}
				}
			}
			if (Player.BuildModeCatalogueTags[level] == 0L && num4 != 0L)
			{
				SelectTag(level, num4);
			}
			GenericUI.FillList(level, list, tagByGUID2.ChildrenTagButtonsAreBigger);
			list.Clear();
			if (Player.BuildModeCatalogueTags[level] != 0L)
			{
				tagGUID2 = Player.BuildModeCatalogueTags[level];
			}
			num = level;
		}
		EarlyAccessWarningPadding.SetActive(text != "");
		EarlyAccessWarningPanel.SetActive(text != "");
		EarlyAccessWarningLabel.Key = text;
		GenericUI.CleanupChildLists(num + 1, Player.BuildModeCatalogueTags.Length);
		UpdateItemList(tagGUID2);
		ModeContainer.SetActive(value: false);
		UpdateModes(tagGUID2);
		if (!Player.BuildModeCataloguePressedBack)
		{
			ChangePlayerState(tagGUID2);
		}
		Player.BuildModeCataloguePressedBack = false;
	}

	private void UpdateDirtyModes()
	{
		Player.BuildModeCatalogueModesDirty = false;
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		ulong tagGUID = 0uL;
		for (int i = 0; i < Player.BuildModeCatalogueTags.Length - 1; i++)
		{
			ulong num = Player.BuildModeCatalogueTags[i];
			if (num == 0L)
			{
				break;
			}
			BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(num);
			if (tagByGUID == null)
			{
				break;
			}
			UlongAndGuid[] childTags = tagByGUID.ChildTags;
			if (childTags == null || childTags.Length == 0)
			{
				break;
			}
			int num2 = i + 1;
			if (Player.BuildModeCatalogueTags[num2] != 0L)
			{
				tagGUID = Player.BuildModeCatalogueTags[num2];
			}
		}
		UpdateModes(tagGUID);
	}

	public void UpdateItemContainerHeight()
	{
		float num = MainPanel.rect.size.y;
		RectTransform[] barsToSubstract = BarsToSubstract;
		foreach (RectTransform rectTransform in barsToSubstract)
		{
			if (rectTransform.gameObject.activeInHierarchy)
			{
				num -= rectTransform.sizeDelta.y;
			}
		}
		UICharacters orNull = UI.GetOrNull<UICharacters>(base.PlayerOwnerIndex);
		if (orNull != null && orNull.IsVisible)
		{
			num -= orNull.ButtonBuildMode.GetComponent<RectTransform>().sizeDelta.y;
		}
		UIBuildModeModes orNull2 = UI.GetOrNull<UIBuildModeModes>(base.PlayerOwnerIndex);
		if (orNull2 != null && orNull2.IsVisible)
		{
			num -= orNull2.HorizontalLayout.sizeDelta.y;
		}
		int num2 = Mathf.CeilToInt((float)ItemList.UIList.CurrentItems.Count / 3f);
		float a = (float)((num2 > 0) ? (ItemsLayout.padding.top + ItemsLayout.padding.bottom) : 0) + (float)num2 * ItemsLayout.cellSize.y + ((num2 > 1) ? ((float)(num2 - 1) * ItemsLayout.spacing.y) : 0f);
		if (EarlyAccessWarningPanel.activeInHierarchy)
		{
			num -= 96f;
		}
		ItemsTransform.sizeDelta = new Vector2(ItemsTransform.sizeDelta.x, Mathf.Min(a, num));
	}

	public void OnClearSearchTerms()
	{
		InputFieldSearch.text = "";
	}

	private void UpdateItemList(ulong tagGUID)
	{
		if (Player.BuildModeCatalogueListUnselect)
		{
			ItemList.SetSelectFirst(select: false);
			Player.BuildModeCatalogueListUnselect = false;
		}
		bool flag = false;
		if (tagGUID == 0L)
		{
			ItemList.ClearRequiredTags();
		}
		else
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(tagGUID);
			UIBuildModeItemTypes types = UIBuildModeItemTypes.Items;
			if (tagByGUID.SetWallHeightType == WallHeightType.Fence)
			{
				types = UIBuildModeItemTypes.Fences;
			}
			else if (tagByGUID.SetGameState == GameStates.Molding)
			{
				types = UIBuildModeItemTypes.Moldings;
			}
			else if (tagByGUID.SetGameState == GameStates.Painting)
			{
				types = UIBuildModeItemTypes.Surfaces;
			}
			else if (tagByGUID.SetTerrainTool == TerrainTools.Terrain3DMesh)
			{
				types = UIBuildModeItemTypes.TerrainPaint;
			}
			ItemList.SetRequiredTags(types, tagGUID);
			flag = true;
		}
		if (!flag && Player.BuildModeCatalogueSearchTerm.Length >= 2)
		{
			ItemList.SetSearchTerms();
		}
	}

	public void UpdateModes(ulong tagGUID)
	{
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		ModeContainer.SetActive(value: false);
		if (tagGUID == 0L)
		{
			return;
		}
		BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(tagGUID);
		if (tagByGUID == null)
		{
			return;
		}
		if (tagByGUID.Modes != BuildModeTagModes.None)
		{
			ModeContainer.SetActive(value: true);
			UIBuildModeCatalogModes[] modes = Modes;
			foreach (UIBuildModeCatalogModes uIBuildModeCatalogModes in modes)
			{
				bool flag = false;
				if (uIBuildModeCatalogModes.TagMode == BuildModeTagModes.SpecialGrid)
				{
					if (!HouseholdManager.Instance.HasCurrentHousehold)
					{
						flag = true;
					}
					else if (!HouseholdManager.Instance.HasAtLeastOneLot)
					{
						flag = true;
					}
					else if (HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 1 && LotManager.Instance.GetLotByGUID(HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots[0]).Data.SavedGridData.CellDimension == 0f)
					{
						flag = true;
					}
					else if (base.PlayerOwner.Player.CameraLookingAtLotGUID == 0L)
					{
						flag = true;
					}
					else
					{
						AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(base.PlayerOwner.Player.CameraLookingAtLotGUID);
						if (lotByGUID == null || lotByGUID.Data == null)
						{
							flag = true;
						}
						else if (lotByGUID.Data.SavedGridData.CellDimension == 0f)
						{
							flag = true;
						}
					}
				}
				uIBuildModeCatalogModes.gameObject.SetActive((tagByGUID.Modes & uIBuildModeCatalogModes.TagMode) == uIBuildModeCatalogModes.TagMode && !flag);
				uIBuildModeCatalogModes.Init(this);
			}
			return;
		}
		foreach (ulong parentTag in buildModeCatalogTags.GetParentTags(tagGUID))
		{
			UpdateModes(parentTag);
		}
	}

	public void SelectTag(int level, ulong tagGUID)
	{
		if (Player.ItemInPlacement != null)
		{
			HasClickedSecondItem = true;
		}
		SnapToSurface = 0uL;
		Player.SelectedFence = 0uL;
		Player.SelectedColors = null;
		Player.SelectedSurface = 0uL;
		Player.BuildModeCatalogueSearchTerm = "";
		ItemList.SetSearchTerms();
		if (Player.BuildModeCatalogueTags[level] == tagGUID)
		{
			Player.BuildModeCataloguePressedBack = true;
			if (level > 0)
			{
				Player.BuildModeCatalogueTags[level] = 0uL;
				ChangePlayerState(Player.BuildModeCatalogueTags[level - 1]);
			}
		}
		else
		{
			Player.BuildModeCatalogueTags[level] = tagGUID;
			ChangePlayerState(tagGUID);
		}
		if (Player.BuildModeCatalogueTags.Length > level + 1)
		{
			Player.BuildModeCatalogueTags[level + 1] = 0uL;
		}
		Player.BuildModeCatalogueListDirty = true;
	}

	public void ChangePlayerState(ulong tagGUID, bool fromItem = false)
	{
		Player player = Player;
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(tagGUID);
		if (tagByGUID == null)
		{
			return;
		}
		if (tagByGUID.ChangesState)
		{
			if (tagByGUID.SetGameState != GameStates.LiveMode)
			{
				player.State = tagByGUID.SetGameState;
			}
			if (tagByGUID.SetSegmentType != SegmentTypes.Null)
			{
				player.CurrentSegmentType = tagByGUID.SetSegmentType;
			}
			if (tagByGUID.SetWallHeightType != WallHeightType.Null)
			{
				player.CurrentWallHeightType = tagByGUID.SetWallHeightType;
			}
			if (tagByGUID.SetGameState == GameStates.Painting)
			{
				player.PaintCategory = tagByGUID.PaintCategory;
			}
			if (tagByGUID.SetGameState == GameStates.Terrain)
			{
				player.CurrentTerrainTool = tagByGUID.SetTerrainTool;
				if (tagByGUID.SetTerrainTool == TerrainTools.Height)
				{
					player.CurrentTerrainHeightTool = tagByGUID.SetTerrainHeight;
				}
			}
			if (player.ReplacingFenceMode && player.State == GameStates.PlaceSegment && (tagByGUID.Modes & BuildModeTagModes.FencePlacement) == BuildModeTagModes.FencePlacement)
			{
				player.State = GameStates.ReplaceWallWithFence;
			}
			SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex));
		}
		else
		{
			player.State = GameStates.BuildMode;
		}
		if (!fromItem)
		{
			SearchArea.SetActive(tagByGUID.ShowsSearchBox);
			if (tagByGUID.ShowsSearchBox)
			{
				InputFieldSearch.ActivateInputField();
				InputFieldSearch.Select();
			}
		}
	}

	public void SelectFence(ulong fenceGUID, Swatch swatch)
	{
		Player.SelectedFence = fenceGUID;
		Player.SelectedColors = swatch.GetColors();
	}

	public void SelectSurface(ulong guid, Swatch selectedSwatch)
	{
		Player.SelectedSurface = guid;
		Player.SelectedColors = selectedSwatch.GetColors();
	}

	private void UpdateSearch()
	{
		if (SearchArea.activeInHierarchy)
		{
			ImageSearch.SetActive(InputFieldSearch.text.Length == 0);
			ButtonClearSearch.SetActive(InputFieldSearch.text.Length > 0);
			string text = InputFieldSearch.text;
			if (text != Player.BuildModeCatalogueSearchTerm)
			{
				Player.BuildModeCatalogueSearchTerm = text;
				Player.BuildModeCatalogueListDirty = true;
			}
		}
	}

	public void SetPipetteInfoForMolding(ulong moldingGUID, Color[] colors)
	{
		Player.State = GameStates.Molding;
		Player.SelectedMolding = moldingGUID;
		Player.SelectedColors = colors;
		MoldingElement moldingByGUID = Settings.Get<Moldings>().GetMoldingByGUID(moldingGUID);
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		if (moldingByGUID.Tags == null)
		{
			return;
		}
		BuildModeCatalogTag[] tags = buildModeCatalogTags.Tags;
		foreach (BuildModeCatalogTag buildModeCatalogTag in tags)
		{
			bool flag = false;
			UlongAndGuid[] tags2 = moldingByGUID.Tags;
			for (int j = 0; j < tags2.Length; j++)
			{
				if (tags2[j] == buildModeCatalogTag.GUID)
				{
					flag = true;
				}
			}
			if (flag && buildModeCatalogTag.ChangesState && buildModeCatalogTag.SetGameState == GameStates.Molding)
			{
				ChangeCatalogueTagsFromPipettedTag(buildModeCatalogTag.GUID);
				break;
			}
		}
	}

	public void SetPipetteInfoForFences(ulong fenceGUID, Color[] colors)
	{
		Player.State = GameStates.PlaceSegment;
		Player.SelectedFence = fenceGUID;
		Player.SelectedColors = colors;
		Player.CurrentSegmentType = SegmentTypes.Wall;
		Player.CurrentWallHeightType = WallHeightType.Fence;
		Player.HasJustStartedSegmentPlacingFromPipetteMode = true;
		FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(fenceGUID);
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		if (fenceByGUID.BuildModeCatalogTag == 0L)
		{
			return;
		}
		BuildModeCatalogTag[] tags = buildModeCatalogTags.Tags;
		foreach (BuildModeCatalogTag buildModeCatalogTag in tags)
		{
			if (buildModeCatalogTag.GUID == fenceByGUID.BuildModeCatalogTag && buildModeCatalogTag.ChangesState && buildModeCatalogTag.SetGameState == GameStates.PlaceSegment && buildModeCatalogTag.SetSegmentType == SegmentTypes.Wall)
			{
				ChangeCatalogueTagsFromPipettedTag(buildModeCatalogTag.GUID);
				break;
			}
		}
	}

	public void SetPipetteInfoForPainting(ulong surfaceGUID, Color[] colors, PaintCategory paintCategory)
	{
		SnapToSurface = surfaceGUID;
		Player.SelectedSurface = surfaceGUID;
		Player.SelectedColors = colors;
		Player.State = GameStates.Painting;
		Player.PaintCategory = paintCategory;
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(surfaceGUID);
		if (surfaceByGUID.BuildModeTags == null || surfaceByGUID.BuildModeTags.Length == 0)
		{
			return;
		}
		BuildModeCatalogTag[] tags = buildModeCatalogTags.Tags;
		foreach (BuildModeCatalogTag buildModeCatalogTag in tags)
		{
			bool flag = false;
			UlongAndGuid[] buildModeTags = surfaceByGUID.BuildModeTags;
			for (int j = 0; j < buildModeTags.Length; j++)
			{
				if (buildModeTags[j] == buildModeCatalogTag.GUID)
				{
					flag = true;
				}
			}
			BuildModeCatalogTag buildModeCatalogTag2 = buildModeCatalogTag;
			if (buildModeCatalogTag2.ChangesState && buildModeCatalogTag2.SetGameState == GameStates.Painting && buildModeCatalogTag2.PaintCategory == paintCategory && flag)
			{
				ChangeCatalogueTagsFromPipettedTag(buildModeCatalogTag2.GUID);
				break;
			}
		}
	}

	public void SetPipetteInfoForItem(ulong itemGUID)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemGUID);
		if (itemByGUID.Tag != null && itemByGUID.Tag.Length != 0)
		{
			ChangeCatalogueTagsFromPipettedTag(itemByGUID.Tag[0]);
		}
	}

	private void ChangeCatalogueTagsFromPipettedTag(ulong tagGUID)
	{
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(tagGUID);
		if (tagByGUID == null)
		{
			return;
		}
		List<ulong> list = new List<ulong>();
		list.Add(tagByGUID.GUID);
		List<ulong> parentTags = buildModeCatalogTags.GetParentTags(tagByGUID.GUID);
		do
		{
			if (parentTags.Count > 0)
			{
				tagByGUID = buildModeCatalogTags.GetTagByGUID(parentTags[0]);
			}
			list.Add(tagByGUID.GUID);
			parentTags = buildModeCatalogTags.GetParentTags(tagByGUID.GUID);
		}
		while (parentTags.Count > 0);
		list.Reverse();
		for (int i = list.Count; i < 4; i++)
		{
			list.Add(0uL);
		}
		Player.BuildModeCatalogueSearchTerm = "";
		Player.BuildModeCatalogueTags = list.ToArray();
		Player.BuildModeCatalogueListDirty = true;
		ItemList.SetSearchTerms();
	}

	public bool IsAnyItemHovered()
	{
		bool result = false;
		foreach (UIBuildModeItem currentItem in ItemList.UIList.CurrentItems)
		{
			if (currentItem.IsHovered)
			{
				result = true;
			}
		}
		return result;
	}

	public void OnCancelPlacement()
	{
		HasClickedCancel = true;
	}

	public override void Back()
	{
		if (Player.State != GameStates.BuildMode)
		{
			Player.BuildModeCatalogueBack();
			Player.State = GameStates.BuildMode;
			ItemList.SetSelectFirst(select: false);
		}
		else if (UI.Get<UISelected>(base.PlayerOwnerIndex).IsVisible)
		{
			UI.Get<UISelected>(base.PlayerOwnerIndex).Back();
		}
		else
		{
			UI.Get<UIEscapeMenu>(base.PlayerOwnerIndex).Show();
		}
	}

	public void SetModeFromShortcut(GameStates state, SegmentTypes segmentType, ulong shortcutTag)
	{
		Player.State = state;
		Player.CurrentSegmentType = segmentType;
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		List<ulong> list = new List<ulong>();
		list.Add(shortcutTag);
		BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(shortcutTag);
		List<ulong> parentTags = buildModeCatalogTags.GetParentTags(tagByGUID.GUID);
		do
		{
			if (tagByGUID != null && parentTags.Count > 0)
			{
				tagByGUID = buildModeCatalogTags.GetTagByGUID(parentTags[0]);
				list.Add(tagByGUID.GUID);
				parentTags = buildModeCatalogTags.GetParentTags(tagByGUID.GUID);
			}
		}
		while (parentTags.Count > 0);
		list.Reverse();
		for (int i = list.Count; i < 4; i++)
		{
			list.Add(0uL);
		}
		Player.BuildModeCatalogueTags = list.ToArray();
		Player.BuildModeCatalogueListDirty = true;
		SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.GetHybridPlayer(Player.PlayerIndex));
	}

	public void ToggleGrid()
	{
		GameplaySetter gameplaySetter = new GameplaySetter();
		gameplaySetter.InMod(ModManager.Instance.MyOptionsMod.GUID);
		gameplaySetter.SetUsesWallGrid(!Settings.Get<Gameplay>().UsesWallGrid);
	}

	public void RemoveSpecialGrid()
	{
		base.PlayerOwner.Player.BuildModeCatalogueListDirty = true;
		if (HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 1)
		{
			LotManager.Instance.GetLotByGUID(HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots[0]).Data.SavedGridData = new AssetLotGridData();
		}
		else
		{
			LotManager.Instance.GetLotByGUID(base.PlayerOwner.Player.CameraLookingAtLotGUID).Data.SavedGridData = new AssetLotGridData();
		}
	}

	public void ScrolledList()
	{
	}

	public void OnIncrementHalfWallHeight(int increment)
	{
		Wall wall = Settings.Get<Wall>();
		int num = base.PlayerOwner.Player.CurrentHalfWallHeight + increment;
		if (num <= wall.DefaultWallHeightSteps - 1 && num >= wall.MinHeightSteps)
		{
			base.PlayerOwner.Player.CurrentHalfWallHeight = num;
		}
	}

	public void OnValidateHalfWallHeight()
	{
		Wall wall = Settings.Get<Wall>();
		if (!int.TryParse(HalfWallHeightInputField.text, out var result))
		{
			result = base.PlayerOwner.Player.CurrentHalfWallHeight;
		}
		base.PlayerOwner.Player.CurrentHalfWallHeight = Mathf.Clamp(result, wall.MinHeightSteps, wall.DefaultWallHeightSteps - 1);
		_canUpdateHalfWallHeight = true;
		HalfWallHeightInputTextRectTransform.anchoredPosition = HalfWallHeightInputPlaceholderRectTransform.anchoredPosition;
		HalfWallHeightInputTextRectTransform.anchorMin = HalfWallHeightInputPlaceholderRectTransform.anchorMin;
		HalfWallHeightInputTextRectTransform.anchorMax = HalfWallHeightInputPlaceholderRectTransform.anchorMax;
		HalfWallHeightInputTextRectTransform.sizeDelta = HalfWallHeightInputPlaceholderRectTransform.sizeDelta;
	}

	public void OnTextInputWallChange()
	{
		_canUpdateHalfWallHeight = false;
	}

	public void RefreshNonDefaultSwatchesOfSimilarItemsInCategory(ulong tag, int variantIndex, int swatchIndexInGroup)
	{
		bool flag = false;
		foreach (KeyValuePair<ulong, (ulong, int)> item in VariantIndex)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.Key);
			bool flag2 = false;
			UlongAndGuid[] array = itemByGUID.Tag;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == tag)
				{
					flag2 = true;
				}
			}
			if (!flag2 || item.Value.Item2 != variantIndex)
			{
				continue;
			}
			List<Swatch> allSwatchesForGroup = SwatchManager.Instance.GetAllSwatchesForGroup(itemByGUID.SwatchGroup);
			if (allSwatchesForGroup.Count >= swatchIndexInGroup)
			{
				ulong gUID = allSwatchesForGroup[swatchIndexInGroup].GUID;
				if (NonDefaultSwatchesByItem.ContainsKey(item.Key))
				{
					NonDefaultSwatchesByItem[item.Key] = gUID;
				}
				else
				{
					NonDefaultSwatchesByItem.Add(item.Key, gUID);
				}
				flag = true;
			}
		}
		if (flag)
		{
			base.PlayerOwner.Player.BuildModeCatalogueListDirty = true;
		}
	}
}
