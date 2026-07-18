using Setting;
using UnityEngine;

public class StartRaiseSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down || InputManager.Instance.IsPointerOverUI(playerIndex))
		{
			return;
		}
		var (raycastHit, _, gameObject) = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(playerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true);
		if (gameObject == null)
		{
			return;
		}
		RaiseWallWidget component = gameObject.GetComponent<RaiseWallWidget>();
		if (component == null)
		{
			return;
		}
		SegmentObject segment = component.Segment;
		if (segment == null)
		{
			return;
		}
		Vector3 position = segment.NodeA.Position;
		Vector3 position2 = segment.NodeB.Position;
		HybridReferences instance = HybridReferences.Instance;
		SegmentRaisePreviewWidget segmentRaisePreviewWidget = WidgetManager.Instance.CreateWidget<SegmentRaisePreviewWidget>(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentRaisePreview.GUID, "SegmentRaisePreview");
		segmentRaisePreviewWidget.PositionA = position;
		segmentRaisePreviewWidget.PositionB = position2;
		segmentRaisePreviewWidget.SegmentToRaise = segment;
		if (Settings.Get<Widgets>().WidgetSegmentRaisePreview.IsVisible)
		{
			segmentRaisePreviewWidget.MeshFilter.mesh = instance.WallSegmentMesh;
			segmentRaisePreviewWidget.MeshRenderer.material = instance.SegmentPreviewMaterial;
		}
		segmentRaisePreviewWidget.PlanePosition = raycastHit.point;
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			if (segmentsInOwnLot.SegmentType != SegmentTypes.Wall || segmentsInOwnLot.Layer != segment.Layer || segmentsInOwnLot.Cluster != segment.Cluster || !segmentsInOwnLot.gameObject.activeInHierarchy)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection in (segmentsInOwnLot as SegmentWallObject).WallSections)
			{
				segmentRaisePreviewWidget.HeightMinimum = Mathf.Max(segmentRaisePreviewWidget.HeightMinimum, wallSection.StartHeight);
			}
		}
	}
}
