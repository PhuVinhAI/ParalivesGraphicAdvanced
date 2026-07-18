using Setting;
using UnityEngine;

public class UpdatePipetteMode : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.Pipette)
		{
			return;
		}
		CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().PipetteCursor;
		int playerIndex = player.PlayerIndex;
		ColliderType currentObjectRaycastMeshColliderType = player.CurrentObjectRaycastMeshColliderType;
		GameObject raycastGameObject = player.RaycastGameObject;
		UITooltipBuildModeCatalogItem uITooltipBuildModeCatalogItem = UI.Get<UITooltipBuildModeCatalogItem>(playerIndex);
		Canvas componentInParent = uITooltipBuildModeCatalogItem.GetComponentInParent<Canvas>();
		Vector3 screenPosition = new Vector3(Input.mousePosition.x - 0.5f * (float)Screen.width, Input.mousePosition.y - 0.5f * (float)Screen.height, Input.mousePosition.z) / componentInParent.scaleFactor;
		screenPosition += new Vector3(0.5f * uITooltipBuildModeCatalogItem.ContentRect.rect.size.x + 100f, 0f, 0f);
		if (raycastGameObject != null)
		{
			if (currentObjectRaycastMeshColliderType == ColliderType.Wall && raycastGameObject.TryGetComponent<SegmentWallSectionRenderer>(out var component))
			{
				WallVerticalSectionPartSides wallSide = component.WallSide;
				SegmentWallSectionObject wallSection = component.WallSection;
				switch (wallSide)
				{
				case WallVerticalSectionPartSides.Fence:
				{
					FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(wallSection.FenceGUID);
					Color[] fenceColors = wallSection.FenceColors;
					uITooltipBuildModeCatalogItem.Show(screenPosition, BuildModeTooltipTypes.Fence, new UITooltipBuildModeCatalogData
					{
						Fence = fenceByGUID,
						ColorsForThumbnail = fenceColors
					});
					break;
				}
				case WallVerticalSectionPartSides.SideA:
				{
					Surface surfaceByGUID2 = Settings.Get<Surfaces>().GetSurfaceByGUID(wallSection.SurfaceSideAGUID);
					Color[] colorsSideA = wallSection.ColorsSideA;
					uITooltipBuildModeCatalogItem.Show(screenPosition, BuildModeTooltipTypes.Surface, new UITooltipBuildModeCatalogData
					{
						Surface = surfaceByGUID2,
						ColorsForThumbnail = colorsSideA
					});
					break;
				}
				case WallVerticalSectionPartSides.SideB:
				{
					Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(wallSection.SurfaceSideBGUID);
					Color[] colorsSideB = wallSection.ColorsSideB;
					uITooltipBuildModeCatalogItem.Show(screenPosition, BuildModeTooltipTypes.Surface, new UITooltipBuildModeCatalogData
					{
						Surface = surfaceByGUID,
						ColorsForThumbnail = colorsSideB
					});
					break;
				}
				}
			}
			else
			{
				switch (currentObjectRaycastMeshColliderType)
				{
				case ColliderType.Floor:
				{
					ZoneWallPlatformRenderer component4 = raycastGameObject.GetComponent<ZoneWallPlatformRenderer>();
					Surface surfaceByGUID3 = Settings.Get<Surfaces>().GetSurfaceByGUID(component4.WallZonePlatform.SurfaceGUID);
					uITooltipBuildModeCatalogItem.Show(screenPosition, BuildModeTooltipTypes.Surface, new UITooltipBuildModeCatalogData
					{
						Surface = surfaceByGUID3,
						ColorsForThumbnail = component4.WallZonePlatform.Colors
					});
					break;
				}
				case ColliderType.Object:
				{
					ItemObjectRoot component3 = raycastGameObject.GetComponent<ItemObjectRoot>();
					if (component3 != null)
					{
						CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(component3.CatalogueGUID);
						uITooltipBuildModeCatalogItem.Show(screenPosition, BuildModeTooltipTypes.BuildModeItem, new UITooltipBuildModeCatalogData
						{
							Item = itemByGUID,
							ColorsForThumbnail = component3.Colors
						});
					}
					else
					{
						uITooltipBuildModeCatalogItem.Hide();
					}
					break;
				}
				case ColliderType.Molding:
				{
					MoldingObject component2 = raycastGameObject.GetComponent<MoldingObject>();
					MoldingElement moldingByGUID = Settings.Get<Moldings>().GetMoldingByGUID(component2.Data.MoldingSettingGUID);
					Color[] colors = component2.Data.Colors;
					uITooltipBuildModeCatalogItem.Show(screenPosition, BuildModeTooltipTypes.Molding, new UITooltipBuildModeCatalogData
					{
						Molding = moldingByGUID,
						ColorsForThumbnail = colors
					});
					break;
				}
				default:
					uITooltipBuildModeCatalogItem.Hide();
					break;
				}
			}
		}
		else
		{
			UI.Get<UITooltipBuildModeCatalogItem>(playerIndex).Hide();
		}
		if (!PlayerManager.Instance.GetHybridPlayer(playerIndex).ButtonConfirm.Up || InputManager.Instance.IsPointerOverUI(playerIndex))
		{
			return;
		}
		UI.Get<UITooltipBuildModeCatalogItem>(playerIndex).Hide();
		if (!(raycastGameObject != null))
		{
			return;
		}
		switch (currentObjectRaycastMeshColliderType)
		{
		case ColliderType.Wall:
			if (raycastGameObject.GetComponent<SegmentWallSectionRenderer>().WallSide == WallVerticalSectionPartSides.Fence)
			{
				PipetteFence(raycastGameObject, playerIndex);
			}
			else
			{
				PipetteWall(raycastGameObject, playerIndex);
			}
			break;
		case ColliderType.Floor:
			PipetteFloor(raycastGameObject, playerIndex);
			break;
		case ColliderType.Object:
			PipetteItem(raycastGameObject, playerIndex);
			player.State = GameStates.BuildMode;
			break;
		case ColliderType.Molding:
			PipetteMolding(raycastGameObject, playerIndex);
			player.State = GameStates.Molding;
			break;
		}
		if (currentObjectRaycastMeshColliderType != ColliderType.Object && currentObjectRaycastMeshColliderType != ColliderType.Terrain)
		{
			Settings.Get<Audio>().BuildMode.AudioBuildMiscToolPippete.Play();
		}
	}

	private void PipetteMolding(GameObject hitObject, int playerIndex)
	{
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(playerIndex);
		MoldingObject component = hitObject.GetComponent<MoldingObject>();
		uIBuildModeCatalog.SetPipetteInfoForMolding(component.Data.MoldingSettingGUID, component.Data.Colors);
	}

	private void PipetteItem(GameObject hitObject, int playerIndex)
	{
		ItemObjectRoot component = hitObject.GetComponent<ItemObjectRoot>();
		SystemManager.Instance.RegisterMessage(new MessageDuplicateItem
		{
			ItemToDuplicateOverride = component,
			PlayerIndex = playerIndex,
			NeedToConsumeMouseUp = false
		});
		UI.Get<UIBuildModeCatalog>(playerIndex).SetPipetteInfoForItem(component.CatalogueGUID);
	}

	private void PipetteFence(GameObject hitObject, int playerIndex)
	{
		SegmentWallSectionObject wallSection = hitObject.GetComponent<SegmentWallSectionRenderer>().WallSection;
		UI.Get<UIBuildModeCatalog>(playerIndex).SetPipetteInfoForFences(wallSection.FenceGUID, wallSection.FenceColors);
	}

	private void PipetteWall(GameObject hitObject, int playerIndex)
	{
		SegmentWallSectionRenderer component = hitObject.GetComponent<SegmentWallSectionRenderer>();
		WallVerticalSectionPartSides wallSide = component.WallSide;
		if (wallSide != WallVerticalSectionPartSides.Top)
		{
			UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(playerIndex);
			SegmentWallSectionObject wallSection = component.WallSection;
			Color[] colors = ((wallSide == WallVerticalSectionPartSides.SideA) ? wallSection.ColorsSideA : wallSection.ColorsSideB);
			if (wallSide == WallVerticalSectionPartSides.SideA)
			{
				uIBuildModeCatalog.SetPipetteInfoForPainting(wallSection.SurfaceSideAGUID, colors, PaintCategory.Walls);
			}
			else
			{
				uIBuildModeCatalog.SetPipetteInfoForPainting(wallSection.SurfaceSideBGUID, colors, PaintCategory.Walls);
			}
		}
	}

	private void PipetteFloor(GameObject hitObject, int playerIndex)
	{
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(playerIndex);
		ZoneWallPlatformRenderer component = hitObject.GetComponent<ZoneWallPlatformRenderer>();
		uIBuildModeCatalog.SetPipetteInfoForPainting(component.WallZonePlatform.SurfaceGUID, component.WallZonePlatform.Colors, PaintCategory.Floors);
	}
}
