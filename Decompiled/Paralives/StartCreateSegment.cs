using Setting;
using UnityEngine;

public class StartCreateSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.StartNewSegmentNextFrame)
		{
			player.StartNewSegment = true;
			player.NodeCursor.StickToNode = player.StickToNodeNextFrame;
			player.StartNewSegmentNextFrame = false;
			player.StickToNodeNextFrame = null;
		}
		else
		{
			if (player.State != GameStates.PlaceSegment || !player.PlayerActionsAreAllowed || (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down && !player.StartNewSegment) || InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
			{
				return;
			}
			if (player.HasJustStartedSegmentPlacingFromPipetteMode && PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down)
			{
				player.HasJustStartedSegmentPlacingFromPipetteMode = false;
			}
			else
			{
				if (player.NodeInPlacement != null)
				{
					return;
				}
				bool num = player.NodeCursor != null;
				Wall wall = Settings.Get<Wall>();
				Widgets widgets = Settings.Get<Widgets>();
				WidgetProfile widgetNodeCursor = widgets.WidgetNodeCursor;
				int num2 = wall.DefaultThickness;
				if (!num)
				{
					return;
				}
				player.StartNewSegment = false;
				NodeCursorData nodeCursor = player.NodeCursor;
				nodeCursor.CanPlaySnapAudio = false;
				NodeObject stickToNode = nodeCursor.StickToNode;
				SegmentObject stickToSegment = nodeCursor.StickToSegment;
				int num3 = nodeCursor.StickToCluster;
				Vector3 position = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetNodeCursor.GUID).transform.position;
				Vector3 vector = new Vector3(position.x, 0f, position.z);
				if (player.CurrentSegmentType == SegmentTypes.LotPerimeter)
				{
					vector.y = 0.02f;
				}
				HybridReferences instance = HybridReferences.Instance;
				bool flag = stickToNode != null;
				NodeObject nodeObject = null;
				int num4 = player.CurrentFullWallHeight;
				player.SegmentBeingSplit = null;
				if (stickToNode != null)
				{
					foreach (SegmentObject connectedSegment in stickToNode.ConnectedSegments)
					{
						if (num2 == wall.DefaultThickness && connectedSegment.SegmentType == SegmentTypes.Wall)
						{
							num2 = (connectedSegment as SegmentWallObject).Thickness;
						}
					}
				}
				int num5 = 0;
				ulong num6 = 0uL;
				if (flag)
				{
					nodeObject = stickToNode;
					if (nodeObject.Cluster != -1)
					{
						num3 = nodeObject.Cluster;
					}
					num5 = nodeObject.PlacedAtHeight;
					player.ExistingStartNode = stickToNode;
					num6 = nodeObject.LotPlacedOnGUID;
				}
				else
				{
					var (flag2, num7) = ZoneManager.Instance.GetNodeCursorLotPerimeterOfHousehold(vector, player.PreviousNodeCursotLotGUID);
					if (player.LotBuiltOnAnywhere != 0L)
					{
						num7 = player.LotBuiltOnAnywhere;
						flag2 = true;
					}
					player.PreviousNodeCursotLotGUID = num7;
					num6 = num7;
					if (player.CurrentSegmentType == SegmentTypes.Wall && !flag2)
					{
						UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_BuildLotRestriction"), vector);
						return;
					}
					nodeObject = NodeManager.Instance.CreateNodeObject(player.CurrentSegmentType, player.CurrentHoveredFloorLayer);
					NodeManager.Instance.NodesInPlacement.AddUnique(nodeObject);
					nodeObject.LotPlacedOnGUID = num7;
					nodeObject.InstanceID = InstanceIDManager.Get();
					nodeObject.Position = vector;
					nodeObject.PlacementTime = Time.unscaledTime;
					player.ExistingStartNode = nodeObject;
					if (stickToSegment != null)
					{
						if (stickToSegment.Cluster != -1)
						{
							num3 = stickToSegment.Cluster;
						}
						if (stickToSegment.SegmentType == SegmentTypes.Wall)
						{
							num2 = (stickToSegment as SegmentWallObject).Thickness;
						}
						nodeObject.NodeEditSplitStartSegment = stickToSegment;
						player.SegmentBeingSplit = stickToSegment;
						num5 = stickToSegment.PlacedAtHeight;
					}
				}
				nodeObject.IsSnappable = true;
				nodeObject.PlacementPlayer = player.PlayerIndex;
				if (num3 != -1)
				{
					num4 = WallHeightManager.Instance.GetWallHeight(num6, num3, player.CurrentHoveredFloorLayer);
				}
				if (num5 == 0)
				{
					num5 = Mathf.RoundToInt(position.y / wall.StepHeight);
				}
				if (player.CurrentWallHeightType == WallHeightType.HalfWall)
				{
					player.CurrentHalfWallHeight = Mathf.Clamp(player.CurrentHalfWallHeight, wall.MinHeightSteps, num4 - 1);
				}
				NodeObject nodeObject2 = NodeManager.Instance.CreateNodeObject(player.CurrentSegmentType, player.CurrentHoveredFloorLayer);
				NodeManager.Instance.NodesInPlacement.AddUnique(nodeObject2);
				nodeObject2.InstanceID = InstanceIDManager.Get();
				nodeObject2.LotPlacedOnGUID = num6;
				nodeObject2.Position = vector;
				nodeObject2.PlacementTime = Time.unscaledTime;
				nodeObject2.StickToNode = null;
				nodeObject2.PlacementPlayer = player.PlayerIndex;
				player.NodeInPlacement = nodeObject2;
				SegmentObject segmentObject = SegmentManager.Instance.CreateSegmentObject(player, num4, num3, num2);
				SegmentManager.Instance.AllSegments.Add(segmentObject);
				SegmentManager.Instance.AddLotSegment(num6, segmentObject);
				segmentObject.LotPlacedOnGUID = num6;
				segmentObject.NodeA = nodeObject;
				segmentObject.NodeB = nodeObject2;
				segmentObject.InstanceID = InstanceIDManager.Get();
				segmentObject.Position = nodeObject.Position;
				segmentObject.PlacementPlayer = player.PlayerIndex;
				segmentObject.PlacementTime = Time.unscaledTime;
				segmentObject.PlacedAtHeight = num5;
				player.SegmentInPlacement = segmentObject;
				player.NodeAngleSnaps.Add(new NodeAngleSnaps
				{
					StartNode = nodeObject
				});
				if (flag || stickToSegment != null)
				{
					WidgetProfile widgetAngleCurve = widgets.WidgetAngleCurve;
					NodeAngleWidget nodeAngleWidget = WidgetManager.Instance.CreateWidget<NodeAngleWidget>(player.PlayerIndex, widgetAngleCurve.GUID, "AngleWidget");
					nodeAngleWidget.Transform.localScale = widgetAngleCurve.WidgetVisuals[0].Scale;
					nodeAngleWidget.Transform.localPosition = vector + new Vector3(0f, 0.011f, 0f);
					nodeAngleWidget.TextID = -1;
					nodeAngleWidget.StartNode = nodeObject;
					nodeAngleWidget.IsSegmentWidget = true;
					if (widgetAngleCurve.IsVisible)
					{
						nodeAngleWidget.MeshRenderer.sharedMaterial = instance.SegmentAngleWidgetMaterial;
						nodeAngleWidget.MeshFilter.mesh = instance.SegmentAngleWidgetMesh;
					}
				}
				WidgetProfile widgetMeasuringLine = widgets.WidgetMeasuringLine;
				if (widgetMeasuringLine.IsVisible)
				{
					MeasuringLineWidget measuringLineWidget = WidgetManager.Instance.CreateWidget<MeasuringLineWidget>(player.PlayerIndex, widgetMeasuringLine.GUID, "Measuring Line");
					measuringLineWidget.Transform.position = Vector3.zero;
					measuringLineWidget.TextID = -1;
					measuringLineWidget.Segment = segmentObject;
					measuringLineWidget.LastLength = 0f;
					measuringLineWidget.LastLengthTickAudio = 0f;
					measuringLineWidget.MeshRenderer.sharedMaterial = instance.MeasuringLineMaterial;
				}
				player.IsDoingCancelableAction = true;
			}
		}
	}
}
