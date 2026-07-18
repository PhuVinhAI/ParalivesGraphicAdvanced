using Setting;
using UnityEngine;

public class StartNewPlatform : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		if (!PlayerManager.Instance.GetHybridPlayer(playerIndex).ButtonConfirm.Down)
		{
			return;
		}
		WidgetVisual widget = WidgetManager.Instance.GetWidget(playerIndex, Settings.Get<Widgets>().WidgetAdd.GUID);
		if (widget == null)
		{
			return;
		}
		(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(playerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true);
		var (raycastHit, _, _) = tuple;
		if (!(tuple.gameObject == widget.gameObject))
		{
			return;
		}
		ZoneWallPlatformObject platformSelected = player.PlatformSelected;
		ZoneWallObject wallZone = platformSelected.WallZone;
		Wall wall = Settings.Get<Wall>();
		float stepHeight = wall.StepHeight;
		HybridReferences instance = HybridReferences.Instance;
		Mesh mesh = platformSelected.TopRenderer.MeshFilter.mesh;
		int wallHeight = WallHeightManager.Instance.GetWallHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		int floorHeight = WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		if (wallHeight != wall.MinHeightSteps)
		{
			float num = platformSelected.transform.position.y / stepHeight;
			int num2 = floorHeight + wallHeight;
			if (!((float)num2 - num < 2f))
			{
				PlatformPreviewWidget platformPreviewWidget = WidgetManager.Instance.CreateWidget<PlatformPreviewWidget>(playerIndex, Settings.Get<Widgets>().WidgetPlatformPreview.GUID, "NewPlatformPreview");
				platformPreviewWidget.Transform.position = player.PlatformSelected.WallZone.Position;
				platformPreviewWidget.Platform = platformSelected;
				platformPreviewWidget.HeightMin = num;
				platformPreviewWidget.HeightMax = num2;
				platformPreviewWidget.PlanePosition = raycastHit.point;
				platformPreviewWidget.StartingHeight = platformSelected.transform.position.y;
				platformPreviewWidget.MeshFilter.mesh = mesh;
				platformPreviewWidget.MeshRenderer.material = instance.SegmentPreviewMaterial;
			}
		}
	}
}
