using Setting;
using UnityEngine;

public class UpdateKeyboardShortcuts : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if ((Input.GetKeyDown(KeyCode.F1) && (Application.isEditor || InputManager.ControlOrCommand)) || (Input.GetKeyDown(KeyCode.C) && InputManager.Shift && InputManager.ControlOrCommand))
		{
			UI.Get<UIDeveloperTools>(player.PlayerIndex).Toggle();
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (hybridPlayer.HasInputFieldFocused)
		{
			UpdateInputFieldShortcuts(player, hybridPlayer);
			return;
		}
		GameStates state = hybridPlayer.Player.State;
		if (Input.GetKeyDown(KeyCode.F2) && (Application.isEditor || InputManager.ControlOrCommand))
		{
			UI.Get<UIModEditor>(player.PlayerIndex).Toggle();
		}
		if (hybridPlayer.ButtonQuickSave.Down)
		{
			SystemManager.Instance.RegisterMessage(new MessageSaveGame());
		}
		if (HouseholdManager.Instance.HasCurrentHousehold && player.PlayerActionsAreAllowed && !player.IsInIntro)
		{
			if (state != GameStates.CharacterCreator && hybridPlayer.ButtonTownMap.Down)
			{
				if (!hybridPlayer.IsInTownMap())
				{
					player.IsInTownMapViaShortcut = true;
					player.CachedCameraTownMapZoom = hybridPlayer.HybridCamera.FreeCamera.TargetDistance;
					hybridPlayer.HybridCamera.FreeCamera.TargetDistance = 80f;
				}
				else
				{
					if (player.IsInTownMapViaShortcut)
					{
						hybridPlayer.HybridCamera.FreeCamera.TargetDistance = player.CachedCameraTownMapZoom;
					}
					else
					{
						hybridPlayer.HybridCamera.FreeCamera.ZoomTo(hybridPlayer.HybridCamera.FreeCamera.LookTarget.position, Settings.Get<FreeCamera>().ExitTownMapWithoutUsingShortcut);
					}
					player.IsInTownMapViaShortcut = false;
				}
			}
			if (!player.HasPauseOverride())
			{
				if (hybridPlayer.ButtonPauseTime.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageTogglePause());
				}
				else if (hybridPlayer.ButtonTimeSpeed0.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetTimeSpeedNormal());
				}
				else if (hybridPlayer.ButtonTimeSpeed1.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetTimeSpeedFast());
				}
				else if (hybridPlayer.ButtonTimeSpeed2.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetTimeSpeedFastest());
				}
			}
			if (state != GameStates.CharacterCreator)
			{
				if (hybridPlayer.ButtonToggleParaBuild.Down && state != GameStates.Photo)
				{
					SystemManager.Instance.RegisterMessage(new MessageTogglePlayerMainMode
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonLotMode.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetPlayerLotMode
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonMoveWallVisibilityStateForwards.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageChangeWallVisibilityState
					{
						ChangeBackwards = false,
						PreventLoop = true
					});
				}
				else if (hybridPlayer.ButtonMoveWallVisibilityStateBackwards.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageChangeWallVisibilityState
					{
						ChangeBackwards = true,
						PreventLoop = true
					});
				}
				else if (hybridPlayer.ButtonBuildWall.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetPlayerWallMode
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonSearchBuildModeCatalogue.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetPlayerSearchBuildMode
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonDuplicateItem.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageDuplicateItem
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonPipetteMode.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetPlayerPipetteMode
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonSledgehammerMode.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetPlayerBulldozerMode
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonCatalog.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageSetPlayerCatalogueMode
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonSmallRotateItemLeft.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageRotateItem
					{
						RotateLeft = true,
						DoBigRotation = false,
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonSmallRotateItemRight.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageRotateItem
					{
						RotateLeft = false,
						DoBigRotation = false,
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonLargeRotateItem.Down)
				{
					SystemManager.Instance.RegisterMessage(new MessageRotateItem
					{
						DoBigRotation = true,
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonDelete.Down && state != GameStates.Photo)
				{
					SystemManager.Instance.RegisterMessage(new MessageDeleteItem
					{
						PlayerIndex = player.PlayerIndex
					});
					SystemManager.Instance.RegisterMessage(new MessageDeleteSegment
					{
						PlayerIndex = player.PlayerIndex,
						SegmentToDelete = null,
						SegmentSectionIndex = -1
					});
					SystemManager.Instance.RegisterMessage(new MessageDeleteFloor
					{
						PlayerIndex = player.PlayerIndex
					});
				}
				else if (hybridPlayer.ButtonPhotoMode.Down)
				{
					if (state != GameStates.Photo)
					{
						SystemManager.Instance.RegisterMessage(new MessageSetPlayerPhotoMode
						{
							PlayerIndex = player.PlayerIndex
						});
					}
					else
					{
						UI.Get<UIPhotoMode>(player.PlayerIndex).ExitPhotoMode(null);
					}
				}
				else if (hybridPlayer.ButtonSelectAllCharactersInHousehold.Down && state == GameStates.LiveMode)
				{
					CharacterManager.Instance.SelectAllCharactersInHousehold(player.PlayerIndex);
				}
				else if (hybridPlayer.ButtonCenterCameraOnCharacter.Down && state == GameStates.LiveMode && player.SelectedCharactersGUID != null && player.SelectedCharactersGUID.Count > 0)
				{
					player.CameraCurrentCharacterFollowTarget = player.SelectedCharactersGUID[0];
				}
				else if (hybridPlayer.ButtonToggleAdvancedWidget.Down && player.ItemSelected != null && !player.ItemSelected.IsLotMovementItem)
				{
					SystemManager.Instance.RegisterMessage(new MessageToggleItemAdvancedWidget
					{
						PlayerIndex = player.PlayerIndex
					});
				}
			}
		}
		if (!hybridPlayer.ButtonToggleGrid.Down)
		{
			return;
		}
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		bool flag = false;
		ulong[] buildModeCatalogueTags = player.BuildModeCatalogueTags;
		foreach (ulong guid in buildModeCatalogueTags)
		{
			BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(guid);
			if (tagByGUID != null && (tagByGUID.Modes & BuildModeTagModes.WallGrid) == BuildModeTagModes.WallGrid)
			{
				flag = true;
			}
		}
		if (flag)
		{
			UI.Get<UIBuildModeCatalog>(player.PlayerIndex).ToggleGrid();
		}
	}

	private void UpdateInputFieldShortcuts(Player player, HybridPlayer hybridPlayer)
	{
		if (hybridPlayer.ButtonInspectorPreviousField.Down)
		{
			SystemManager.Instance.RegisterMessage(new MessageInspectorPreviousField
			{
				PlayerIndex = player.PlayerIndex
			});
		}
		else if (hybridPlayer.ButtonInspectorNextField.Down)
		{
			SystemManager.Instance.RegisterMessage(new MessageInspectorNextField
			{
				PlayerIndex = player.PlayerIndex
			});
		}
		else if (hybridPlayer.ButtonInspectorFieldSubmit.Down)
		{
			SystemManager.Instance.RegisterMessage(new MessageInspectorFieldSubmit
			{
				PlayerIndex = player.PlayerIndex
			});
		}
	}
}
