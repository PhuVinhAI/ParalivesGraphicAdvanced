using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateHover : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if ((!player.HasHousehold() && !player.IsInSelectHouseholdTutorial) || (PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).IsInTownMap() && !player.IsInSelectHouseholdTutorial))
		{
			return;
		}
		if (player.IsMouseRotatingTheCamera && player.RightClickWasUsedForDraggingTheView)
		{
			UnHoverEverythingElse(null, player);
			return;
		}
		bool flag = true;
		if (player.ItemInPlacement != null || player.ItemInRotation != null || player.ItemInResize != null || player.ItemInScale != null || player.SegmentInPlacement != null || player.PlatformInPlacement != null || (StoryboardManager.Instance.IsCurrentyPlayingStoryboardHidingUI() && !player.IsInSelectStoryteller))
		{
			flag = false;
		}
		if (flag)
		{
			Widgets widgets = Settings.Get<Widgets>();
			WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgets.WidgetSegmentMovePreview.GUID);
			flag = flag && widget == null;
		}
		if (player.ItemHovered != null && player.ItemHovered == player.ItemSelected)
		{
			CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().MoveItemCursor;
		}
		if (!flag)
		{
			UnHoverEverythingElse(null, player);
			return;
		}
		GameStates state = player.State;
		bool flag2 = state == GameStates.BuildMode || state == GameStates.Painting || state == GameStates.Pipette || state == GameStates.Bulldozer || state == GameStates.Molding;
		bool flag3 = (!player.IsInIntro || player.IsInSelectStoryteller) && (state == GameStates.LiveMode || state == GameStates.Photo);
		bool flag4 = state == GameStates.LiveMode || state == GameStates.Photo;
		bool flag5 = state == GameStates.BuildMode || state == GameStates.ReplaceWallWithFence;
		Physics.SyncTransforms();
		if ((player.PlayerActionBlockedByUIWindow || InputManager.Instance.IsPointerOverUI(player.PlayerIndex) || (!HoverWidget(player) && (!flag4 || !HoverCharacter(player, flag2 || flag3)) && (!flag2 || !HoverMolding(player)) && (!(flag2 || flag5) || !HoverSegment(player)) && (!flag2 || !HoverZone(player)) && (!(flag2 || flag3) || !HoverItem(player)))) && (player.State != GameStates.Molding || player.PlayerActionBlockedByUIWindow || !HoverSegment(player)))
		{
			UnHoverEverythingElse(null, player);
		}
	}

	private bool HoverCharacter(Player player, bool currentStateAllowsHoverHighlight)
	{
		if (player.CurrentRaycastCharacterVisual == null)
		{
			return false;
		}
		bool flag = false;
		if (currentStateAllowsHoverHighlight && player.RaycastGameObject != null && !player.CurrentRaycastCharacterNearerThanItem)
		{
			if (HoverItem(player))
			{
				return true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			UnHoverEverythingElse(null, player);
			if (player.CurrentRaycastCharacterVisual != null)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(player.CurrentRaycastCharacterVisual.CharacterGUID);
				if (characterByGUID != null && characterByGUID.Data.IsUnselectable)
				{
					return false;
				}
				player.CurrentRaycastCharacterVisual?.SetHovered(hovered: true);
			}
			if (player.IsInSelectHouseholdTutorial)
			{
				ulong characterGUID = player.CurrentRaycastCharacterVisual.CharacterGUID;
				AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(characterGUID);
				if (householdOfCharacter == null || householdOfCharacter.Data == null)
				{
					return false;
				}
				foreach (ulong character in householdOfCharacter.Data.Characters)
				{
					CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character);
					if (loadedCharacterVisual != null)
					{
						loadedCharacterVisual.SetHovered(hovered: true);
					}
				}
			}
		}
		return flag;
	}

	private void UnHoverEverythingElse(GameObject hoveredObject, Player player)
	{
		if (player.ItemHovered != null && player.ItemHovered.gameObject != hoveredObject)
		{
			if (player.ItemHovered.IsImpostorForLot != 0L)
			{
				player.ItemHovered.GetComponent<MeshRenderer>().material.SetFloat("_SelectionAlpha", 0f);
			}
			foreach (ItemMeshReference child in player.ItemHovered.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
			UI.Get<UITooltipBuildModeCatalogItem>(player.PlayerIndex).Hide();
			if (player.State == GameStates.Painting)
			{
				player.ItemHovered.PreviewColors = null;
				player.ItemHovered.SurfaceOverridePreviews = null;
			}
			player.ItemHovered = null;
		}
		if (player.WidgetHovered != null && player.WidgetHovered.gameObject != hoveredObject)
		{
			WidgetManager.Instance.DirtyWidgets.Add(player.WidgetHovered);
			player.WidgetHovered = null;
		}
		if (player.SegmentHovered != null && player.SegmentHovered.gameObject != hoveredObject)
		{
			if (player.SegmentSideHovered != null && player.SegmentSideHovered.WallSection.PreviewColors != null)
			{
				GameObject raycastGameObject = player.RaycastGameObject;
				SegmentWallSectionRenderer item2 = null;
				if (raycastGameObject != null)
				{
					item2 = raycastGameObject.GetComponent<SegmentWallSectionRenderer>();
				}
				if (!player.SegmentSidesHovered.Contains(item2) || InputManager.Instance.IsPointerOverUI(player.PlayerIndex) || player.State != GameStates.Painting)
				{
					ClearSegmentSidesHovered(player);
				}
				player.SegmentSideHovered = null;
			}
			SegmentManager.Instance.DirtyMaterials.AddUnique(player.SegmentHovered);
			player.SegmentHovered = null;
		}
		if (player.MoldingHovered != null && player.MoldingHovered.gameObject != hoveredObject)
		{
			MoldingManager.Instance.DirtyMaterials.AddUnique(player.MoldingHovered);
			SegmentManager.Instance.DirtyMaterials.AddUnique(player.MoldingHovered.WallSection.Wall);
			player.MoldingHovered = null;
		}
		if (player.PlatformHovered != null && player.PlatformHovered.gameObject != hoveredObject)
		{
			if (player.State == GameStates.Painting && (player.PaintCategory == PaintCategory.Floors || player.PaintCategory == PaintCategory.Ceilings))
			{
				player.PlatformHovered.PreviewSurfaceGUID = 0uL;
				player.PlatformHovered.PreviewColors = null;
			}
			ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(player.PlatformHovered);
			player.PlatformHovered = null;
		}
		foreach (KeyValuePair<ulong, CharacterVisual> loadedCharacterVisual in CharacterManager.Instance.LoadedCharacterVisuals)
		{
			loadedCharacterVisual.Value.SetHovered(hovered: false);
		}
		foreach (KeyValuePair<ulong, CharacterVisual> photoModeDuplicatedCharacterVisual in CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals)
		{
			photoModeDuplicatedCharacterVisual.Value.SetHovered(hovered: false);
		}
		foreach (KeyValuePair<ulong, CharacterVisual> photoModeTemporaryAddedCharacterVisual in CharacterManager.Instance.PhotoModeTemporaryAddedCharacterVisuals)
		{
			photoModeTemporaryAddedCharacterVisual.Value.SetHovered(hovered: false);
		}
	}

	private void FinallyHover(GameObject objectToHover, Player player)
	{
		if (objectToHover == null)
		{
			return;
		}
		switch (player.CurrentObjectRaycastMeshColliderType)
		{
		case ColliderType.Object:
		{
			bool flag2 = true;
			if (player.ItemHovered != null && player.ItemHovered.gameObject == objectToHover && player.HoverShiftHeld == InputManager.Shift)
			{
				flag2 = false;
			}
			if (!flag2)
			{
				break;
			}
			player.HoverShiftHeld = InputManager.Shift;
			player.ItemHovered = objectToHover.GetComponent<ItemObjectRoot>();
			foreach (ItemMeshReference child in player.ItemHovered.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
			InteractionGroup itemInteractionGroup = InteractionManager.Instance.GetItemInteractionGroup(player.ItemHovered);
			if (itemInteractionGroup != null)
			{
				player.ItemHovered.ShowHoverHighlight = itemInteractionGroup.ItemMouseOverHightlight;
			}
			if (player.ItemHovered.IsImpostorForLot != 0L)
			{
				player.ItemHovered.GetComponent<MeshRenderer>().material.SetFloat("_SelectionAlpha", 1f);
			}
			break;
		}
		case ColliderType.Widget:
		{
			bool num2 = player.WidgetHovered != objectToHover;
			player.WidgetHovered = objectToHover;
			if (num2)
			{
				WidgetManager.Instance.DirtyWidgets.Add(objectToHover);
			}
			break;
		}
		case ColliderType.Wall:
		{
			bool flag = true;
			if (player.SegmentHovered != null && player.SegmentHovered.gameObject == objectToHover && player.HoverShiftHeld == InputManager.Shift)
			{
				flag = false;
			}
			if (flag)
			{
				player.HoverShiftHeld = InputManager.Shift;
				player.SegmentHovered = objectToHover.GetComponent<SegmentObject>();
				SegmentManager.Instance.DirtyMaterials.AddUnique(player.SegmentHovered);
			}
			break;
		}
		case ColliderType.Molding:
		{
			bool num3 = player.MoldingHovered == null || player.MoldingHovered.gameObject != objectToHover;
			player.MoldingHovered = objectToHover.GetComponent<MoldingObject>();
			if (num3)
			{
				MoldingManager.Instance.DirtyMaterials.AddUnique(player.MoldingHovered);
				SegmentManager.Instance.DirtyMaterials.AddUnique(player.MoldingHovered.WallSection.Wall);
			}
			break;
		}
		case ColliderType.Floor:
		{
			bool num = player.PlatformHovered == null || player.PlatformHovered.gameObject != objectToHover;
			player.PlatformHovered = objectToHover.GetComponent<ZoneWallPlatformObject>();
			if (num)
			{
				ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(player.PlatformHovered);
			}
			break;
		}
		}
	}

	private bool HoverMolding(Player player)
	{
		GameObject gameObject = null;
		if (player.RaycastGameObject != null && player.CurrentObjectRaycastMeshColliderType == ColliderType.Molding)
		{
			gameObject = player.RaycastGameObject;
		}
		bool flag = gameObject != null;
		if (flag)
		{
			if (!CanHoverBasedOnLotGUID(gameObject.GetComponent<MoldingObject>().WallSection.Wall.LotPlacedOnGUID))
			{
				return false;
			}
			UnHoverEverythingElse(gameObject, player);
			FinallyHover(gameObject, player);
		}
		return flag;
	}

	private bool HoverZone(Player player)
	{
		GameObject gameObject = null;
		ZoneWallPlatformRenderer zoneWallPlatformRenderer = null;
		if (player.RaycastGameObject != null && player.CurrentObjectRaycastMeshColliderType == ColliderType.Floor)
		{
			zoneWallPlatformRenderer = player.RaycastGameObject.GetComponent<ZoneWallPlatformRenderer>();
			gameObject = zoneWallPlatformRenderer.WallZonePlatform.gameObject;
		}
		bool flag = gameObject != null;
		if (flag && !CanHoverBasedOnLotGUID(zoneWallPlatformRenderer.WallZonePlatform.WallZone.LotPlacedOnGUID))
		{
			return false;
		}
		if (flag && player.State == GameStates.Painting && (player.PaintCategory == PaintCategory.Floors || player.PaintCategory == PaintCategory.Ceilings))
		{
			Color[] selectedColors = player.SelectedColors;
			ZoneWallPlatformObject wallZonePlatform = zoneWallPlatformRenderer.WallZonePlatform;
			if (zoneWallPlatformRenderer.IsUnderside == (player.PaintCategory == PaintCategory.Ceilings))
			{
				wallZonePlatform.PreviewSurfaceGUID = player.SelectedSurface;
				wallZonePlatform.PreviewColors = selectedColors;
				player.PlatformHoveredIsUnderside = zoneWallPlatformRenderer.IsUnderside;
				ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(wallZonePlatform);
			}
		}
		else if ((bool)player.PlatformHovered)
		{
			if (!UI.Get<UIStyleCreation>(player.PlayerIndex).IsVisible)
			{
				player.PlatformHovered.PreviewSurfaceGUID = 0uL;
				player.PlatformHovered.PreviewColors = null;
			}
			ZoneWallPlatformObject platformHovered = player.PlatformHovered;
			player.PlatformHovered = null;
			player.PlatformHoveredIsUnderside = false;
			ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(platformHovered);
		}
		if (flag)
		{
			UnHoverEverythingElse(gameObject, player);
			FinallyHover(gameObject, player);
		}
		return flag;
	}

	private bool HoverWidget(Player player)
	{
		GameObject gameObject = null;
		(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true);
		ColliderType item = tuple.type;
		GameObject item2 = tuple.gameObject;
		if ((bool)item2 && item == ColliderType.Widget)
		{
			gameObject = item2;
			player.RaycastGameObject = item2;
			player.CurrentObjectRaycastMeshColliderType = ColliderType.Widget;
		}
		bool num = gameObject != null;
		if (num)
		{
			UnHoverEverythingElse(gameObject, player);
			FinallyHover(gameObject, player);
		}
		return num;
	}

	private bool HoverSegment(Player player)
	{
		SegmentObject segmentObject = null;
		if (player.HasRaycastObject && player.RaycastGameObject != null && player.CurrentObjectRaycastMeshColliderType == ColliderType.Wall)
		{
			SegmentLotPerimeterObject component3;
			if (player.RaycastGameObject.TryGetComponent<SegmentWallSectionRenderer>(out var component))
			{
				SegmentWallSectionObject wallSection = component.WallSection;
				if (!(wallSection != null))
				{
					return false;
				}
				segmentObject = wallSection.Wall;
				SegmentWallObject segmentWallObject = (SegmentWallObject)segmentObject;
				if (segmentObject == null || segmentObject.PlacementPlayer != -1 || segmentWallObject.IsOutline)
				{
					return false;
				}
				if (!CanHoverBasedOnLotGUID(segmentObject.LotPlacedOnGUID))
				{
					return false;
				}
				int num = -1;
				for (int i = 0; i < segmentWallObject.WallSections.Count; i++)
				{
					if (segmentWallObject.WallSections[i] == wallSection)
					{
						num = i;
					}
				}
				if (player.SegmentSectionHoveredIndex != num)
				{
					SegmentManager.Instance.DirtyMaterials.AddUnique(segmentObject);
				}
				if (player.State == GameStates.Painting && player.PaintCategory == PaintCategory.Walls)
				{
					PaintMode paintMode = player.PaintMode;
					if (InputManager.Shift)
					{
						paintMode = ((paintMode == PaintMode.Segment) ? PaintMode.Room : PaintMode.Segment);
					}
					SegmentWallSectionRenderer component2 = player.RaycastGameObject.GetComponent<SegmentWallSectionRenderer>();
					if ((player.SegmentSideHovered != component2 || player.HoverShiftHeld != InputManager.Shift || !player.SegmentSidesHovered.Contains(component2)) && component2.WallSide != WallVerticalSectionPartSides.Top)
					{
						UI.Get<UIBuildModeCatalog>(player.PlayerIndex);
						Color[] selectedColors = player.SelectedColors;
						List<SegmentWallSectionRenderer> list = new List<SegmentWallSectionRenderer>();
						ClearSegmentSidesHovered(player);
						switch (paintMode)
						{
						case PaintMode.Segment:
							list.Add(component2);
							break;
						case PaintMode.Room:
							list = ZoneManager.Instance.GetRoomFromWallSection(component2);
							break;
						}
						foreach (SegmentWallSectionRenderer item in list)
						{
							if (item.WallSide == WallVerticalSectionPartSides.SideA)
							{
								item.WallSection.IsPreviewingA = true;
							}
							if (item.WallSide == WallVerticalSectionPartSides.SideB)
							{
								item.WallSection.IsPreviewingB = true;
							}
							if (!item.WallSection.IsFence)
							{
								item.WallSection.PreviewColors = selectedColors;
								item.WallSection.SurfacePreviewedGUID = player.SelectedSurface;
							}
							SegmentManager.Instance.DirtyMaterials.AddUnique(item.WallSection.Wall);
							if (!player.SegmentSidesHovered.Contains(item))
							{
								player.SegmentSidesHovered.Add(item);
							}
						}
						player.SegmentSideHovered = component2;
					}
				}
				else if (player.SegmentSidesHovered.Count > 0)
				{
					ClearSegmentSidesHovered(player);
				}
				player.SegmentSectionHoveredIndex = num;
			}
			else if (player.IsEditingTown && player.RaycastGameObject.TryGetComponent<SegmentLotPerimeterObject>(out component3))
			{
				segmentObject = component3;
				SegmentManager.Instance.DirtyMaterials.AddUnique(segmentObject);
			}
		}
		bool num2 = segmentObject != null;
		if (num2)
		{
			UnHoverEverythingElse(segmentObject.gameObject, player);
			FinallyHover(segmentObject.gameObject, player);
		}
		return num2;
	}

	private void ClearSegmentSidesHovered(Player player)
	{
		foreach (SegmentWallSectionRenderer item in player.SegmentSidesHovered)
		{
			item.WallSection.IsPreviewingA = false;
			item.WallSection.IsPreviewingB = false;
			item.WallSection.PreviewColors = null;
			item.WallSection.SurfacePreviewedGUID = 0uL;
			SegmentManager.Instance.DirtyMaterials.AddUnique(item.WallSection.Wall);
		}
		player.SegmentSidesHovered.Clear();
	}

	private bool HoverItem(Player player)
	{
		UITooltipBuildModeCatalogItem uITooltipBuildModeCatalogItem = UI.Get<UITooltipBuildModeCatalogItem>(player.PlayerIndex);
		uITooltipBuildModeCatalogItem.Hide();
		GameObject gameObject = null;
		if (player.HasRaycastObject && player.CurrentObjectRaycastMeshColliderType == ColliderType.Object)
		{
			gameObject = player.RaycastGameObject;
		}
		bool flag = gameObject != null;
		if (flag)
		{
			ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
			if (component.CharacterHoldingGUID != 0L)
			{
				player.CurrentRaycastCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(component.CharacterHoldingGUID);
				HoverCharacter(player, currentStateAllowsHoverHighlight: false);
				return true;
			}
			if (player.IsInIntro && player.IsInSelectStoryteller)
			{
				UnHoverEverythingElse(gameObject, player);
				Storyteller[] allStorytellers = Settings.Get<Storytellers>().AllStorytellers;
				for (int i = 0; i < allStorytellers.Length; i++)
				{
					if (allStorytellers[i].PhysicalItem == component.CatalogueGUID)
					{
						FinallyHover(gameObject, player);
					}
				}
				return true;
			}
			if (!CanHoverBasedOnLotGUID(component.LotPlacedOnGUID, exceptionForLiveMode: true, player.State))
			{
				return false;
			}
			if (Settings.Get<Items>().GetItemByGUID(component.CatalogueGUID) == null)
			{
				return false;
			}
			ItemObjectMannequin component2 = null;
			if (player.State == GameStates.LiveMode && (component.SpawnedBy != null || component.IsForSale || (component.TryGetComponent<ItemObjectMannequin>(out component2) && component2.CurrentOutfitGUID != 0L) || component.CatalogueGUID == Settings.Get<Items>().RestaurantFoodItem))
			{
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(component.CatalogueGUID);
				UITooltipBuildModeCatalogItem uITooltipBuildModeCatalogItem2 = UI.Get<UITooltipBuildModeCatalogItem>(player.PlayerIndex);
				Canvas componentInParent = uITooltipBuildModeCatalogItem2.GetComponentInParent<Canvas>();
				Vector3 screenPosition = new Vector3(Input.mousePosition.x - 0.5f * (float)Screen.width, Input.mousePosition.y - 0.5f * (float)Screen.height, Input.mousePosition.z) / componentInParent.scaleFactor;
				screenPosition += new Vector3(0.5f * uITooltipBuildModeCatalogItem2.ContentRect.rect.size.x + 100f, 0f, 0f);
				float rebatePercentage = 0f;
				bool isSpawnContainer = false;
				int itemPrice = 0;
				ulong itemSkinGUID = 0uL;
				if (component.SpawnedBy != null)
				{
					ItemSpawnerGroup spawnerGroupByGUID = Settings.Get<ItemSpawnerGroups>().GetSpawnerGroupByGUID(component.SpawnedBy.ItemSpawnerGroupGUID);
					rebatePercentage = (spawnerGroupByGUID.HasRebate ? spawnerGroupByGUID.RebateRatio : 0f);
					isSpawnContainer = spawnerGroupByGUID.ItemToSpawnIfSpawnerIsOccupied == component.CatalogueGUID;
					if (spawnerGroupByGUID.InteractionGroup == 0L)
					{
						return false;
					}
				}
				else if (component2 != null)
				{
					AssetOutfit premadeOutfitByGUID = OutfitManager.Instance.GetPremadeOutfitByGUID(component2.CurrentOutfitGUID);
					if (premadeOutfitByGUID == null)
					{
						return false;
					}
					itemPrice = premadeOutfitByGUID.SellPrice;
				}
				else if (component.CatalogueGUID == Settings.Get<Items>().RestaurantFoodItem)
				{
					itemSkinGUID = component.CurrentSkinGUID;
				}
				uITooltipBuildModeCatalogItem.Show(screenPosition, BuildModeTooltipTypes.LiveModeItem, new UITooltipBuildModeCatalogData
				{
					Item = itemByGUID,
					RebatePercentage = rebatePercentage,
					IsSpawnContainer = isSpawnContainer,
					ItemPrice = itemPrice,
					ItemSkinGUID = itemSkinGUID
				});
			}
			if (player.State == GameStates.Painting)
			{
				int colorZoneIndexFromTriangleIndex = SwatchManager.Instance.GetColorZoneIndexFromTriangleIndex(player.RaycastHitCollider, player.RaycastHitTriangleIndex);
				if (colorZoneIndexFromTriangleIndex > -1)
				{
					if (!Input.GetKey(KeyCode.LeftAlt) && !CanHoverBasedOnPaintingTag(component, player, colorZoneIndexFromTriangleIndex))
					{
						return false;
					}
					ulong[] array = component.SurfaceOverrides.Copy();
					array[colorZoneIndexFromTriangleIndex] = player.SelectedSurface;
					Color[] array2 = component.Colors.Copy();
					array2[colorZoneIndexFromTriangleIndex] = player.SelectedColors[0];
					component.SurfaceOverridePreviews = array;
					component.PreviewColors = array2;
					foreach (ItemMeshReference child in component.GetChildren<ItemMeshReference>())
					{
						ItemManager.Instance.DirtyMaterials.Add(child);
					}
				}
			}
			else if ((component.PreviewColors != null || component.SurfaceOverridePreviews != null) && !UI.Get<UIStyleCreation>(player.PlayerIndex).IsVisible)
			{
				component.PreviewColors = null;
				component.SurfaceOverridePreviews = null;
				foreach (ItemMeshReference child2 in component.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.Add(child2);
				}
			}
			bool flag2 = InteractionManager.Instance.ItemHasInteractions(component, player.PlayerIndex);
			if (player.State == GameStates.LiveMode && !flag2)
			{
				flag = false;
			}
			else
			{
				UnHoverEverythingElse(gameObject, player);
				FinallyHover(gameObject, player);
			}
		}
		return flag;
	}

	private bool CanHoverBasedOnLotGUID(ulong lotGUID, bool exceptionForLiveMode = false, GameStates currentState = GameStates.BuildMode)
	{
		if (exceptionForLiveMode && currentState == GameStates.LiveMode)
		{
			return true;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			return true;
		}
		return HouseholdManager.Instance.OwnsLot(lotGUID);
	}

	public bool CanHoverBasedOnPaintingTag(ItemObjectRoot root, Player player, int index)
	{
		ItemMeshReference[] componentsInChildren = root.GetComponentsInChildren<ItemMeshReference>();
		ulong[] array = new ulong[4];
		ItemMeshReference[] array2 = componentsInChildren;
		foreach (ItemMeshReference itemMeshReference in array2)
		{
			for (int j = 0; j < itemMeshReference.PaintableZoneTag.Count; j++)
			{
				if (itemMeshReference.PaintableZoneTag[j] != 0uL)
				{
					array[j] = itemMeshReference.PaintableZoneTag[j];
				}
			}
		}
		if (array.Length == 0 || array[index] == 0L)
		{
			return false;
		}
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(array[index]);
		UlongAndGuid[] buildModeTags = Settings.Get<Surfaces>().GetSurfaceByGUID(player.SelectedSurface).BuildModeTags;
		foreach (UlongAndGuid ulongAndGuid in buildModeTags)
		{
			if (tagByGUID.GUID == ulongAndGuid)
			{
				return true;
			}
			if (tagByGUID.ChildTags != null && tagByGUID.ChildTags.Length != 0 && tagByGUID.ChildTags.Contains(ulongAndGuid))
			{
				return true;
			}
		}
		return false;
	}
}
