using Setting;
using UnityEngine;

public class StartMovePlatform : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		if (!PlayerManager.Instance.GetHybridPlayer(playerIndex).ButtonConfirm.Down || InputManager.Instance.IsPointerOverUI(playerIndex))
		{
			return;
		}
		WidgetVisual widget = WidgetManager.Instance.GetWidget(playerIndex, Settings.Get<Widgets>().WidgetMoveUpDown.GUID);
		if (widget == null)
		{
			return;
		}
		(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(playerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true);
		var (raycastHit, _, _) = tuple;
		if (tuple.gameObject != widget.gameObject)
		{
			return;
		}
		ZoneWallPlatformObject platformSelected = player.PlatformSelected;
		ZoneWallObject wallZone = platformSelected.WallZone;
		Wall wall = Settings.Get<Wall>();
		int wallHeight = WallHeightManager.Instance.GetWallHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		int floorHeight = WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		if (wallHeight == wall.MinHeightSteps)
		{
			return;
		}
		int num = floorHeight;
		foreach (ZoneWallPlatformObject platform in wallZone.Platforms)
		{
			if (platformSelected.Height > platform.Height && floorHeight + platform.Height > num)
			{
				num = floorHeight + platform.Height;
			}
		}
		int num2 = floorHeight + wallHeight;
		if (num2 - num >= 2)
		{
			player.PlatformInPlacement = new PlatformInPlacement
			{
				Platform = platformSelected,
				HeightMin = num,
				HeightMax = num2,
				PlanePosition = raycastHit.point,
				StartingHeight = platformSelected.transform.position.y
			};
		}
	}
}
