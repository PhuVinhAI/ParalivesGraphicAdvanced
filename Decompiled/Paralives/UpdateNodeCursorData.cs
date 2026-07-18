using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateNodeCursorData
{
	public WidgetVisual NodeCursorWidget;

	public bool WasSnappedToNodeOrSegment;

	public float ClampedDistance = -1f;

	public NodeObject FirstSegmentPoint;

	public GameObject FirstSegmentConnectedToPoint;

	public Vector3 FirstPointPosition = Vector3.zero;

	public ulong FirstPointLotGUID;

	public ulong LotGUID;

	public AssetLot LotData;

	public Vector3 RealFirstPointPosition = Vector3.zero;

	public Bounds SegmentBounds;

	public int CurrentFloorLayer;

	public int CurrentFloorCluster;

	public ulong CurrentLotGUID;

	public Vector3 CursorPosition;

	public Vector3 OldCursorPosition;

	public bool IsCurvedSegment;

	public NodeObject SnapAngleOriginNode;

	public bool MergeWithStickedNode;

	public Vector3 SnapAngleOriginPosition = Vector3.zero;

	public Vector3 SnapDirection = Vector3.zero;

	public bool PreviewWidgetFound;

	public Vector3 PreviewWidgetPosition = Vector3.zero;

	public NodeObject SnappedNode;

	public NodeObject SnappedNodeBelow;

	public int SnappedCluster = -1;

	public Vector3 ClosestSegmentPointA = Vector3.zero;

	public Vector3 ClosestSegmentPointB = Vector3.zero;

	public SegmentObject SnappedSegment;

	public SegmentObject SnappedSegmentOnAnotherFloor;

	public List<(Vector3, Vector3)> ExtensionLines = new List<(Vector3, Vector3)>();

	public Vector3 ClosestSegmentPosition = Vector3.zero;

	public int WidgetIndex = -1;

	public List<(Vector3, Vector3)> UsedExtensionLines = new List<(Vector3, Vector3)>();

	public bool KeepAngleWidget;

	public NodeAngleWidget NodeAngleWidget;

	public Vector3 ClosestPointOnSegmentA = Vector3.zero;

	public Vector3 ClosestPointOnSegmentB = Vector3.zero;

	public Vector3 ClosestIntersectionPoint;

	public NodeCursorData NodeCursor;

	public NodeObject StartingPoint;

	public NodeObject StartingNodeBelow;

	public float CameraDistance;

	public List<WidgetVisual> AngleCurveWidgets;

	public float ClosestNodeDistance;

	public Vector3 ClosestNodePosition;

	public bool IsSnappedToAngle;

	public Vector3 AngleSnapDirection;

	public SegmentTypes CurrentSegmentType;

	public bool SnappedToGrid;

	public Vector2 CameraLookAtPosition;

	public Vector3 GridSegmentSnapPosition;

	public NodeSegment NodeSegmentSettings;

	public Widgets WidgetSettings;

	public Audio AudioSettings;

	public Wall WallSettings;

	public WallPlacementGrid WallPlacementGridSettings;

	public Gameplay GameplaySettings;

	public UpdateNodeCursorData(Player player)
	{
		Widgets widgets = Settings.Get<Widgets>();
		Wall wall = Settings.Get<Wall>();
		ulong gUID = widgets.WidgetNodeCursor.GUID;
		NodeCursorWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, gUID);
		(int, ulong, int) hoveredLayerLotAndCluster = GetHoveredLayerLotAndCluster(player, InputManager.Instance.GetCursorPosition(player.PlayerIndex), wall);
		CurrentFloorLayer = hoveredLayerLotAndCluster.Item1;
		CurrentLotGUID = hoveredLayerLotAndCluster.Item2;
		CurrentFloorCluster = hoveredLayerLotAndCluster.Item3;
		CursorPosition = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, InputManager.Instance.GetCursorPosition(player.PlayerIndex), CurrentLotGUID, CurrentFloorLayer, CurrentFloorCluster);
		if (CurrentFloorCluster == -1)
		{
			if (player.SegmentInPlacement != null)
			{
				CursorPosition = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, InputManager.Instance.GetCursorPosition(player.PlayerIndex), new Vector3(0f, (float)player.SegmentInPlacement.PlacedAtHeight * wall.StepHeight, 0f), CurrentLotGUID, CurrentFloorLayer, CurrentFloorCluster);
			}
			else
			{
				(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.ScreenCastAndGoThroughTerrain(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: true);
				var (raycastHit, _, _) = tuple;
				if (tuple.type == ColliderType.Terrain)
				{
					Vector3 point = raycastHit.point;
					point.y = (float)Mathf.RoundToInt(point.y / wall.StepHeight) * wall.StepHeight;
					CursorPosition = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, InputManager.Instance.GetCursorPosition(player.PlayerIndex), point, CurrentLotGUID, CurrentFloorLayer, CurrentFloorCluster);
				}
			}
		}
		OldCursorPosition = CursorPosition;
		FillFirstPointData(player);
		FirstPointPosition.y = CursorPosition.y;
		if (player.LotBuiltOnAnywhere != 0L)
		{
			LotGUID = player.LotBuiltOnAnywhere;
		}
		else if (player.SegmentInPlacement != null)
		{
			LotGUID = player.SegmentInPlacement.LotPlacedOnGUID;
		}
		else
		{
			LotGUID = ZoneManager.Instance.GetNodeCursorLotPerimeterOfHousehold(CursorPosition, player.PreviousNodeCursotLotGUID).Item2;
		}
		player.PreviousNodeCursotLotGUID = LotGUID;
		if (player.CurrentSegmentType == SegmentTypes.Wall)
		{
			if (player.PreviousLotData == null || player.PreviousLotData.GUID != LotGUID)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(LotGUID);
				player.PreviousLotData = lotByGUID;
			}
			LotData = player.PreviousLotData;
		}
		ClosestIntersectionPoint = CursorPosition;
		NodeCursor = player.NodeCursor;
		StartingPoint = FirstSegmentPoint;
		HybridCameraFree freeCamera = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).HybridCamera.FreeCamera;
		CameraDistance = freeCamera.Distance;
		AngleCurveWidgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgets.WidgetAngleCurve.GUID);
		NodeSegmentSettings = Settings.Get<NodeSegment>();
		CurrentSegmentType = player.CurrentSegmentType;
		CameraLookAtPosition = new Vector2(freeCamera.LookTarget.position.x, freeCamera.LookTarget.position.z);
	}

	private (int, ulong, int) GetHoveredLayerLotAndCluster(Player player, Vector3 playerCursorPosition, Wall wallSetting)
	{
		(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.ScreenCast(playerCursorPosition, includeTerrain: false, includeFloor: true, includeWalls: true);
		RaycastHit item = tuple.hit;
		ColliderType item2 = tuple.type;
		GameObject item3 = tuple.gameObject;
		int num = 0;
		int item4 = -1;
		ulong num2 = 0uL;
		if (item3 != null)
		{
			int a = 0;
			switch (item2)
			{
			case ColliderType.Wall:
				if (player.SegmentInPlacement == null || player.SegmentInPlacement.gameObject != item3)
				{
					SegmentWallSectionRenderer component = item3.GetComponent<SegmentWallSectionRenderer>();
					Vector3 vector = component.transform.InverseTransformPoint(item.point);
					SegmentWallObject wall = component.WallSection.Wall;
					float num3 = (float)(component.WallSection.EndHeight - component.WallSection.StartHeight) * wallSetting.StepHeight;
					a = ((!(vector.y / num3 > wallSetting.AboveFloorRatio) || component.WallSection.IsFence) ? wall.Layer : (wall.Layer + 1));
					item4 = wall.Cluster;
					num2 = wall.LotPlacedOnGUID;
				}
				break;
			case ColliderType.Floor:
			{
				ZoneWallPlatformObject wallZonePlatform = item3.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
				a = wallZonePlatform.WallZone.Layer + 1;
				item4 = wallZonePlatform.WallZone.Cluster;
				num2 = wallZonePlatform.WallZone.LotPlacedOnGUID;
				break;
			}
			}
			num = Mathf.Min(a, player.GetLotLayer(num2));
		}
		if (player.SegmentInPlacement != null)
		{
			num = player.SegmentInPlacement.Layer;
			if (player.SegmentInPlacement.Cluster != -1)
			{
				item4 = player.SegmentInPlacement.Cluster;
			}
			num2 = player.SegmentInPlacement.LotPlacedOnGUID;
		}
		player.CurrentHoveredFloorLayer = num;
		return (num, num2, item4);
	}

	private void FillFirstPointData(Player player)
	{
		NodeObject nodeObject = ((player.ExistingStartNode != null) ? player.ExistingStartNode : ((player.NodeInPlacement != null) ? player.NodeInPlacement : null));
		if (nodeObject != null)
		{
			FirstSegmentPoint = nodeObject;
			FirstPointPosition = nodeObject.Position;
			FirstPointLotGUID = nodeObject.LotPlacedOnGUID;
			FirstSegmentConnectedToPoint = ((nodeObject.NodeEditSplitStartSegment == null) ? null : nodeObject.NodeEditSplitStartSegment.gameObject);
			CurrentFloorLayer = nodeObject.Layer;
		}
		RealFirstPointPosition = FirstPointPosition;
		if (player.SegmentInPlacement != null)
		{
			if (player.SegmentInPlacement.SegmentType == SegmentTypes.Wall && player.SegmentInPlacement.IsCurved)
			{
				IsCurvedSegment = true;
				FirstPointPosition += player.SegmentInPlacement.CurveControlPoint;
			}
			SegmentBounds = player.SegmentInPlacement.GetBounds();
			CurrentFloorLayer = player.SegmentInPlacement.Layer;
		}
	}
}
