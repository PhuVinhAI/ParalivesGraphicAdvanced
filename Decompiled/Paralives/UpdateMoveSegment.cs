using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateMoveSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		Widgets widgets = Settings.Get<Widgets>();
		SegmentMovePreviewWidget segmentMovePreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgets.WidgetSegmentMovePreview.GUID) as SegmentMovePreviewWidget;
		if (segmentMovePreviewWidget == null || segmentMovePreviewWidget.SegmentToMove == null)
		{
			return;
		}
		List<(Vector3, Vector3)> list = new List<(Vector3, Vector3)>();
		Wall wall = Settings.Get<Wall>();
		float num = 0.1f;
		float z = 0.1f;
		SegmentObject segmentToMove = segmentMovePreviewWidget.SegmentToMove;
		bool num2 = segmentToMove.SegmentType == SegmentTypes.Wall;
		Vector3 positionA = segmentMovePreviewWidget.PositionA;
		Vector3 positionB = segmentMovePreviewWidget.PositionB;
		list.Add((positionA, positionB));
		if (num2)
		{
			SegmentWallObject segmentWallObject = segmentToMove as SegmentWallObject;
			num = (float)segmentWallObject.Height * wall.StepHeight;
			z = (float)segmentWallObject.Thickness * 1.1f * wall.ThicknessUnits;
			positionA.y = (positionB.y = (float)WallHeightManager.Instance.GetFloorHeight(segmentWallObject.LotPlacedOnGUID, segmentWallObject.Cluster, segmentWallObject.Layer) * wall.StepHeight);
		}
		segmentMovePreviewWidget.Transform.localScale = new Vector3(Vector3.Distance(positionA, positionB), num, z);
		segmentMovePreviewWidget.Transform.rotation = Quaternion.LookRotation(positionB - positionA, new Vector3(0f, 1f, 0f)) * Quaternion.Euler(0f, 90f, 0f);
		Vector3 vector = Vector3.Lerp(positionA, positionB, 0.5f) + new Vector3(0f, num * 0.5f, 0f);
		float3 xZPlanePosition = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, 0uL);
		Vector3 direction = positionB - positionA;
		Vector3 vector2 = new Vector3(direction.z, 0f, 0f - direction.x);
		Vector3 vector3 = (Vector3)MathService.GetClosestPointOnInfiniteLine(vector, vector2, xZPlanePosition) - segmentMovePreviewWidget.DragOffset;
		float snapDistanceMoveSegment = Settings.Get<NodeSegment>().SnapDistanceMoveSegment;
		bool flag = false;
		if (Settings.Get<Gameplay>().UsesWallGrid && !InputManager.Alt)
		{
			AssetLotGridData gridData = LotManager.Instance.GetLotByGUID(segmentToMove.LotPlacedOnGUID).GetGridData();
			float num3 = gridData.CellDimension;
			Vector2 gridOffset = gridData.OffsetFromOrigin;
			float rotation = gridData.Rotation;
			float num4 = rotation;
			Vector2 p = new Vector2(segmentToMove.NodeA.Position.x, segmentToMove.NodeA.Position.z);
			Vector2 p2 = new Vector2(segmentToMove.NodeB.Position.x, segmentToMove.NodeB.Position.z);
			float num5 = Mathf.Abs((0f - MathService.GetAngleBetweenTwoVectors(p, p2, Vector2.zero, new Vector2(0f, 1f))) % 90f - num4 % 90f) % 90f;
			if (num5 <= 0.001f || num5 >= 89.999f)
			{
				flag = true;
				if (InputManager.Shift)
				{
					num3 *= Settings.Get<WallPlacementGrid>().ShiftCellDimensionMultiplier;
				}
				HybridCameraFree freeCamera = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).HybridCamera.FreeCamera;
				float distance = freeCamera.Distance;
				Vector2 cameraPosition = new Vector2(freeCamera.LookTarget.position.x, freeCamera.LookTarget.position.z);
				if (player.ShowUI && num3 > 0f)
				{
					player.ShowGrid(distance, cameraPosition, num3, rotation, gridOffset);
				}
				Vector3 vector4 = MathService.GetClosestPointOnInfiniteLine(point: new Vector3(gridOffset.x, vector3.y, gridOffset.y), origin: vector, direction: vector2);
				float num6 = Vector3.Distance(vector3, vector4);
				float num7 = (float)Mathf.RoundToInt(num6 / num3) * num3;
				float num8 = num6 % num3;
				if (num8 < num3 / 2f || num3 - num8 < num3 / 2f)
				{
					Vector3 vector5 = vector4 + vector2.normalized * num7;
					Vector3 vector6 = vector4 - vector2.normalized * num7;
					vector3 = ((Vector3.Distance(vector3, vector5) > Vector3.Distance(vector3, vector6)) ? vector6 : vector5);
				}
			}
		}
		if (!flag && Vector3.Distance(vector, vector3) < snapDistanceMoveSegment)
		{
			vector3 = vector;
		}
		segmentMovePreviewWidget.SegmentMoveClamps.Clear();
		List<ZoneObject> zonesInOwnLots = ZoneManager.Instance.GetZonesInOwnLots();
		bool foundSegmentInAtLeastOneZone = false;
		foreach (ZoneObject item in zonesInOwnLots)
		{
			if (item.IsGlobal || item.SegmentType != segmentToMove.SegmentType || item.Layer != segmentToMove.Layer)
			{
				continue;
			}
			bool flag2 = false;
			foreach (ZoneSegment segment in item.Segments)
			{
				if (segment.Segment == segmentToMove)
				{
					flag2 = true;
					foundSegmentInAtLeastOneZone = true;
					break;
				}
			}
			if (!flag2)
			{
				continue;
			}
			foreach (ZoneSegment segment2 in item.Segments)
			{
				vector3 = CheckForSegmentMerge(item, segmentToMove, segment2.Segment, direction, num, vector3, vector, snapDistanceMoveSegment, segmentMovePreviewWidget);
			}
			foreach (ZoneSegment segment3 in item.Segments)
			{
				vector3 = CheckForInsideNodeClamp(segmentToMove, segment3.Segment, num, vector3, vector, snapDistanceMoveSegment, segmentMovePreviewWidget);
			}
		}
		List<SegmentObject> segmentsInOwnLots = SegmentManager.Instance.GetSegmentsInOwnLots();
		List<SegmentObject> list2 = new List<SegmentObject>();
		foreach (SegmentObject item2 in segmentsInOwnLots)
		{
			if (item2.SegmentType == segmentToMove.SegmentType && item2.InstanceID != segmentToMove.InstanceID && item2.Cluster == segmentToMove.Cluster && item2.Layer == segmentToMove.Layer)
			{
				list2.Add(item2);
			}
		}
		bool flag3 = CheckIfNeedsSidePreviews(segmentToMove.NodeA, segmentMovePreviewWidget, list2, foundSegmentInAtLeastOneZone);
		bool flag4 = CheckIfNeedsSidePreviews(segmentToMove.NodeB, segmentMovePreviewWidget, list2, foundSegmentInAtLeastOneZone);
		vector3 = CheckForOutsideNodeClamp(segmentToMove, num, vector3, vector, snapDistanceMoveSegment, segmentMovePreviewWidget);
		segmentMovePreviewWidget.Transform.localPosition = vector3;
		Vector3 vector7 = (segmentMovePreviewWidget.ExpansionVector = vector3 - vector);
		segmentMovePreviewWidget.PotentiallyWillExtrude = flag3 || flag4;
		CheckForSplitSegments(segmentToMove, segmentMovePreviewWidget, list2);
		bool flag5 = false;
		if (Vector3.Distance(Vector3.zero, vector7) > 0.01f)
		{
			flag5 = !IsSegmentStillInLot(segmentToMove, vector7);
			if (!flag5)
			{
				flag5 = IntersectsOtherSegment(segmentToMove, segmentToMove.NodeA.Position + vector7, segmentToMove.NodeB.Position + vector7);
			}
			if (!flag5 && flag3)
			{
				flag5 = IntersectsOtherSegment(segmentToMove, segmentToMove.NodeA.Position, segmentToMove.NodeA.Position + vector7);
			}
			if (!flag5 && flag4)
			{
				flag5 = IntersectsOtherSegment(segmentToMove, segmentToMove.NodeB.Position, segmentToMove.NodeB.Position + vector7);
			}
			if (!flag5 && (flag3 || flag4))
			{
				flag5 = ContainsOtherNode(segmentToMove, segmentToMove.NodeA.Position, segmentToMove.NodeB.Position, segmentToMove.NodeB.Position + vector7, segmentToMove.NodeA.Position + vector7);
			}
		}
		if (PlayerManager.Instance.Players[0].LotBuiltOnAnywhere != 0L && PlayerManager.Instance.Players[0].LotBuiltOnAnywhere == segmentToMove.LotPlacedOnGUID)
		{
			flag5 = false;
		}
		segmentMovePreviewWidget.IsPositionIllegal = flag5;
		foreach (SegmentMovePreviewSideWidget widget in WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgets.WidgetSegmentSidePreview.GUID))
		{
			bool flag6 = (widget.IsNodeA ? flag3 : flag4);
			if (flag6)
			{
				Vector3 vector8 = (widget.IsNodeA ? widget.PositionA : widget.PositionB);
				Vector3 vector9 = vector8 + vector7;
				vector8.y = segmentMovePreviewWidget.Transform.localPosition.y;
				vector9.y = segmentMovePreviewWidget.Transform.localPosition.y;
				list.Add((vector8, vector9));
				z = (float)wall.DefaultThickness * 1.1f * wall.ThicknessUnits;
				widget.Transform.localScale = new Vector3(Vector3.Distance(vector8, vector9), num, z);
				if (Vector3.Distance(vector8, vector9) > 0.01f)
				{
					widget.Transform.rotation = Quaternion.LookRotation(vector9 - vector8, new Vector3(0f, 1f, 0f)) * Quaternion.Euler(0f, 90f, 0f);
				}
				widget.Transform.localPosition = Vector3.Lerp(vector8, vector9, 0.5f);
				widget.IsPositionIllegal = flag5;
			}
			widget.ChangeVisibility(flag6);
		}
	}

	private bool ContainsOtherNode(SegmentObject segment, Vector3 point1, Vector3 point2, Vector3 point3, Vector3 point4)
	{
		List<NodeObject> nodesInOwnLots = NodeManager.Instance.GetNodesInOwnLots();
		Vector3[] area = new Vector3[5] { point1, point2, point3, point4, point1 };
		foreach (NodeObject item in nodesInOwnLots)
		{
			if (!(segment.NodeA == item) && !(segment.NodeB == item) && !(item.Position == point1) && !(item.Position == point2) && !(item.Position == point3) && !(item.Position == point4) && item.Layer == segment.Layer && item.gameObject.activeInHierarchy && MathService.PointCollectionContainsPoint(area, item.Position))
			{
				return true;
			}
		}
		return false;
	}

	private bool IntersectsOtherSegment(SegmentObject segment, Vector3 position1, Vector3 position2)
	{
		List<SegmentObject> segmentsInOwnLots = SegmentManager.Instance.GetSegmentsInOwnLots();
		Vector3 normalized = (position1 - position2).normalized;
		position1 -= normalized * 0.001f;
		position2 += normalized * 0.001f;
		foreach (SegmentObject item in segmentsInOwnLots)
		{
			if (item.Layer != segment.Layer || item.InstanceID == segment.InstanceID || !item.gameObject.activeInHierarchy)
			{
				continue;
			}
			Vector3 normalized2 = (item.NodeA.Position - item.NodeB.Position).normalized;
			Vector3 vector = item.NodeA.Position - normalized2 * 0.001f;
			Vector3 vector2 = item.NodeB.Position + normalized2 * 0.001f;
			if (MathService.AreDirectionsParralel(normalized, normalized2))
			{
				if (item.Cluster == segment.Cluster && (Vector3.Distance(position1, vector) <= 0.001f || Vector3.Distance(position1, vector2) <= 0.001f) && (Vector3.Distance(position2, vector) <= 0.001f || Vector3.Distance(position2, vector2) <= 0.001f))
				{
					return false;
				}
				(bool, float3) isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(position1, vector, vector2);
				if (segment.NodeA != item.NodeA && segment.NodeA != item.NodeB && isOnSegmentAndClosestPointOnSegment.Item1 && Vector3.Distance(position1, isOnSegmentAndClosestPointOnSegment.Item2) <= 0.001f)
				{
					return true;
				}
				isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(position2, vector, vector2);
				if (segment.NodeB != item.NodeA && segment.NodeB != item.NodeB && isOnSegmentAndClosestPointOnSegment.Item1 && Vector3.Distance(position2, isOnSegmentAndClosestPointOnSegment.Item2) <= 0.001f)
				{
					return true;
				}
				isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(vector, position1, position2);
				if (segment.NodeA != item.NodeA && segment.NodeB != item.NodeA && isOnSegmentAndClosestPointOnSegment.Item1 && Vector3.Distance(vector, isOnSegmentAndClosestPointOnSegment.Item2) <= 0.001f)
				{
					return true;
				}
				isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(vector2, position1, position2);
				if (segment.NodeA != item.NodeB && segment.NodeA != item.NodeB && isOnSegmentAndClosestPointOnSegment.Item1 && Vector3.Distance(vector2, isOnSegmentAndClosestPointOnSegment.Item2) <= 0.001f)
				{
					return true;
				}
			}
			if (MathService.DoLineSegmentsIntersect(position1, position2, vector, vector2))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsSegmentStillInLot(SegmentObject segment, Vector3 offset)
	{
		Vector3 point = segment.NodeA.Position + offset;
		Vector3 point2 = segment.NodeB.Position + offset;
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
			if (lotPerimeterZoneObject.RealLotGUID != segment.LotPlacedOnGUID)
			{
				continue;
			}
			List<Vector3> list = new List<Vector3>();
			foreach (ZoneSegment segment2 in lotPerimeterZoneObject.Segments)
			{
				list.Add(segment2.FirstNode.Position);
			}
			list.Add(lotPerimeterZoneObject.Segments[0].FirstNode.Position);
			if (!MathService.PointCollectionContainsPoint(list, point))
			{
				return false;
			}
			if (!MathService.PointCollectionContainsPoint(list, point2))
			{
				return false;
			}
		}
		return true;
	}

	private void CheckForSplitSegments(SegmentObject segment, SegmentMovePreviewWidget segmentMovePreview, List<SegmentObject> allSegmentsInCluster)
	{
		SegmentObject item = NeedsToSplit(segment.NodeA.Position + segmentMovePreview.ExpansionVector);
		SegmentObject item2 = NeedsToSplit(segment.NodeB.Position + segmentMovePreview.ExpansionVector);
		segmentMovePreview.SegmentSplitA = (segment: item, node: segment.NodeA);
		segmentMovePreview.SegmentSplitB = (segment: item2, node: segment.NodeB);
		SegmentObject NeedsToSplit(Vector3 position)
		{
			foreach (SegmentObject item3 in allSegmentsInCluster)
			{
				if ((segment.NodeA.ConnectedSegments.Count > 2 || (!(item3.NodeA == segment.NodeA) && !(item3.NodeB == segment.NodeA))) && (segment.NodeB.ConnectedSegments.Count > 2 || (!(item3.NodeA == segment.NodeB) && !(item3.NodeB == segment.NodeB))) && !(Vector3.Distance(position, item3.NodeA.Position) <= 0.001f) && !(Vector3.Distance(position, item3.NodeB.Position) <= 0.001f))
				{
					Vector3 a = MathService.GetIsOnSegmentAndClosestPointOnSegment(position, item3.NodeA.Position, item3.NodeB.Position).closestPointOnSegment;
					if (!(Vector3.Distance(a, item3.NodeA.Position) <= 0.001f) && !(Vector3.Distance(a, item3.NodeB.Position) <= 0.001f) && Vector3.Distance(a, position) <= 0.001f)
					{
						return item3;
					}
				}
			}
			return null;
		}
	}

	private bool CheckIfNeedsSidePreviews(NodeObject node, SegmentMovePreviewWidget segmentMovePreview, List<SegmentObject> allSegmentsInCluster, bool foundSegmentInAtLeastOneZone)
	{
		bool flag = false;
		foreach (SegmentObject connectedSegment in node.ConnectedSegments)
		{
			if (connectedSegment.IsCurved)
			{
				flag = true;
			}
		}
		if (!flag && !foundSegmentInAtLeastOneZone && node.ConnectedSegments.Count == 1)
		{
			return false;
		}
		Vector3 vector = node.Position + segmentMovePreview.ExpansionVector;
		foreach (SegmentObject item in allSegmentsInCluster)
		{
			if (vector == item.NodeA.Position || vector == item.NodeB.Position)
			{
				return false;
			}
			if ((Vector3)MathService.GetIsOnSegmentAndClosestPointOnSegment(vector, item.NodeA.Position, item.NodeB.Position).closestPointOnSegment == vector)
			{
				return false;
			}
		}
		return true;
	}

	private Vector3 CheckForOutsideNodeClamp(SegmentObject segment, float height, Vector3 positionOnLine, Vector3 defaultPosition, float snapDistance, SegmentMovePreviewWidget segmentMovePreview)
	{
		List<SegmentObject> segmentsInOwnLots = SegmentManager.Instance.GetSegmentsInOwnLots();
		List<SegmentObject> allSegmentsInCluster = new List<SegmentObject>();
		foreach (SegmentObject item in segmentsInOwnLots)
		{
			if (item.SegmentType == segment.SegmentType && item.InstanceID != segment.InstanceID && item.Cluster == segment.Cluster && item.Layer == segment.Layer && item.NodeA != segment.NodeA && item.NodeB != segment.NodeA && item.NodeA != segment.NodeB && item.NodeB != segment.NodeB)
			{
				allSegmentsInCluster.Add(item);
			}
		}
		Vector3 vector = NeedsToClamp(segment.NodeA, segmentMovePreview.ExpansionVector);
		Vector3 vector2 = NeedsToClamp(segment.NodeB, segmentMovePreview.ExpansionVector);
		if (!(Vector3.Distance(vector, positionOnLine) < Vector3.Distance(vector2, positionOnLine)))
		{
			return vector2;
		}
		return vector;
		Vector3 NeedsToClamp(NodeObject node, Vector3 direction)
		{
			Vector3 position = node.Position;
			Vector3 vector3 = position + direction;
			foreach (SegmentObject item2 in allSegmentsInCluster)
			{
				if (Vector3.Distance(item2.NodeA.Position, position) < snapDistance || Vector3.Distance(item2.NodeA.Position, vector3) < snapDistance || Vector3.Distance(item2.NodeB.Position, position) < snapDistance || Vector3.Distance(item2.NodeB.Position, vector3) < snapDistance || MathService.DoLineSegmentsIntersect(item2.NodeA.Position, item2.NodeB.Position, position, vector3))
				{
					bool flag = false;
					bool flag2 = false;
					foreach (SegmentMoveClamp segmentMoveClamp in segmentMovePreview.SegmentMoveClamps)
					{
						if (segmentMoveClamp.NodeToClamp == item2.NodeA)
						{
							flag = true;
						}
						if (segmentMoveClamp.NodeToClamp == item2.NodeB)
						{
							flag2 = true;
						}
					}
					Vector3 a = MathService.GetIsOnSegmentAndClosestPointOnSegment(vector3, item2.NodeA.Position, item2.NodeB.Position).closestPointOnSegment;
					if (!flag && Vector3.Distance(a, item2.NodeA.Position) < snapDistance)
					{
						Vector3 vector4 = item2.NodeA.Position + (segment.NodeA.Position - segment.NodeB.Position) * 0.5f + new Vector3(0f, height * 0.5f, 0f);
						Vector3 vector5 = item2.NodeA.Position + (segment.NodeB.Position - segment.NodeA.Position) * 0.5f + new Vector3(0f, height * 0.5f, 0f);
						Vector3 vector6 = ((Vector3.Distance(vector4, positionOnLine) < Vector3.Distance(vector5, positionOnLine)) ? vector4 : vector5);
						float num = Vector3.Distance(vector6, defaultPosition);
						foreach (SegmentMoveClamp segmentMoveClamp2 in segmentMovePreview.SegmentMoveClamps)
						{
							if (segmentMoveClamp2.Distance < num)
							{
								return positionOnLine;
							}
						}
						if (Vector3.Distance(positionOnLine, defaultPosition) > num && (defaultPosition - positionOnLine).normalized == (defaultPosition - vector6).normalized)
						{
							positionOnLine = vector6;
						}
						if (Vector3.Distance(positionOnLine, vector6) < snapDistance)
						{
							segmentMovePreview.SegmentMoveClamps.Add(new SegmentMoveClamp
							{
								ClampType = SegmentMoveClampTypes.NodeClampOutside,
								NodeToClamp = item2.NodeA,
								Distance = num
							});
						}
					}
					if (!flag2 && Vector3.Distance(a, item2.NodeB.Position) < snapDistance)
					{
						Vector3 vector7 = item2.NodeB.Position + (segment.NodeA.Position - segment.NodeB.Position) * 0.5f + new Vector3(0f, height * 0.5f, 0f);
						Vector3 vector8 = item2.NodeB.Position + (segment.NodeB.Position - segment.NodeA.Position) * 0.5f + new Vector3(0f, height * 0.5f, 0f);
						Vector3 vector9 = ((Vector3.Distance(vector7, positionOnLine) < Vector3.Distance(vector8, positionOnLine)) ? vector7 : vector8);
						float num2 = Vector3.Distance(vector9, defaultPosition);
						foreach (SegmentMoveClamp segmentMoveClamp3 in segmentMovePreview.SegmentMoveClamps)
						{
							if (segmentMoveClamp3.Distance < num2)
							{
								return positionOnLine;
							}
						}
						if (Vector3.Distance(positionOnLine, defaultPosition) > num2 && (defaultPosition - positionOnLine).normalized == (defaultPosition - vector9).normalized)
						{
							positionOnLine = vector9;
						}
						if (Vector3.Distance(positionOnLine, vector9) < snapDistance)
						{
							segmentMovePreview.SegmentMoveClamps.Add(new SegmentMoveClamp
							{
								ClampType = SegmentMoveClampTypes.NodeClampOutside,
								NodeToClamp = item2.NodeB,
								Distance = num2
							});
						}
					}
				}
			}
			return positionOnLine;
		}
	}

	private Vector3 CheckForInsideNodeClamp(SegmentObject segment, SegmentObject otherSegment, float height, Vector3 positionOnLine, Vector3 defaultPosition, float snapDistance, SegmentMovePreviewWidget segmentMovePreview)
	{
		if (otherSegment == segment)
		{
			return positionOnLine;
		}
		CheckNode(otherSegment.NodeA, otherSegment.NodeB);
		CheckNode(otherSegment.NodeB, otherSegment.NodeA);
		return positionOnLine;
		void CheckNode(NodeObject otherNode, NodeObject nodeToClamp)
		{
			if (!(segment.NodeA != otherNode) || !(segment.NodeB != otherNode))
			{
				Vector3 vector = otherNode.Position + (segment.NodeA.Position - segment.NodeB.Position) * 0.5f + new Vector3(0f, height * 0.5f, 0f);
				Vector3 vector2 = otherNode.Position + (segment.NodeB.Position - segment.NodeA.Position) * 0.5f + new Vector3(0f, height * 0.5f, 0f);
				Vector3 vector3 = ((Vector3.Distance(vector, positionOnLine) < Vector3.Distance(vector2, positionOnLine)) ? vector : vector2);
				float num = Vector3.Distance(vector3, defaultPosition);
				foreach (SegmentMoveClamp segmentMoveClamp in segmentMovePreview.SegmentMoveClamps)
				{
					if (segmentMoveClamp.Distance < num)
					{
						return;
					}
				}
				if (Vector3.Distance(positionOnLine, defaultPosition) > num && (defaultPosition - positionOnLine).normalized == (defaultPosition - vector3).normalized)
				{
					positionOnLine = vector3;
				}
				if (Vector3.Distance(positionOnLine, vector3) < snapDistance)
				{
					segmentMovePreview.SegmentMoveClamps.Add(new SegmentMoveClamp
					{
						ClampType = SegmentMoveClampTypes.NodeClampInside,
						NodeToClamp = nodeToClamp,
						Distance = num
					});
				}
			}
		}
	}

	private Vector3 CheckForSegmentMerge(ZoneObject zone, SegmentObject segment, SegmentObject otherSegment, Vector3 direction, float height, Vector3 positionOnLine, Vector3 defaultPosition, float snapDistance, SegmentMovePreviewWidget segmentMovePreview)
	{
		if (otherSegment.Layer != segment.Layer || otherSegment == segment || otherSegment.NodeA == segment.NodeA || otherSegment.NodeA == segment.NodeB || otherSegment.NodeB == segment.NodeA || otherSegment.NodeB == segment.NodeB)
		{
			return positionOnLine;
		}
		bool flag = false;
		foreach (ZoneSegment segment3 in zone.Segments)
		{
			SegmentObject segment2 = segment3.Segment;
			if (!(segment2 == segment) && !(segment2 == otherSegment))
			{
				NodeObject nodeA = segment2.NodeA;
				NodeObject nodeB = segment2.NodeB;
				if ((!(nodeA != segment.NodeA) || !(nodeA != segment.NodeB) || !(nodeA != otherSegment.NodeA) || !(nodeA != otherSegment.NodeB)) && (!(nodeB != segment.NodeA) || !(nodeB != segment.NodeB) || !(nodeB != otherSegment.NodeA) || !(nodeB != otherSegment.NodeB)))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return positionOnLine;
		}
		Vector3 position = otherSegment.NodeA.Position;
		Vector3 position2 = otherSegment.NodeB.Position;
		Vector3 vector = position2 - position;
		if (direction != vector && direction * -1f != vector)
		{
			return positionOnLine;
		}
		Vector3 vector2 = Vector3.Lerp(position, position2, 0.5f) + new Vector3(0f, height * 0.5f, 0f);
		float num = Vector3.Distance(vector2, defaultPosition);
		if (Vector3.Distance(positionOnLine, defaultPosition) > num && (defaultPosition - positionOnLine).normalized == (defaultPosition - vector2).normalized)
		{
			positionOnLine = vector2;
		}
		if (Vector3.Distance(positionOnLine, vector2) < snapDistance)
		{
			segmentMovePreview.SegmentMoveClamps.Add(new SegmentMoveClamp
			{
				ClampType = SegmentMoveClampTypes.SegmentMerge,
				SegmentToMerge = otherSegment,
				Distance = num
			});
		}
		return positionOnLine;
	}
}
