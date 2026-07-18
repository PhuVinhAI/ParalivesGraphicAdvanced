using Setting;
using UnityEngine;

public class UpdateSelect : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!player.HasHousehold() && !player.IsInSelectHouseholdTutorial)
		{
			return;
		}
		UISelected uISelected = UI.Get<UISelected>(player.PlayerIndex);
		if (!player.ShowUI)
		{
			uISelected.IsVisible = false;
		}
		if (player.State == GameStates.LiveMode && player.GetSelectedCharacterGUID() != 0L && !player.IsInIntro)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(player.GetSelectedCharacterGUID());
			if (characterByGUID.Data.CurrentOccupationIndex != -1 && characterByGUID.IsVisualLoaded)
			{
				if (hybridPlayer.ButtonConfirm.Up && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
				{
					UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIPrompt_CantDoInteractionsBecauseWorking"));
				}
				return;
			}
		}
		if (player.State == GameStates.BuildMode || (player.State == GameStates.LiveMode && player.GetSelectedCharacterGUID() != 0L) || player.State == GameStates.Photo)
		{
			if ((player.ItemSelected != null && player.ItemSelected.IsLotMovementItem) || (player.ItemInPlacement != null && player.ItemInPlacement.Item.IsLotMovementItem))
			{
				uISelected.IsVisible = true;
			}
			HybridPlayer hybridPlayer2 = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			if (hybridPlayer2.ButtonConfirm.Down)
			{
				hybridPlayer2.StartClickPosition = Input.mousePosition;
			}
			if (hybridPlayer2.IsInTownMap() && !player.IsInSelectHouseholdTutorial)
			{
				return;
			}
			if (player.State == GameStates.LiveMode && uISelected.IsVisible)
			{
				UnselectEverythingElse(null, player);
				uISelected.IsVisible = false;
			}
			bool flag = false;
			CheckForDisabledSelectedObjects(player);
			if (player.ItemSelectedPreviousFrame != null && player.RemoveSelectedPreviousFrame)
			{
				player.ItemSelectedPreviousFrame = null;
			}
			if (player.SegmentSelectedPreviousFrame != null && player.RemoveSelectedPreviousFrame)
			{
				player.SegmentSelectedPreviousFrame = null;
			}
			if (player.PlatformSelectedPreviousFrame != null && player.RemoveSelectedPreviousFrame)
			{
				player.PlatformSelectedPreviousFrame = null;
			}
			if (player.ItemSelected != null || player.SegmentSelected != null || player.PlatformSelected != null)
			{
				flag = true;
				player.AlreadySelected = true;
				UIStyleCreation uIStyleCreation = UI.Get<UIStyleCreation>(player.PlayerIndex);
				if (player.ItemSelected != null && !uIStyleCreation.IsVisible)
				{
					if (--player.FramesBeforeRefreshPreviousSelected == 0)
					{
						player.ItemSelectedPreviousFrame = player.ItemSelected;
					}
					if (!player.ItemSelected.IsLotMovementItem)
					{
						UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_SellItem", "Delete");
					}
					ItemManager.Instance.ShowMoveItemKeybindingTips(player.ItemSelected);
					if (!player.ItemSelected.IsWallItem)
					{
						if (!player.ItemSelected.IsLotMovementItem)
						{
							UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_Rotate", "LargeRotateItem");
						}
						UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_RotateSmallCounterclockwise", "SmallRotateItemLeft");
						UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_RotateSmallClockwise", "SmallRotateItemRight");
					}
					else if (player.ItemSelected.CenterToWallThickness)
					{
						UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_SwitchRotateWallItem", "LargeRotateItem");
					}
					if (!player.ItemSelected.IsLotMovementItem)
					{
						UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_ToggleAdvancedWidget", "ToggleAdvancedWidget");
					}
				}
				if (player.SegmentSelected != null && --player.FramesBeforeRefreshPreviousSelected == 0)
				{
					player.SegmentSelectedPreviousFrame = player.SegmentSelected;
				}
				if (player.PlatformSelected != null && --player.FramesBeforeRefreshPreviousSelected == 0)
				{
					player.PlatformSelectedPreviousFrame = player.PlatformSelected;
				}
			}
			player.RemoveSelectedPreviousFrame = player.ItemSelected == null && player.SegmentSelected == null && player.PlatformSelected == null;
			if (player.FramesBeforeRefreshPreviousSelected == 0)
			{
				player.FramesBeforeRefreshPreviousSelected = 2;
			}
			if (uISelected.IsVisible != flag)
			{
				uISelected.IsVisible = flag;
			}
			MovementRotationScaleWidget movementRotationScaleWidget = (MovementRotationScaleWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetMovementRotationScale.GUID);
			if ((!(movementRotationScaleWidget != null) || !movementRotationScaleWidget.IsPlayerActivelyUsed) && !WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID) && !WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentRaisePreview.GUID) && !SelectCharacter(player) && !(Vector2.Distance(hybridPlayer2.StartClickPosition, Input.mousePosition) > Settings.Get<FreeCamera>().MaxDistanceForClickThreshold) && hybridPlayer2.ButtonConfirm.Up && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && player.ItemInPlacement == null && player.ItemInResize == null && player.ItemInScale == null && !(player.SegmentInPlacement != null) && player.PlatformInPlacement == null && !player.IsDrawingSelectionBox && (UI.Get<UIInteractions>(player.PlayerIndex).IsVisible || (!SelectItem(player) && (player.State == GameStates.Photo || (!SelectMolding(player) && !SelectWallSection(player) && !SelectZone(player) && !SelectTerrain(player))))))
			{
				UI.Get<UIInteractions>(player.PlayerIndex).Hide();
				UnselectEverythingElse(null, player);
			}
		}
		else
		{
			if (uISelected.IsVisible)
			{
				UnselectEverythingElse(null, player);
				uISelected.IsVisible = false;
			}
			if (player.IsInSelectHouseholdTutorial)
			{
				SelectCharacter(player);
				SelectItem(player);
			}
		}
	}

	private void CheckForDisabledSelectedObjects(Player player)
	{
		if (player.ItemSelected != null && !player.ItemSelected.gameObject.activeInHierarchy)
		{
			player.ItemSelected = null;
			UnselectEverythingElse(null, player);
		}
		if (player.SegmentSelected != null && !player.SegmentSelected.gameObject.activeInHierarchy)
		{
			player.SegmentSelected = null;
			UnselectEverythingElse(null, player);
		}
		if (player.PlatformSelected != null && !player.PlatformSelected.gameObject.activeInHierarchy)
		{
			player.PlatformSelected = null;
			UnselectEverythingElse(null, player);
		}
	}

	private void UnselectEverythingElse(GameObject selectedObject, Player player)
	{
		if (player.ItemSelected != null && player.ItemSelected.gameObject != selectedObject)
		{
			if (player.ItemSelected.IsLotMovementItem || (player.ItemInPlacement != null && player.ItemInPlacement.Item != player.ItemSelected))
			{
				return;
			}
			foreach (ItemMeshReference child in player.ItemSelected.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
			player.ItemSelectedPreviousFrame = player.ItemSelected;
			player.ItemSelected = null;
			player.AlreadySelected = false;
		}
		if (player.SegmentSelected != null && player.SegmentSelected.gameObject != selectedObject)
		{
			SegmentManager.Instance.DirtyMaterials.AddUnique(player.SegmentSelected);
			player.SegmentSelectedPreviousFrame = player.SegmentSelected;
			player.SegmentSelected = null;
			player.AlreadySelected = false;
		}
		if (player.PlatformSelected != null && player.PlatformSelected.gameObject != selectedObject)
		{
			ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(player.PlatformSelected);
			player.PlatformSelectedPreviousFrame = player.PlatformSelected;
			player.PlatformSelected = null;
			player.AlreadySelected = false;
		}
	}

	private void FinallySelect(GameObject objectToSelect, Player player)
	{
		if (player.State != GameStates.BuildMode && player.State != GameStates.Photo)
		{
			return;
		}
		ColliderType currentObjectRaycastMeshColliderType = player.CurrentObjectRaycastMeshColliderType;
		if (currentObjectRaycastMeshColliderType == ColliderType.Object && (player.ItemSelected == null || player.ItemSelected.gameObject != objectToSelect))
		{
			player.ItemSelected = objectToSelect.GetComponent<ItemObjectRoot>();
			foreach (ItemMeshReference child in player.ItemSelected.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.Add(child);
			}
			if ((MovementRotationScaleWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetMovementRotationScale.GUID) != null || InputManager.ControlOrCommand)
			{
				SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
				{
					PlayerIndex = player.PlayerIndex,
					OnTargetObject = player.ItemSelected
				});
			}
			else
			{
				SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
				{
					PlayerIndex = player.PlayerIndex,
					OnTargetObject = null
				});
			}
		}
		if ((currentObjectRaycastMeshColliderType == ColliderType.Wall || currentObjectRaycastMeshColliderType == ColliderType.Molding) && (player.SegmentSelected == null || player.SegmentSelected.gameObject != objectToSelect))
		{
			player.SegmentSelected = objectToSelect.GetComponent<SegmentObject>();
			SegmentManager.Instance.DirtyMaterials.Add(player.SegmentSelected);
		}
		if (currentObjectRaycastMeshColliderType == ColliderType.Floor && (player.PlatformSelected == null || player.PlatformSelected.gameObject != objectToSelect))
		{
			player.PlatformSelected = objectToSelect.GetComponent<ZoneWallPlatformObject>();
			ZoneManager.Instance.DirtyPlatformMaterials.Add(player.PlatformSelected);
		}
		player.FramesBeforeRefreshPreviousSelected = 2;
	}

	private bool SelectZone(Player player)
	{
		if (player.IsMouseRotatingTheCamera)
		{
			return false;
		}
		if (player.IsInSelectHouseholdTutorial || CameraTutorialManager.Instance.CurrentTutorialStep != TutorialSteps.None)
		{
			return false;
		}
		ZoneWallPlatformObject zoneWallPlatformObject = null;
		if (player.RaycastGameObject != null && player.CurrentObjectRaycastMeshColliderType == ColliderType.Floor && player.CurrentRaycastCharacterVisual == null)
		{
			zoneWallPlatformObject = player.RaycastGameObject.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
		}
		bool flag = zoneWallPlatformObject != null;
		if (flag && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && !player.PlayerActionBlockedByUIWindow)
		{
			if (!CanSelectBasedOnLotGUID(zoneWallPlatformObject.WallZone.LotPlacedOnGUID, exceptionForLiveMode: true, player.State))
			{
				return false;
			}
			if (player.State == GameStates.BuildMode)
			{
				UnselectEverythingElse(zoneWallPlatformObject.gameObject, player);
				FinallySelect(zoneWallPlatformObject.gameObject, player);
			}
			else if (player.State == GameStates.LiveMode)
			{
				if (InputManager.Alt)
				{
					WarpToPoint(player.CurrentObjectRaycastWorldPosition);
					return true;
				}
				Interactions interactions = Settings.Get<Interactions>();
				InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(interactions.FloorInteractions);
				ulong clickedCharacterGUID = ((player.CurrentRaycastCharacterVisual == null) ? 0 : player.CurrentRaycastCharacterVisual.CharacterGUID);
				UI.Get<UIInteractions>(player.PlayerIndex).Show(interactionGroupByGUID, player.CurrentObjectRaycastWorldPosition, -1, clickedCharacterGUID, null, zoneWallPlatformObject.WallZone.LotPlacedOnGUID);
			}
		}
		return flag;
	}

	private bool SelectMolding(Player player)
	{
		if (player.IsMouseRotatingTheCamera)
		{
			return false;
		}
		if (player.IsInSelectHouseholdTutorial || CameraTutorialManager.Instance.CurrentTutorialStep != TutorialSteps.None)
		{
			return false;
		}
		if (player.RaycastGameObject != null && player.CurrentObjectRaycastMeshColliderType == ColliderType.Molding)
		{
			return SelectSegment(player, player.RaycastGameObject.GetComponent<MoldingObject>().WallSection);
		}
		return false;
	}

	private bool SelectSegment(Player player, SegmentWallSectionObject selectedWallSection)
	{
		if (player.IsMouseRotatingTheCamera || player.State != GameStates.BuildMode)
		{
			return false;
		}
		if (player.IsInSelectHouseholdTutorial || CameraTutorialManager.Instance.CurrentTutorialStep != TutorialSteps.None)
		{
			return false;
		}
		SegmentWallObject segmentWallObject = null;
		if (selectedWallSection != null && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && !player.PlayerActionBlockedByUIWindow)
		{
			segmentWallObject = selectedWallSection.Wall;
			if (!CanSelectBasedOnLotGUID(segmentWallObject.LotPlacedOnGUID, exceptionForLiveMode: true, player.State))
			{
				return false;
			}
			if (segmentWallObject.IsOutline)
			{
				return false;
			}
			int num = -1;
			for (int i = 0; i < segmentWallObject.WallSections.Count; i++)
			{
				if (segmentWallObject.WallSections[i] == selectedWallSection)
				{
					num = i;
				}
			}
			if (player.SegmentSectionSelectedIndex != num)
			{
				SegmentManager.Instance.DirtyMaterials.Add(segmentWallObject);
			}
			player.SegmentSectionSelectedIndex = num;
		}
		bool num2 = segmentWallObject != null;
		if (num2)
		{
			UnselectEverythingElse(segmentWallObject.gameObject, player);
			FinallySelect(segmentWallObject.gameObject, player);
		}
		return num2;
	}

	private bool SelectWallSection(Player player)
	{
		if (player.IsMouseRotatingTheCamera || (player.SegmentHovered != null && player.SegmentHovered.SegmentType == SegmentTypes.LotPerimeter))
		{
			return false;
		}
		SegmentWallSectionObject selectedWallSection = null;
		if (player.HasRaycastObject && player.CurrentObjectRaycastMeshColliderType == ColliderType.Wall)
		{
			SegmentWallSectionRenderer component = player.RaycastGameObject.GetComponent<SegmentWallSectionRenderer>();
			if (component == null)
			{
				return false;
			}
			selectedWallSection = component.WallSection;
		}
		return SelectSegment(player, selectedWallSection);
	}

	private bool SelectItem(Player player)
	{
		if (player.IsMouseRotatingTheCamera)
		{
			return false;
		}
		if (player.ItemSelected != null && player.ItemSelected.IsLotMovementItem && player.HasRaycastObject && player.ItemSelected.gameObject != player.RaycastGameObject)
		{
			return true;
		}
		GameObject gameObject = null;
		if (player.HasRaycastObject && player.CurrentObjectRaycastMeshColliderType == ColliderType.Object)
		{
			gameObject = player.RaycastGameObject;
		}
		bool flag = gameObject != null;
		if (flag)
		{
			if (!CanSelectBasedOnLotGUID(gameObject.GetComponent<ItemObjectRoot>().LotPlacedOnGUID, exceptionForLiveMode: true, player.State))
			{
				return false;
			}
			UnselectEverythingElse(gameObject, player);
		}
		if (flag && player.ItemInPlacement != null)
		{
			return false;
		}
		if (flag && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && !player.PlayerActionBlockedByUIWindow)
		{
			if (player.State == GameStates.BuildMode || player.State == GameStates.Photo)
			{
				if (player.ItemSelected != null && player.ItemSelected.gameObject == gameObject)
				{
					player.ItemStartingPlacement = gameObject.GetComponent<ItemObjectRoot>();
					return false;
				}
				FinallySelect(gameObject, player);
			}
			else if (player.State == GameStates.LiveMode)
			{
				ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
				if (player.IsInIntro && !NeedsTutorialManager.Instance.CanClickOnItem(component))
				{
					return false;
				}
				if (InputManager.Alt)
				{
					CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(component.CatalogueGUID);
					if (itemByGUID == null || itemByGUID.Interaction == Settings.Get<Interactions>().FloorInteractions)
					{
						WarpToPoint(player.CurrentObjectRaycastWorldPosition);
						return true;
					}
				}
				if (player.IsInSelectHouseholdTutorial)
				{
					UITrainSelectStartingHousehold orNull = UI.GetOrNull<UITrainSelectStartingHousehold>(0);
					if (orNull == null || !orNull.IsInfoPanelVisible())
					{
						ulong itemToCreateNewHouseholdInTutorial = Settings.Get<NewGame>().ItemToCreateNewHouseholdInTutorial;
						if (component.CatalogueGUID == itemToCreateNewHouseholdInTutorial && PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up && !player.IsMouseRotatingTheCamera)
						{
							HouseholdManager.Instance.CreateNewHousehold(player.PlayerIndex);
						}
					}
				}
				else if (player.IsInSelectStoryteller)
				{
					UIStorytellerSelection uIStorytellerSelection = UI.Get<UIStorytellerSelection>(player.PlayerIndex);
					Storyteller[] allStorytellers = Settings.Get<Storytellers>().AllStorytellers;
					foreach (Storyteller storyteller in allStorytellers)
					{
						if (storyteller.PhysicalItem == component.CatalogueGUID)
						{
							uIStorytellerSelection.SetCurrentStoryteller(storyteller, isCustomStoryteller: false);
						}
					}
				}
				else
				{
					InteractionGroup itemInteractionGroup = InteractionManager.Instance.GetItemInteractionGroup(component);
					if (InteractionManager.Instance.ItemHasInteractions(component, player.PlayerIndex))
					{
						UI.Get<UIInteractions>(player.PlayerIndex).Show(itemInteractionGroup, player.CurrentObjectRaycastWorldPosition, player.CurrentlyRaycastItemInstanceID, 0uL, component, component.LotPlacedOnGUID);
					}
				}
			}
			else if (player.State == GameStates.PrefabEditor)
			{
				SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
				{
					PlayerIndex = player.PlayerIndex,
					OnItemCubeTransform = player.RaycastGameObject.GetComponent<ItemCubeTransform>()
				});
			}
		}
		return flag;
	}

	private bool SelectTerrain(Player player)
	{
		bool result = false;
		if (player.State == GameStates.LiveMode && player.HasRaycastObject && player.CurrentObjectRaycastMeshColliderType == ColliderType.Terrain && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && !player.PlayerActionBlockedByUIWindow)
		{
			if (InputManager.Alt)
			{
				WarpToPoint(player.CurrentObjectRaycastWorldPosition);
				return true;
			}
			UIInteractions uIInteractions = UI.Get<UIInteractions>(player.PlayerIndex);
			Interactions interactions = Settings.Get<Interactions>();
			uIInteractions.Show(interactions.GetInteractionGroupByGUID(interactions.FloorInteractions), lotGUID: LotManager.Instance.GetLotFromPosition(player.CurrentObjectRaycastWorldPosition), clickedWorldPosition: player.CurrentObjectRaycastWorldPosition, clickedItemInstanceID: -1, clickedCharacterGUID: 0uL);
			result = true;
		}
		return result;
	}

	private void WarpToPoint(Vector3 point)
	{
		foreach (ulong item in PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			characterByGUID.Data.Position = point;
			PathfindingManager.Instance.Unstuck(characterByGUID);
		}
	}

	private bool SelectCharacter(Player player)
	{
		if (player.CurrentRaycastCharacterVisual == null)
		{
			return false;
		}
		if (player.State != GameStates.LiveMode && player.State != GameStates.Photo)
		{
			return false;
		}
		if (player.RaycastGameObject != null && !player.CurrentRaycastCharacterNearerThanItem)
		{
			return false;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		bool result = false;
		if (!InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && !player.PlayerActionBlockedByUIWindow)
		{
			bool flag = hybridPlayer.ButtonConfirm.Up && !player.IsMouseRotatingTheCamera;
			bool flag2 = Input.GetMouseButtonDown(1) && !player.IsMouseRotatingTheCamera;
			CharacterVisual currentRaycastCharacterVisual = player.CurrentRaycastCharacterVisual;
			if (player.State == GameStates.LiveMode)
			{
				if (flag && !player.IsDrawingSelectionBox)
				{
					if (player.IsInSelectHouseholdTutorial)
					{
						if (StoryboardManager.Instance.IsCurrentyPlayingStoryboardHidingUI())
						{
							return false;
						}
						if (CharacterManager.Instance.GetCharacterByGUID(currentRaycastCharacterVisual.CharacterGUID).Data.IsUnselectable)
						{
							return false;
						}
						AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(currentRaycastCharacterVisual.CharacterGUID);
						if (householdOfCharacter == null || householdOfCharacter.Data == null)
						{
							return false;
						}
						UI.Get<UITrainSelectStartingHousehold>(player.PlayerIndex).RefreshAndShowInfoPanel(householdOfCharacter);
						return true;
					}
					if (player.IsInSelectStoryteller)
					{
						UIStorytellerSelection uIStorytellerSelection = UI.Get<UIStorytellerSelection>(player.PlayerIndex);
						Storytellers storytellers = Settings.Get<Storytellers>();
						AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(currentRaycastCharacterVisual.CharacterGUID);
						Storyteller[] allStorytellers = storytellers.AllStorytellers;
						foreach (Storyteller storyteller in allStorytellers)
						{
							if (storyteller.PhysicalPremadeCharacter == characterByGUID.PremadeGUID)
							{
								uIStorytellerSelection.SetCurrentStoryteller(storyteller, isCustomStoryteller: false);
							}
						}
					}
					if (Vector2.Distance(hybridPlayer.StartClickPosition, Input.mousePosition) > Settings.Get<FreeCamera>().MaxDistanceForClickThreshold)
					{
						return false;
					}
					if (!UI.Get<UIInteractions>(player.PlayerIndex).IsVisible)
					{
						if (InputManager.ControlOrCommand)
						{
							if ((!player.IsInIntro && Application.isEditor) || (InputManager.Shift && InputManager.Alt))
							{
								SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
								{
									PlayerIndex = player.PlayerIndex,
									OnTargetCharacter = (TargetTransform: currentRaycastCharacterVisual.transform, TargetCharacterGUID: currentRaycastCharacterVisual.CharacterGUID)
								});
							}
						}
						else if (!player.IsInIntro)
						{
							Interactions interactions = Settings.Get<Interactions>();
							ulong interactionGroupGUIDFor = InteractionManager.Instance.GetInteractionGroupGUIDFor(interactions, player.SelectedCharactersGUID, currentRaycastCharacterVisual.CharacterGUID);
							InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(interactionGroupGUIDFor);
							ulong lotFromPosition = LotManager.Instance.GetLotFromPosition(player.CurrentCharacterRaycastWorldPosition);
							AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(currentRaycastCharacterVisual.CharacterGUID);
							bool flag3 = false;
							if (characterByGUID2 != null && !characterByGUID2.Data.IsDead)
							{
								foreach (ulong item in player.SelectedCharactersGUID)
								{
									if (InteractionManager.Instance.CanShowInteractionGroupInInteractionList(interactionGroupByGUID, null, player.PlayerIndex, item, currentRaycastCharacterVisual.CharacterGUID, lotFromPosition))
									{
										flag3 = true;
									}
								}
							}
							if (flag3)
							{
								UI.Get<UIInteractions>(player.PlayerIndex).Show(interactionGroupByGUID, player.CurrentCharacterRaycastWorldPosition, -1, currentRaycastCharacterVisual.CharacterGUID, null, lotFromPosition);
							}
						}
						result = true;
					}
				}
				if (flag2 && !player.IsInIntro)
				{
					bool flag4 = currentRaycastCharacterVisual != null && HouseholdManager.Instance.HasCurrentHousehold && HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(currentRaycastCharacterVisual.CharacterGUID);
					if (InputManager.Shift)
					{
						if (!player.HasCharacterSelected(currentRaycastCharacterVisual.CharacterGUID))
						{
							CharacterManager.Instance.AddSelectedCharacter(currentRaycastCharacterVisual.CharacterGUID, player.PlayerIndex);
							Settings.Get<Audio>().CharacterCreator.AudioSwitchCharacterLiveMode.Play();
							result = true;
						}
						else
						{
							int num = 0;
							foreach (ulong item2 in player.SelectedCharactersGUID)
							{
								if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(item2))
								{
									num++;
								}
							}
							if (num > 1)
							{
								CharacterManager.Instance.UnselectCharacter(currentRaycastCharacterVisual.CharacterGUID, player.PlayerIndex);
							}
						}
					}
					else if (flag4 && (player.SelectedCharactersGUID.Count > 1 || (player.SelectedCharactersGUID.Count <= 1 && player.GetSelectedCharacterGUID() != currentRaycastCharacterVisual.CharacterGUID)))
					{
						CharacterManager.Instance.SelectCharacter(currentRaycastCharacterVisual.CharacterGUID, player.PlayerIndex);
						Settings.Get<Audio>().CharacterCreator.AudioSwitchCharacterLiveMode.Play();
						player.RightClickWasUSedForSelectingNewCharacter = true;
						result = true;
					}
				}
			}
			else if (player.State == GameStates.Photo && (flag || flag2))
			{
				if (InputManager.ControlOrCommand)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
					{
						PlayerIndex = player.PlayerIndex,
						OnTargetCharacterVisual = (TargetTransform: player.CurrentRaycastCharacterVisual.transform, CharacterVisual: player.CurrentRaycastCharacterVisual)
					});
				}
				else
				{
					CharacterManager.Instance.SelectCharacter(player.CurrentRaycastCharacterVisual.CharacterGUID, player.PlayerIndex);
				}
				result = true;
			}
		}
		return result;
	}

	private bool CanSelectBasedOnLotGUID(ulong lotGUID, bool exceptionForLiveMode = false, GameStates currentState = GameStates.BuildMode)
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
		return HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Contains(lotGUID);
	}
}
