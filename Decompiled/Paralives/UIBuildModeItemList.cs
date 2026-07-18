using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIBuildModeItemList : MonoBehaviour
{
	public UIBuildModeCatalog UIBuildModeCatalog;

	public ScrollRect ListScroll;

	public UIList UIList;

	public UIContainer Container;

	public GridLayoutGroup Grid;

	private bool _isListDirty = true;

	private bool _selectFirst = true;

	private List<ulong> _requiredTags = new List<ulong>();

	private UIBuildModeItemTypes _requiredTypes;

	private void Update()
	{
		RefreshList();
		Container.IsVisible = UIList.CurrentItems.Count > 0;
	}

	public void RefreshList()
	{
		if (!_isListDirty)
		{
			return;
		}
		_isListDirty = false;
		UIList.DeactivateAndPoolAllItems();
		string text = UIBuildModeCatalog.PlayerOwner.Player.BuildModeCatalogueSearchTerm.ToLower().Trim();
		bool flag = text.Length >= 3 || (text.Length >= 1 && text.ContainsAnyChineseCharacter());
		bool flag2 = _requiredTags.Count > 0;
		ulong[] array = _requiredTags.ToArray();
		RectTransform rectTransform = null;
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		Player player = UIBuildModeCatalog.PlayerOwner.Player;
		bool showNonCategorizedItems = buildModeCatalogTags.ShowNonCategorizedItems;
		if (!flag2 && !flag)
		{
			return;
		}
		if ((_requiredTypes & UIBuildModeItemTypes.Items) == UIBuildModeItemTypes.Items)
		{
			Items items = Settings.Get<Items>();
			List<(CatalogueItem, string, int)> list = new List<(CatalogueItem, string, int)>();
			Dictionary<ulong, (ulong, int)> dictionary = new Dictionary<ulong, (ulong, int)>();
			CatalogueItem[] allItems = items.AllItems;
			foreach (CatalogueItem catalogueItem in allItems)
			{
				string item = TranslationManager.Get("Item_" + catalogueItem.DisplayName);
				if (catalogueItem.HideFromCatalog && !showNonCategorizedItems)
				{
					continue;
				}
				if (catalogueItem.ItemVariants != null)
				{
					for (int j = 0; j < catalogueItem.ItemVariants.Length; j++)
					{
						dictionary.Add(catalogueItem.ItemVariants[j].ItemVariantGUID, (catalogueItem.GUID, j));
					}
				}
				if (UIBuildModeCatalog.VariantIndex.ContainsKey(catalogueItem.GUID))
				{
					CatalogueItem itemByGUID = items.GetItemByGUID(UIBuildModeCatalog.VariantIndex[catalogueItem.GUID].variantOf);
					item = TranslationManager.Get("Item_" + itemByGUID.DisplayName);
					bool ignoreRememberIndexForCategory = itemByGUID.IgnoreRememberIndexForCategory;
					int num = 0;
					if (ignoreRememberIndexForCategory)
					{
						if (UIBuildModeCatalog.SavedVariantsIndexByIgnoredItemGUID.ContainsKey(itemByGUID.GUID))
						{
							num = UIBuildModeCatalog.SavedVariantsIndexByIgnoredItemGUID[itemByGUID.GUID];
						}
					}
					else if (catalogueItem.Tag != null)
					{
						UlongAndGuid[] array2 = catalogueItem.Tag;
						foreach (UlongAndGuid ulongAndGuid in array2)
						{
							BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(ulongAndGuid);
							if (tagByGUID != null && tagByGUID.RememberVariantsIndexForThisTag && UIBuildModeCatalog.SavedVariantsIndexByTagGUID.ContainsKey(ulongAndGuid))
							{
								num = UIBuildModeCatalog.SavedVariantsIndexByTagGUID[ulongAndGuid];
							}
						}
					}
					if (UIBuildModeCatalog.VariantIndex[catalogueItem.GUID].index != num)
					{
						continue;
					}
				}
				if (flag && !flag2)
				{
					if (catalogueItem.DisplayName == null || catalogueItem.DisplayName.Length == 0)
					{
						continue;
					}
					bool flag3 = TranslationManager.Get("Item_" + catalogueItem.DisplayName).ToLower().Contains(text);
					bool flag4 = catalogueItem.DisplayName.ToLower().Contains(text);
					bool flag5 = false;
					if (catalogueItem.Tag != null)
					{
						UlongAndGuid[] array2 = catalogueItem.Tag;
						foreach (UlongAndGuid ulongAndGuid2 in array2)
						{
							BuildModeCatalogTag tagByGUID2 = buildModeCatalogTags.GetTagByGUID(ulongAndGuid2);
							if (tagByGUID2 != null && TranslationManager.Get("ItemTag_" + tagByGUID2.DisplayName).ToLower().Contains(text))
							{
								flag5 = true;
								break;
							}
						}
					}
					if (!flag3 && !flag4 && !flag5)
					{
						continue;
					}
				}
				else if (flag2 && !buildModeCatalogTags.ItemHasAllRequiredTags(catalogueItem.Tag, array))
				{
					continue;
				}
				if (!showNonCategorizedItems)
				{
					if (catalogueItem.Tag == null || catalogueItem.Tag.Length == 0)
					{
						continue;
					}
					int num2 = 0;
					UlongAndGuid[] array2 = catalogueItem.Tag;
					foreach (UlongAndGuid ulongAndGuid3 in array2)
					{
						BuildModeCatalogTag tagByGUID3 = buildModeCatalogTags.GetTagByGUID(ulongAndGuid3);
						if (tagByGUID3 != null && !tagByGUID3.DisplayName.CustomStartsWith("_"))
						{
							num2++;
						}
					}
					if (num2 == 0)
					{
						continue;
					}
				}
				list.Add((catalogueItem, item, catalogueItem.GetPrice()));
			}
			UIBuildModeCatalog.VariantIndex.Clear();
			UIBuildModeCatalog.VariantIndex = dictionary;
			list.Sort(delegate((CatalogueItem catalogueItem, string nameToSort, int price) a, (CatalogueItem catalogueItem, string nameToSort, int price) b)
			{
				int num9 = a.price.CompareTo(b.price);
				return (num9 != 0) ? num9 : a.nameToSort.CompareTo(b.nameToSort);
			});
			foreach (var item5 in list)
			{
				UIBuildModeItem uIBuildModeItem = UIList.CreateItem<UIBuildModeItem>();
				int variantIndex = 0;
				foreach (ulong requiredTag in _requiredTags)
				{
					if (UIBuildModeCatalog.SavedVariantsIndexByTagGUID.ContainsKey(requiredTag))
					{
						variantIndex = UIBuildModeCatalog.SavedVariantsIndexByTagGUID[requiredTag];
					}
				}
				uIBuildModeItem.InitItem(UIBuildModeCatalog, item5.Item1, buildModeCatalogTags.DisplayItemNamesInCatalogue, isVariant: false, variantIndex, dictionary.ContainsKey(item5.Item1.GUID), 0uL, 0uL);
			}
		}
		if ((_requiredTypes & UIBuildModeItemTypes.Fences) == UIBuildModeItemTypes.Fences)
		{
			Fences fences = Settings.Get<Fences>();
			FenceData[] allFences = fences.AllFences;
			List<(FenceData, string, int)> list2 = new List<(FenceData, string, int)>();
			for (int num3 = 0; num3 < allFences.Length; num3++)
			{
				FenceData fenceData = fences.AllFences[num3];
				if (flag)
				{
					if (!fenceData.DisplayName.ToLower().Contains(text))
					{
						continue;
					}
				}
				else
				{
					BuildModeCatalogTag tagByGUID4 = buildModeCatalogTags.GetTagByGUID(array[0]);
					if (fenceData.BuildModeCatalogTag != array[0] && !tagByGUID4.ShowsItemsOfChildTags)
					{
						continue;
					}
				}
				list2.Add((fenceData, fenceData.DisplayName, fenceData.CostPerMeter));
			}
			list2.Sort(delegate((FenceData fence, string nameToSort, int price) a, (FenceData fence, string nameToSort, int price) b)
			{
				int num9 = a.price.CompareTo(b.price);
				return (num9 != 0) ? num9 : a.nameToSort.CompareTo(b.nameToSort);
			});
			foreach (var item6 in list2)
			{
				FenceData item2 = item6.Item1;
				if (player.SelectedFence == 0L && _selectFirst)
				{
					player.SelectedFence = item2.GUID;
				}
				UIBuildModeItem uIBuildModeItem2 = UIList.CreateItem<UIBuildModeItem>();
				Swatch swatch = uIBuildModeItem2.InitFence(item2.GUID, UIBuildModeCatalog, buildModeCatalogTags.DisplayItemNamesInCatalogue);
				if (player.SelectedColors == null && item2.GUID == player.SelectedFence && _selectFirst)
				{
					player.SelectedColors = swatch.GetColors();
				}
				uIBuildModeItem2.SetIsOnNoCallback(item2.GUID == player.SelectedFence);
			}
		}
		if ((_requiredTypes & UIBuildModeItemTypes.Moldings) == UIBuildModeItemTypes.Moldings)
		{
			Moldings moldings = Settings.Get<Moldings>();
			MoldingElement[] allMoldings = moldings.AllMoldings;
			List<(MoldingElement, string, float)> list3 = new List<(MoldingElement, string, float)>();
			if (!flag)
			{
				UIBuildModeItem uIBuildModeItem3 = UIList.CreateItem<UIBuildModeItem>();
				uIBuildModeItem3.InitMolding(0uL, UIBuildModeCatalog, buildModeCatalogTags.DisplayItemNamesInCatalogue);
				uIBuildModeItem3.SetIsOnNoCallback(player.SelectedMolding == 0L && _selectFirst);
			}
			for (int num4 = 0; num4 < allMoldings.Length; num4++)
			{
				MoldingElement moldingElement = moldings.AllMoldings[num4];
				if (flag)
				{
					if (!moldingElement.DisplayName.ToLower().Contains(text))
					{
						continue;
					}
				}
				else
				{
					BuildModeCatalogTag tagByGUID5 = buildModeCatalogTags.GetTagByGUID(array[0]);
					if (!buildModeCatalogTags.ItemHasAllRequiredTags(moldingElement.Tags, array) && !tagByGUID5.ShowsItemsOfChildTags)
					{
						continue;
					}
				}
				list3.Add((moldingElement, moldingElement.DisplayName, moldingElement.PricePerMeter));
			}
			list3.Sort(delegate((MoldingElement molding, string nameToSort, float price) a, (MoldingElement molding, string nameToSort, float price) b)
			{
				int num9 = a.price.CompareTo(b.price);
				return (num9 != 0) ? num9 : a.nameToSort.CompareTo(b.nameToSort);
			});
			foreach (var item7 in list3)
			{
				MoldingElement item3 = item7.Item1;
				UIBuildModeItem uIBuildModeItem4 = UIList.CreateItem<UIBuildModeItem>();
				uIBuildModeItem4.InitMolding(item3.GUID, UIBuildModeCatalog, buildModeCatalogTags.DisplayItemNamesInCatalogue);
				uIBuildModeItem4.SetIsOnNoCallback(player.SelectedMolding == item3.GUID);
			}
		}
		if ((_requiredTypes & UIBuildModeItemTypes.Surfaces) == UIBuildModeItemTypes.Surfaces)
		{
			_ = player.PaintCategory;
			Surfaces surfaces = Settings.Get<Surfaces>();
			List<(Surface, string, int)> list4 = new List<(Surface, string, int)>();
			ulong[] tagOverride = (flag ? null : array);
			Surface[] allSurfaces = surfaces.AllSurfaces;
			foreach (Surface surface in allSurfaces)
			{
				_ = surface.DefaultSwatchGroup;
				if (flag)
				{
					if (surface.BuildModeTags == null || surface.BuildModeTags.Length == 0 || !surface.DisplayName.ToLower().Contains(text))
					{
						continue;
					}
					bool flag6 = false;
					UlongAndGuid[] array2 = surface.BuildModeTags;
					foreach (UlongAndGuid ulongAndGuid4 in array2)
					{
						BuildModeCatalogTag tagByGUID6 = buildModeCatalogTags.GetTagByGUID(ulongAndGuid4);
						if (tagByGUID6 != null && tagByGUID6.SetGameState == GameStates.Painting)
						{
							flag6 = true;
							_ = tagByGUID6.PaintCategory;
						}
					}
					if (!flag6)
					{
						continue;
					}
				}
				else if (!buildModeCatalogTags.ItemHasAllRequiredTags(surface.BuildModeTags, array))
				{
					continue;
				}
				list4.Add((surface, surface.DisplayName, 0));
			}
			list4.Sort(((Surface surface, string nameToSort, int price) a, (Surface surface, string nameToSort, int price) b) => a.nameToSort.CompareTo(b.nameToSort));
			foreach (var item8 in list4)
			{
				Surface item4 = item8.Item1;
				ulong defaultSwatchGroup = item4.DefaultSwatchGroup;
				if (player.SelectedSurface == 0L && _selectFirst)
				{
					player.SelectedSurface = item4.GUID;
					Swatch firstDefaultSwatchForGroup = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(defaultSwatchGroup);
					player.SelectedColors = ((firstDefaultSwatchForGroup == null) ? SwatchManager.Instance.GetNullColors() : firstDefaultSwatchForGroup.GetColors());
				}
				UIBuildModeItem uIBuildModeItem5 = UIList.CreateItem<UIBuildModeItem>();
				uIBuildModeItem5.InitSurface(item4, UIBuildModeCatalog, defaultSwatchGroup, buildModeCatalogTags.DisplayItemNamesInCatalogue, tagOverride);
				if (UIBuildModeCatalog.SnapToSurface == item4.GUID)
				{
					rectTransform = uIBuildModeItem5.GetComponent<RectTransform>();
				}
				if (item4.GUID == player.SelectedSurface)
				{
					uIBuildModeItem5.SetIsOnNoCallback(value: true);
				}
			}
		}
		if ((_requiredTypes & UIBuildModeItemTypes.TerrainPaint) == UIBuildModeItemTypes.TerrainPaint)
		{
			if (_selectFirst)
			{
				player.SelectedTerrain3dMeshGUID = 0;
			}
			Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
			for (int num5 = 0; num5 < terrain.Terrain3DMeshItems.Length; num5++)
			{
				Terrain3DMeshItem terrain3DMeshItem = terrain.Terrain3DMeshItems[num5];
				UIBuildModeItem uIBuildModeItem6 = UIList.CreateItem<UIBuildModeItem>();
				uIBuildModeItem6.InitTerrainPaint(terrain3DMeshItem, UIBuildModeCatalog, buildModeCatalogTags.DisplayItemNamesInCatalogue);
				if (terrain3DMeshItem.UniqueByteIdentifier == player.SelectedTerrain3dMeshGUID && _selectFirst)
				{
					uIBuildModeItem6.SetIsOnNoCallback(value: true);
				}
			}
		}
		if (rectTransform != null)
		{
			Canvas.ForceUpdateCanvases();
			int num6 = Mathf.FloorToInt(ListScroll.content.childCount / 3);
			float num7 = (float)num6 * Grid.cellSize.y + (float)Grid.padding.top + (float)Grid.padding.bottom + (float)Mathf.Max(0, num6 - 1) * Grid.spacing.y;
			float num8 = num7 + rectTransform.anchoredPosition.y + 80f;
			ListScroll.verticalNormalizedPosition = num8 / num7;
		}
		else
		{
			ListScroll.verticalNormalizedPosition = 1f;
		}
		_selectFirst = true;
	}

	public void SetSearchTerms()
	{
		_requiredTags.Clear();
		_requiredTypes = (UIBuildModeItemTypes)15;
		_isListDirty = true;
	}

	public void SetRequiredTags(UIBuildModeItemTypes types, ulong tagGUIDs)
	{
		_requiredTags.Clear();
		_requiredTags.Add(tagGUIDs);
		_requiredTypes = types;
		_isListDirty = true;
	}

	public void SetSelectFirst(bool select)
	{
		_selectFirst = select;
		_isListDirty = true;
	}

	public void ClearRequiredTags()
	{
		_requiredTypes = UIBuildModeItemTypes.None;
		_requiredTags.Clear();
		_isListDirty = true;
	}
}
