using Setting;
using Unity.Mathematics;
using UnityEngine;

public class StartMoveSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down || InputManager.Instance.IsPointerOverUI(playerIndex))
		{
			return;
		}
		GameObject item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(playerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true).gameObject;
		if (item == null)
		{
			return;
		}
		MoveWallWidget component = item.GetComponent<MoveWallWidget>();
		if (component == null)
		{
			return;
		}
		SegmentObject segment = component.Segment;
		if (segment == null)
		{
			return;
		}
		Widgets widgets = Settings.Get<Widgets>();
		Vector3 position = segment.NodeA.Position;
		Vector3 position2 = segment.NodeB.Position;
		HybridReferences instance = HybridReferences.Instance;
		Vector3 vector = Vector3.Lerp(position, position2, 0.5f);
		float3 xZPlanePosition = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, 0uL);
		Vector3 vector2 = position2 - position;
		Vector3 vector3 = MathService.GetClosestPointOnInfiniteLine(direction: new Vector3(vector2.z, 0f, 0f - vector2.x), origin: vector, point: xZPlanePosition);
		SegmentMovePreviewWidget segmentMovePreviewWidget = WidgetManager.Instance.CreateWidget<SegmentMovePreviewWidget>(player.PlayerIndex, widgets.WidgetSegmentMovePreview.GUID, "SegmentMovePreview");
		segmentMovePreviewWidget.PositionA = position;
		segmentMovePreviewWidget.PositionB = position2;
		segmentMovePreviewWidget.SegmentToMove = segment;
		segmentMovePreviewWidget.DragOffset = vector3 - vector;
		if (widgets.WidgetSegmentMovePreview.IsVisible)
		{
			segmentMovePreviewWidget.MeshFilter.mesh = instance.WallSegmentMesh;
			segmentMovePreviewWidget.MeshRenderer.material = instance.SegmentPreviewMaterial;
			segmentMovePreviewWidget.OriginalColor = instance.SegmentPreviewMaterial.color;
		}
		for (int i = 0; i < 2; i++)
		{
			SegmentMovePreviewSideWidget segmentMovePreviewSideWidget = WidgetManager.Instance.CreateWidget<SegmentMovePreviewSideWidget>(player.PlayerIndex, widgets.WidgetSegmentSidePreview.GUID, "SegmentMoveSidePreview" + i);
			segmentMovePreviewSideWidget.IsNodeA = i == 0;
			segmentMovePreviewSideWidget.PositionA = position;
			segmentMovePreviewSideWidget.PositionB = position2;
			if (widgets.WidgetSegmentSidePreview.IsVisible)
			{
				segmentMovePreviewSideWidget.MeshFilter.mesh = instance.WallSegmentMesh;
				segmentMovePreviewSideWidget.MeshRenderer.material = instance.SegmentPreviewMaterial;
				segmentMovePreviewSideWidget.OriginalColor = instance.SegmentPreviewMaterial.color;
			}
		}
	}
}
