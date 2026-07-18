using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateNodeCursor : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		player.HideGrid();
		Widgets widgetSettings = Settings.Get<Widgets>();
		if (player.PlayerActionsAreAllowed && IsCursorActive(player, widgetSettings) && !player.StartNewSegmentNextFrame && !player.StartNewSegment)
		{
			UpdateNodeCursorData updateNodeCursorData = new UpdateNodeCursorData(player);
			updateNodeCursorData.NodeSegmentSettings = Settings.Get<NodeSegment>();
			updateNodeCursorData.WidgetSettings = widgetSettings;
			updateNodeCursorData.AudioSettings = Settings.Get<Audio>();
			updateNodeCursorData.WallSettings = Settings.Get<Wall>();
			updateNodeCursorData.WallPlacementGridSettings = Settings.Get<WallPlacementGrid>();
			updateNodeCursorData.GameplaySettings = Settings.Get<Gameplay>();
			ClampNodeCursorPosition(player, updateNodeCursorData);
			SnapToGrid(player, updateNodeCursorData);
			SnapToAngles(player, updateNodeCursorData);
			SnapToCurvedLines(player, updateNodeCursorData);
			SnapToNodes(player, updateNodeCursorData);
			SnapToSegments(player, updateNodeCursorData);
			CleanupExtensionLines(updateNodeCursorData);
			UpdateCircleWidget(player, updateNodeCursorData);
			FindPointToLineWidget(player, updateNodeCursorData);
			SnapToIntersectionLines(player, updateNodeCursorData);
			UpdateAngleWidgetState(player, updateNodeCursorData);
			UpdateNodeCursorState(updateNodeCursorData);
			UpdateCursorExtensionLines(player, updateNodeCursorData);
			UpdatePointToWallSnap(player, updateNodeCursorData);
			LastClampCursor(player, updateNodeCursorData);
			SnapToNodes(player, updateNodeCursorData);
			UpdateNodeCursorState(updateNodeCursorData);
			FinishUpdateNodeCursor(updateNodeCursorData);
			UpdateNodeCursorSize(player, updateNodeCursorData);
		}
	}

	private void UpdateAngleWidgetState(Player player, UpdateNodeCursorData data)
	{
		if (!data.KeepAngleWidget && data.NodeAngleWidget != null && data.WidgetIndex != -1)
		{
			WidgetManager.Instance.DestroyWidget(player.PlayerIndex, data.WidgetSettings.WidgetAngleCurve.GUID, data.WidgetIndex);
			WidgetManager.Instance.CleanWidgetArray(player.PlayerIndex, data.WidgetSettings.WidgetAngleCurve.GUID);
		}
	}

	private void UpdateNodeCursorState(UpdateNodeCursorData data)
	{
		data.NodeCursor.StickToNode = (data.MergeWithStickedNode ? data.SnappedNode : null);
		data.NodeCursor.StickToSegment = data.SnappedSegment;
		if (data.NodeCursor.StickToNode == null && data.NodeCursor.StickToSegment == null)
		{
			data.NodeCursorWidget.Transform.localPosition = data.CursorPosition;
		}
		else
		{
			data.UsedExtensionLines.Clear();
		}
		if (data.SnappedCluster == -1 && data.NodeCursor.StickToCluster != -1)
		{
			data.SnappedCluster = data.NodeCursor.StickToCluster;
		}
		data.NodeCursor.StickToCluster = data.SnappedCluster;
	}

	private void FinishUpdateNodeCursor(UpdateNodeCursorData data)
	{
		data.NodeCursorWidget.Transform.localPosition = data.CursorPosition;
		if (data.NodeCursor.PositionIllegal)
		{
			data.NodeCursor.StickToNode = null;
			data.NodeCursor.StickToSegment = null;
			data.NodeCursor.CanPlaySnapAudio = false;
			data.WasSnappedToNodeOrSegment = false;
		}
		if (data.NodeCursor.CanPlaySnapAudio && data.WasSnappedToNodeOrSegment)
		{
			data.NodeCursor.CanPlaySnapAudio = false;
			data.AudioSettings.BuildMode.AudioSnapSegment.Play();
			ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.GetParticleEffectSetting(ParticleEffectTypes.Snap), data.NodeCursorWidget.Transform.localPosition + new Vector3(0f, 0.02f, 0f), Quaternion.identity);
		}
	}

	private void FindPointToLineWidget(Player player, UpdateNodeCursorData data)
	{
		if (data.SnappedToGrid)
		{
			return;
		}
		if (data.AngleCurveWidgets != null)
		{
			for (int i = 0; i < data.AngleCurveWidgets.Count; i++)
			{
				NodeAngleWidget nodeAngleWidget = (NodeAngleWidget)data.AngleCurveWidgets[i];
				if (nodeAngleWidget.IsPointToLine)
				{
					data.NodeAngleWidget = nodeAngleWidget;
					data.WidgetIndex = i;
				}
			}
		}
		if (data.NodeAngleWidget != null)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).HideItemByID(data.NodeAngleWidget.TextID);
		}
	}

	private void CleanupExtensionLines(UpdateNodeCursorData data)
	{
		if (data.SnappedSegment == null)
		{
			return;
		}
		for (int num = data.ExtensionLines.Count - 1; num >= 0; num--)
		{
			(Vector3, Vector3) tuple = data.ExtensionLines[num];
			if (math.distance(tuple.Item1, data.ClosestSegmentPointA) == 0f || math.distance(tuple.Item1, data.ClosestSegmentPointB) == 0f)
			{
				data.ExtensionLines.RemoveAt(num);
			}
		}
	}

	private void SnapToIntersectionLines(Player player, UpdateNodeCursorData data)
	{
		if (data.SnappedToGrid || data.ExtensionLines.Count == 0 || InputManager.Alt)
		{
			return;
		}
		Widgets widgetSettings = data.WidgetSettings;
		HybridReferences instance = HybridReferences.Instance;
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		float num = float.PositiveInfinity;
		bool flag = false;
		if (data.ExtensionLines.Count >= 2)
		{
			(Vector3, Vector3) item = (default(Vector3), default(Vector3));
			(Vector3, Vector3) item2 = (default(Vector3), default(Vector3));
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < data.ExtensionLines.Count; i++)
			{
				for (int j = 0; j < data.ExtensionLines.Count; j++)
				{
					if (i != j)
					{
						(Vector3, Vector3) tuple = data.ExtensionLines[i];
						(Vector3, Vector3) tuple2 = data.ExtensionLines[j];
						int num2 = Mathf.RoundToInt(Mathf.Abs(Vector3.SignedAngle(tuple.Item2 - tuple.Item1, tuple2.Item2 - tuple2.Item1, Vector3.up)));
						Vector3 intersectionPoint = GetIntersectionPoint(tuple.Item1, tuple.Item2, tuple2.Item1, tuple2.Item2, data.CursorPosition, data);
						float num3 = math.distance(intersectionPoint, data.CursorPosition);
						if (num3 > 0f && num3 < num && (float)num2 % nodeSegmentSettings.SnapAngleInterval == 0f)
						{
							flag = true;
							vector = intersectionPoint;
							num = num3;
							item = tuple;
							item2 = tuple2;
						}
					}
				}
			}
			if (flag && CheckIfPointCanSnap(vector, data.FirstPointLotGUID, data))
			{
				data.CursorPosition = vector;
				data.UsedExtensionLines.Add(item);
				data.UsedExtensionLines.Add(item2);
			}
		}
		if (data.UsedExtensionLines.Count > 0)
		{
			return;
		}
		(Vector3, Vector3) item3 = (default(Vector3), default(Vector3));
		flag = false;
		Vector3 vector2 = Vector3.zero;
		num = float.PositiveInfinity;
		Vector3 vector3 = Vector3.zero;
		Vector3 vector4 = Vector3.zero;
		for (int k = 0; k < data.ExtensionLines.Count; k++)
		{
			(Vector3, Vector3) tuple3 = data.ExtensionLines[k];
			float num4 = Vector3.Distance(tuple3.Item2, data.CursorPosition);
			Vector3 vector5 = Vector3.zero;
			bool flag2 = false;
			if (data.SnappedSegment != null || data.SnappedSegmentOnAnotherFloor != null)
			{
				flag2 = true;
				vector5 = GetIntersectionPoint(tuple3.Item1, tuple3.Item2, data.ClosestSegmentPointA, data.ClosestSegmentPointB, data.CursorPosition, data);
			}
			else if (num4 < nodeSegmentSettings.SnapDistance)
			{
				flag2 = true;
				vector5 = ((!data.IsSnappedToAngle) ? tuple3.Item2 : GetIntersectionPoint(tuple3.Item1, tuple3.Item2, data.SnapAngleOriginNode.Position, data.CursorPosition, data.CursorPosition, data));
			}
			if (math.distance(vector5, tuple3.Item1) < nodeSegmentSettings.SnapDistance)
			{
				flag2 = false;
			}
			if (flag2)
			{
				float num5 = math.distance(tuple3.Item1, data.CursorPosition);
				if (num5 < num)
				{
					vector3 = tuple3.Item1;
					vector4 = tuple3.Item2;
					vector2 = vector5;
					flag = true;
					num = num5;
					item3 = tuple3;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		if (CheckIfPointCanSnap(vector2, data.FirstPointLotGUID, data))
		{
			data.CursorPosition = vector2;
			data.UsedExtensionLines.Add(item3);
		}
		if (data.StartingPoint == null || data.NodeCursor.StickToSegment != null)
		{
			return;
		}
		if (data.NodeAngleWidget == null)
		{
			data.NodeAngleWidget = WidgetManager.Instance.CreateWidget<NodeAngleWidget>(player.PlayerIndex, widgetSettings.WidgetAngleCurve.GUID, "NodeAngleWidget");
			data.NodeAngleWidget.Transform.localScale = widgetSettings.WidgetAngleCurve.WidgetVisuals[0].Scale;
			if (widgetSettings.WidgetAngleCurve.IsVisible)
			{
				data.NodeAngleWidget.MeshFilter.mesh = instance.SegmentAngleWidgetMesh;
				data.NodeAngleWidget.MeshRenderer.material = new Material(instance.SegmentAngleWidgetMaterial);
			}
			data.NodeAngleWidget.IsPointToLine = true;
		}
		Vector3 vector6 = vector3;
		Vector3 vector7 = vector4;
		Vector3 firstPointPosition = data.FirstPointPosition;
		Vector3 vector8 = vector7 - vector6;
		Vector3 vector9 = Vector3.Dot(firstPointPosition - vector6, vector8) / Vector3.Dot(vector8, vector8) * vector8;
		Vector3 vector10 = vector6 + vector9;
		for (float num6 = 0f; num6 < 360f; num6 += nodeSegmentSettings.SnapAngleInterval)
		{
			Vector3 vector11 = (Vector3)MathService.RotatePointAroundPivot(vector10, firstPointPosition, new float3(0f, num6, 0f)) - firstPointPosition;
			Vector3 intersection = default(Vector3);
			if (MathService.GetSegmentIntersection(firstPointPosition, firstPointPosition + vector11 * 1000f, vector6, vector7, out intersection) && math.distance(intersection, data.CursorPosition) < nodeSegmentSettings.SnapDistance)
			{
				data.KeepAngleWidget = true;
				data.CursorPosition = intersection;
			}
		}
		if (data.KeepAngleWidget)
		{
			Vector3 direction = Vector3.Normalize(vector6 - data.CursorPosition);
			Vector3 lookAt = vector6 - vector7;
			int num7 = Mathf.RoundToInt(Vector3.SignedAngle(vector6 - vector7, data.CursorPosition - firstPointPosition, Vector3.up));
			if (num7 <= -90)
			{
				lookAt = data.CursorPosition - vector6;
			}
			else if (num7 > 90 || (num7 >= -90 && num7 < 0))
			{
				lookAt = data.CursorPosition - firstPointPosition;
			}
			if (num7 <= 90 && num7 >= -90)
			{
				direction = math.normalize(data.CursorPosition - vector6);
			}
			else if (num7 > 90)
			{
				direction = math.normalize(firstPointPosition - data.CursorPosition);
			}
			if (num7 > 90)
			{
				num7 = 180 - num7;
			}
			if (num7 < -90)
			{
				num7 += 180;
			}
			data.NodeAngleWidget.LookAt = lookAt;
			data.NodeAngleWidget.SignedAngle = num7;
			data.NodeAngleWidget.Position = data.CursorPosition;
			data.NodeAngleWidget.Direction = direction;
		}
	}

	private void UpdateCursorExtensionLines(Player player, UpdateNodeCursorData data)
	{
		int num = 0;
		foreach (WidgetVisual widget in WidgetManager.Instance.GetWidgets(player.PlayerIndex, data.WidgetSettings.WidgetNodeCursorExtensionLine.GUID))
		{
			if (num > data.UsedExtensionLines.Count - 1)
			{
				widget.Transform.localScale = Vector3.zero;
				continue;
			}
			(Vector3, Vector3) tuple = data.UsedExtensionLines[num];
			Vector3 cursorPosition = data.CursorPosition;
			Vector3 item = tuple.Item1;
			float num2 = math.distance(cursorPosition, item);
			float num3 = 0.1f;
			float num4 = 0.25f;
			widget.Transform.localPosition = math.lerp(cursorPosition, item, 0.5f) + new float3(0f, num3 * 0.5f, 0f);
			widget.Transform.localScale = new float3(num2, num4, 1f);
			widget.Transform.rotation = quaternion.LookRotation(item - cursorPosition, new float3(0f, 1f, 0f)) * Quaternion.Euler(-90f, 90f, 0f);
			widget.MeshRenderer.material.SetVector("_Tiling", new Vector4(num2 / num4, 1f, 0f, 0f));
			num++;
		}
	}

	private void SnapToNodes(Player player, UpdateNodeCursorData data)
	{
		if (player.CurrentSegmentType == SegmentTypes.Wall)
		{
			SnapToNode(player, data, sameFloor: true, snapToOtherFloors: true);
		}
		else
		{
			SnapToNode(player, data, sameFloor: true, snapToOtherFloors: false);
		}
		if (data.StartingPoint != null && data.SnappedNode != null)
		{
			data.WasSnappedToNodeOrSegment = true;
		}
		data.NodeCursorWidget.Transform.localPosition = data.CursorPosition;
	}

	private void SnapToNode(Player player, UpdateNodeCursorData data, bool sameFloor, bool snapToOtherFloors)
	{
		if (data.SnappedNode != null)
		{
			return;
		}
		bool alt = InputManager.Alt;
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		Wall wallSettings = data.WallSettings;
		bool flag = player.CurrentSegmentType == SegmentTypes.Wall;
		data.ClosestNodeDistance = float.MaxValue;
		data.ClosestNodePosition = Vector3.zero;
		int num = ((data.FirstSegmentPoint == null) ? (-1) : data.FirstSegmentPoint.InstanceID);
		List<NodeObject> list = ((data.FirstPointLotGUID == 0L || player.IsEditingTown) ? NodeManager.Instance.GetNodesInOwnLots() : NodeManager.Instance.GetLotNodes(data.FirstPointLotGUID));
		for (int i = 0; i < list.Count; i++)
		{
			NodeObject nodeObject = list[i];
			if (nodeObject.IsSnappable && nodeObject.InstanceID != num && nodeObject.SegmentType == player.CurrentSegmentType && nodeObject.gameObject.activeInHierarchy && (data.FirstPointLotGUID == 0L || data.FirstPointLotGUID == nodeObject.LotPlacedOnGUID) && (!flag || ((!sameFloor || nodeObject.Layer == data.CurrentFloorLayer) && (sameFloor || nodeObject.Layer == data.CurrentFloorLayer + 1 || nodeObject.Layer == data.CurrentFloorLayer - 1))))
			{
				CheckIfNodeIsClosest(nodeObject, data, sameFloor, snapToOtherFloors);
			}
		}
		float num2 = nodeSegmentSettings.SnapDistance;
		if (data.SnappedToGrid)
		{
			num2 = 0.01f;
		}
		else if (!data.GameplaySettings.UsesWallGrid && alt)
		{
			num2 *= 0.3f;
		}
		float clampedDistance = data.ClampedDistance;
		if (math.sqrt(data.ClosestNodeDistance) < num2)
		{
			if (data.IsCurvedSegment || ShouldSnap(data.FirstSegmentPoint, data.SnappedNode, clampedDistance))
			{
				int num3 = (sameFloor ? WallHeightManager.Instance.GetFloorHeight(data.SnappedNode.LotPlacedOnGUID, data.SnappedNode.Cluster, data.SnappedNode.Layer) : WallHeightManager.Instance.GetFloorHeight(data.SnappedNode.LotPlacedOnGUID, data.NodeCursor.StickToCluster, data.CurrentFloorLayer));
				data.CursorPosition = new float3(data.ClosestNodePosition.x, (float)num3 * wallSettings.StepHeight, data.ClosestNodePosition.z);
			}
			else
			{
				data.SnappedNode = null;
			}
		}
		else
		{
			data.SnappedNode = null;
		}
		if (!sameFloor)
		{
			data.SnappedNodeBelow = data.SnappedNode;
			data.SnappedNode = null;
		}
		if (data.SnappedNode != null && data.SnappedNode.Cluster != -1)
		{
			data.SnappedCluster = data.SnappedNode.Cluster;
		}
		if (sameFloor && snapToOtherFloors && !alt)
		{
			SnapToNode(player, data, sameFloor: false, snapToOtherFloors: true);
		}
		player.SnappedNode = data.SnappedNode;
		player.SnappedNodeBelow = data.SnappedNodeBelow;
	}

	private void CheckIfNodeIsClosest(NodeObject node, UpdateNodeCursorData data, bool sameFloor, bool hasLayers)
	{
		float num = Vector2.Distance(new Vector2(node.Position.x, node.Position.z), new Vector2(data.CursorPosition.x, data.CursorPosition.z));
		if (num >= data.ClosestNodeDistance || node == data.SnapAngleOriginNode)
		{
			return;
		}
		data.MergeWithStickedNode = sameFloor || !hasLayers;
		data.SnappedNode = node;
		data.ClosestNodeDistance = num;
		data.ClosestNodePosition = node.Position;
		if (sameFloor)
		{
			data.PreviewWidgetFound = true;
			if (Vector3.Distance(data.CursorPosition, data.ClosestNodePosition) < Vector3.Distance(data.CursorPosition, data.PreviewWidgetPosition))
			{
				data.PreviewWidgetPosition = node.Position;
			}
		}
	}

	private void SnapToAngles(Player player, UpdateNodeCursorData data)
	{
		if (InputManager.Alt)
		{
			return;
		}
		float num = 360f;
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		bool isSnappedToAngle = false;
		foreach (NodeAngleSnaps nodeAngleSnap in player.NodeAngleSnaps)
		{
			if (!nodeAngleSnap.StartNode.IsSnappable)
			{
				continue;
			}
			data.SnapAngleOriginNode = nodeAngleSnap.StartNode;
			data.SnapAngleOriginPosition = nodeAngleSnap.StartNode.Position;
			data.SnapAngleOriginPosition.y = data.CursorPosition.y;
			Vector3 to = Vector3.Normalize(data.CursorPosition - data.SnapAngleOriginPosition);
			for (int i = 0; i < nodeAngleSnap.AngleSnaps.Count; i++)
			{
				(Vector3, float) tuple = nodeAngleSnap.AngleSnaps[i];
				Vector3 item = tuple.Item1;
				item.y = 0f;
				float x = Vector3.SignedAngle(item, to, Vector3.up);
				float num2 = math.abs(x);
				if (num2 < num)
				{
					num = num2;
				}
				float snapAngleInterval = nodeSegmentSettings.SnapAngleInterval;
				float num3 = num2 % snapAngleInterval;
				bool flag = false;
				float num4 = 0f;
				float num5 = nodeSegmentSettings.SnapAngleTreshold;
				if (data.SnappedToGrid)
				{
					num5 = snapAngleInterval / 2f;
				}
				if (num3 < num5)
				{
					flag = true;
					num4 = math.floor(num2 / snapAngleInterval) * snapAngleInterval * math.sign(x);
				}
				if (num3 > snapAngleInterval - num5)
				{
					flag = true;
					num4 = math.ceil(num2 / snapAngleInterval) * snapAngleInterval * math.sign(x);
				}
				if ((num4 == 0f && !data.SnappedToGrid) || !flag)
				{
					continue;
				}
				data.SnapDirection = Quaternion.AngleAxis(num4, Vector3.up) * item;
				float3 float5 = MathService.GetClosestPointOnInfiniteLine(data.SnapAngleOriginPosition, data.SnapDirection, data.CursorPosition);
				if (data.SnappedToGrid)
				{
					float num6 = 1f;
					if (data.LotData != null)
					{
						num6 = data.LotData.GetGridData().CellDimension;
					}
					float num7 = 0.02f;
					float num8 = 0.98f;
					if (InputManager.Shift)
					{
						float shiftCellDimensionMultiplier = data.WallPlacementGridSettings.ShiftCellDimensionMultiplier;
						num6 *= shiftCellDimensionMultiplier;
						num7 *= shiftCellDimensionMultiplier;
						num8 *= shiftCellDimensionMultiplier;
					}
					float num9 = math.distance(data.SnapAngleOriginPosition, float5);
					float num10 = num9 % num6;
					if (num10 > num7 && num10 < num8)
					{
						num6 = Mathf.Sqrt(Mathf.Pow(num6, 2f) * 2f);
						int num11 = Mathf.RoundToInt(num9 / num6);
						if (num11 == 0)
						{
							num11 = 1;
						}
						float5 = data.SnapAngleOriginPosition + data.SnapDirection * num11 * num6;
					}
					Vector3 cursorPosition = data.CursorPosition;
					data.CursorPosition = float5;
					SnapToGrid(player, data);
					if (Vector3.Distance(data.CursorPosition, float5) > num7)
					{
						data.CursorPosition = cursorPosition;
					}
					if (data.SnappedSegment != null && (data.SnapAngleOriginPosition - data.CursorPosition).normalized == (data.SnapAngleOriginPosition - data.GridSegmentSnapPosition).normalized)
					{
						data.CursorPosition = data.GridSegmentSnapPosition;
					}
					else
					{
						data.SnappedSegment = null;
					}
					isSnappedToAngle = false;
				}
				else
				{
					data.CursorPosition = float5;
					isSnappedToAngle = true;
				}
				if (num4 % 90f == 0f && !data.SnappedToGrid)
				{
					Vector3 vector = data.SnapAngleOriginPosition + data.SnapDirection * tuple.Item2;
					if (Vector3.Distance(data.OldCursorPosition, vector) < nodeSegmentSettings.SnapDistance)
					{
						data.CursorPosition = vector;
						isSnappedToAngle = true;
					}
				}
			}
		}
		data.NodeCursorWidget.Transform.localPosition = data.CursorPosition;
		data.IsSnappedToAngle = isSnappedToAngle;
		data.AngleSnapDirection = data.SnapDirection;
		if (data.FirstSegmentPoint != null)
		{
			data.ClampedDistance = math.distance(data.CursorPosition, data.FirstPointPosition);
		}
	}

	private Vector3 SnapGridToOtherSegments(Player player, UpdateNodeCursorData data, Vector3 nextPoint, NodeSegment setting, Vector3 previousToReturn)
	{
		Vector3 result = previousToReturn;
		List<SegmentObject> segmentsInOwnLots = SegmentManager.Instance.GetSegmentsInOwnLots();
		Vector3 firstPointPosition = data.FirstPointPosition;
		Vector3 q = new Vector3(nextPoint.x, data.CursorPosition.y, nextPoint.y);
		foreach (SegmentObject item in segmentsInOwnLots)
		{
			if (!(item == data.NodeCursor.StickToSegment) && item.gameObject.activeInHierarchy && !(item == player.SegmentInPlacement) && item.Layer == player.SegmentInPlacement.Layer && !(item.NodeA == data.FirstSegmentPoint) && !(item.NodeB == data.FirstSegmentPoint) && item.LotPlacedOnGUID == data.FirstSegmentPoint.LotPlacedOnGUID && MathService.GetSegmentIntersection(item.NodeA.Position, item.NodeB.Position, firstPointPosition, q, out var intersection) && !(Vector3.Distance(data.CursorPosition, intersection) >= setting.SnapDistance))
			{
				result = intersection;
				data.SnappedSegment = item;
				data.GridSegmentSnapPosition = intersection;
			}
		}
		return result;
	}

	private void ClampNodeCursorPosition(Player player, UpdateNodeCursorData data)
	{
		Widgets widgetSettings = data.WidgetSettings;
		if (data.FirstSegmentPoint != null)
		{
			NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
			foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
			{
				if (!allSegment.gameObject.activeInHierarchy || allSegment.PlacementPlayer != -1)
				{
					continue;
				}
				bool isCurved = allSegment.IsCurved;
				if ((!data.IsCurvedSegment && !isCurved && (allSegment.NodeA == data.FirstSegmentPoint || allSegment.NodeB == data.FirstSegmentPoint || data.FirstSegmentConnectedToPoint == allSegment.gameObject)) || (allSegment.SegmentType == SegmentTypes.Wall && allSegment.Layer != data.CurrentFloorLayer) || (player.LotBuiltOnAnywhere != 0L && allSegment.SegmentType == SegmentTypes.LotPerimeter))
				{
					continue;
				}
				if (isCurved)
				{
					Bounds bounds = allSegment.GetBounds();
					if (bounds.max.x < data.SegmentBounds.min.x || data.SegmentBounds.max.x < bounds.min.x || bounds.max.y < data.SegmentBounds.min.y || data.SegmentBounds.max.y < bounds.min.y)
					{
						continue;
					}
				}
				Vector3 position = allSegment.NodeA.Position;
				Vector3 position2 = allSegment.NodeB.Position;
				Vector3 vector = Quaternion.AngleAxis(90f, Vector3.up) * (position - position2);
				Vector3 intersection = Vector3.zero;
				Vector3 vector2 = nodeSegmentSettings.WallSideWidth * vector.normalized;
				if (!data.IsCurvedSegment && allSegment.NodeA != data.FirstSegmentPoint && allSegment.NodeB != data.FirstSegmentPoint && allSegment.SegmentType != SegmentTypes.LotPerimeter)
				{
					if (MathService.GetSegmentIntersection(data.FirstPointPosition, data.CursorPosition, position + vector2, position - vector2, out intersection) && Vector3.Distance(intersection, data.FirstPointPosition) < Vector3.Distance(data.ClosestIntersectionPoint, data.FirstPointPosition))
					{
						data.ClosestIntersectionPoint = intersection;
					}
					if (MathService.GetSegmentIntersection(data.FirstPointPosition, data.CursorPosition, position2 + vector2, position2 - vector2, out intersection) && Vector3.Distance(intersection, data.FirstPointPosition) < Vector3.Distance(data.ClosestIntersectionPoint, data.FirstPointPosition))
					{
						data.ClosestIntersectionPoint = intersection;
					}
				}
				for (int i = 0; i < allSegment.SegmentPoints.Count - 1; i++)
				{
					Vector3 q = allSegment.SegmentPoints[i];
					Vector3 q2 = allSegment.SegmentPoints[i + 1];
					Vector3 intersection2 = Vector3.zero;
					if (MathService.GetSegmentIntersection(data.FirstPointPosition, data.CursorPosition, q, q2, out intersection2) && Vector3.Distance(intersection2, data.FirstPointPosition) < Vector3.Distance(data.ClosestIntersectionPoint, data.FirstPointPosition) && Vector3.Distance(data.FirstPointPosition, intersection2) > 0.01f)
					{
						data.ClosestIntersectionPoint = intersection2;
					}
				}
			}
			data.CursorPosition = data.ClosestIntersectionPoint;
		}
		if (!data.OldCursorPosition.Equals(data.CursorPosition))
		{
			foreach (WidgetVisual widget in WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetSettings.WidgetNodeCursorExtensionLine.GUID))
			{
				widget.Transform.localScale = Vector3.zero;
			}
		}
		if (data.NodeCursor.StickToNode == null && data.NodeCursor.StickToSegment == null)
		{
			data.WasSnappedToNodeOrSegment = false;
			data.NodeCursor.CanPlaySnapAudio = true;
		}
		if (data.FirstSegmentPoint != null && !player.IsEditingTown && player.LotBuiltOnAnywhere == 0L)
		{
			Wall wallSettings = data.WallSettings;
			Vector3 item = ZoneManager.Instance.ClampInsideLots(data.CursorPosition, (float)wallSettings.DefaultThickness * wallSettings.ThicknessUnits * 0.5f).Item2;
			data.CursorPosition = item;
		}
		data.NodeCursorWidget.Transform.localPosition = data.CursorPosition;
		data.NodeCursor.StickToNode = null;
		data.NodeCursor.StickToSegment = null;
		data.NodeCursor.PositionIllegal = false;
		data.NodeCursor.StickToCluster = data.CurrentFloorCluster;
		if (data.FirstSegmentPoint != null)
		{
			data.ClampedDistance = math.distance(data.RealFirstPointPosition, data.CursorPosition);
		}
		else
		{
			data.ClampedDistance = -1f;
		}
	}

	private void SnapToSegments(Player player, UpdateNodeCursorData data)
	{
		if (!(data.SnappedNode != null))
		{
			if (player.CurrentSegmentType == SegmentTypes.Wall)
			{
				SnapToSegment(player, data, sameFloor: true, snapToOtherFloors: true);
			}
			else
			{
				SnapToSegment(player, data, sameFloor: true, snapToOtherFloors: false);
			}
			if (data.StartingPoint != null && data.SnappedSegment != null)
			{
				data.WasSnappedToNodeOrSegment = true;
			}
			data.NodeCursorWidget.Transform.localPosition = data.CursorPosition;
			if (data.SnappedSegment != null)
			{
				data.ClosestPointOnSegmentA = data.ClosestSegmentPointA;
				data.ClosestPointOnSegmentB = data.ClosestSegmentPointB;
			}
		}
	}

	private void SnapToGrid(Player player, UpdateNodeCursorData data)
	{
		if (!data.GameplaySettings.UsesWallGrid)
		{
			return;
		}
		AssetLot lotData = data.LotData;
		float num = 1f;
		Vector2 vector = Vector2.zero;
		float num2 = 0f;
		if (lotData != null)
		{
			AssetLotGridData gridData = lotData.GetGridData();
			num = gridData.CellDimension;
			vector = gridData.OffsetFromOrigin;
			num2 = gridData.Rotation;
			if (PlayerManager.Instance.Players[0].IsEditingTown)
			{
				num = ((gridData.CellDimension == 0f) ? 1f : gridData.CellDimension);
			}
		}
		if (PlayerManager.Instance.Players[0].AlignGridWithWorld)
		{
			num = 1f;
			num2 = 0f;
			vector = Vector2.zero;
		}
		if (InputManager.Shift)
		{
			num *= data.WallPlacementGridSettings.ShiftCellDimensionMultiplier;
		}
		if (player.ShowUI && num > 0f)
		{
			player.ShowGrid(data.CameraDistance, data.CameraLookAtPosition, num, num2, vector);
		}
		float f = num2 * (float)Math.PI / 180f;
		Vector2 vector2 = new Vector2(data.CursorPosition.x, data.CursorPosition.z);
		float2 zero = float2.zero;
		zero.x = Mathf.Cos(f);
		zero.y = Mathf.Sin(f);
		float2 closestPointOnInfiniteLine = MathService.GetClosestPointOnInfiniteLine(vector, zero, vector2);
		float num3 = (float)Mathf.RoundToInt(Vector2.Distance(closestPointOnInfiniteLine, vector) / num) * num;
		float f2 = (num2 + 90f) * (float)Math.PI / 180f;
		float2 float5 = new float2(Mathf.Cos(f2), Mathf.Sin(f2));
		float2 float6 = new float2(vector.x + num3 * Mathf.Cos(f), vector.y + num3 * Mathf.Sin(f));
		float2 float7 = new float2(vector.x - num3 * Mathf.Cos(f), vector.y - num3 * Mathf.Sin(f));
		closestPointOnInfiniteLine = ((Vector2.Distance(float6, vector2) > Vector2.Distance(float7, vector2)) ? float7 : float6);
		float2 closestPointOnInfiniteLine2 = MathService.GetClosestPointOnInfiniteLine(closestPointOnInfiniteLine, new float2(zero.y, 0f - zero.x), vector2);
		num3 = (float)Mathf.RoundToInt(Vector2.Distance(closestPointOnInfiniteLine, closestPointOnInfiniteLine2) / num) * num;
		float2 float8 = new float2(closestPointOnInfiniteLine.x + num3 * float5.x, closestPointOnInfiniteLine.y + num3 * float5.y);
		float2 float9 = new float2(closestPointOnInfiniteLine.x - num3 * float5.x, closestPointOnInfiniteLine.y - num3 * float5.y);
		float2 float10 = ((Vector2.Distance(float8, vector2) > Vector2.Distance(float9, vector2)) ? float9 : float8);
		Vector3 vector3 = new Vector3(float10.x, data.CursorPosition.y, float10.y);
		Wall wallSettings = data.WallSettings;
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		if (player.SegmentInPlacement == null || player.SegmentInPlacement.IsCurved)
		{
			(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.Cast(vector3 + Vector3.up, -Vector3.up, 2f, includeTerrain: true, includeFloor: false, includeWalls: false, includeObjects: false);
			var (raycastHit, _, _) = tuple;
			if (tuple.type == ColliderType.Terrain)
			{
				vector3.y = (float)Mathf.RoundToInt(raycastHit.point.y / wallSettings.StepHeight) * wallSettings.StepHeight;
			}
		}
		else
		{
			Vector3 position = data.StartingPoint.Position;
			Vector3 normalized = (vector3 - position).normalized;
			float2 float11 = new float2(vector3.x + normalized.x * num, vector3.z + normalized.z * num);
			vector3 = SnapGridToOtherSegments(player, data, new Vector3(float11.x, float11.y), nodeSegmentSettings, vector3);
		}
		data.CursorPosition = vector3;
		data.SnappedToGrid = true;
		data.ClampedDistance = math.distance(data.RealFirstPointPosition, data.CursorPosition);
	}

	private void SnapToSegment(Player player, UpdateNodeCursorData data, bool sameFloor, bool snapToOtherFloors)
	{
		if (data.SnappedSegment != null)
		{
			return;
		}
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		float num = float.MaxValue;
		bool alt = InputManager.Alt;
		List<SegmentObject> list = ((data.FirstPointLotGUID == 0L || player.IsEditingTown) ? SegmentManager.Instance.GetSegmentsInOwnLots() : SegmentManager.Instance.GetLotSegments(data.FirstPointLotGUID));
		float num2 = nodeSegmentSettings.SnapDistance;
		if (data.SnappedToGrid)
		{
			num2 = 0.01f;
		}
		else if (!data.GameplaySettings.UsesWallGrid && alt)
		{
			num2 *= 0.3f;
		}
		foreach (SegmentObject item2 in list)
		{
			if (item2.SegmentType != player.CurrentSegmentType || !item2.IsSnappable || item2.PlacementPlayer != -1 || (sameFloor && item2.Layer != data.CurrentFloorLayer) || (!sameFloor && item2.Layer != data.CurrentFloorLayer + 1 && item2.Layer != data.CurrentFloorLayer - 1) || !item2.gameObject.activeInHierarchy)
			{
				continue;
			}
			for (int i = 0; i < item2.SegmentPoints.Count - 1; i++)
			{
				Vector3 vector = item2.SegmentPoints[i];
				Vector3 vector2 = item2.SegmentPoints[i + 1];
				if (i == 0)
				{
					if (math.distance(vector, vector2) < num2)
					{
						continue;
					}
					vector += Vector3.Normalize(vector2 - vector) * num2;
				}
				if (i == item2.SegmentPoints.Count - 2)
				{
					if (math.distance(vector, vector2) < num2)
					{
						continue;
					}
					vector2 += Vector3.Normalize(vector - vector2) * num2;
				}
				float3 item = MathService.GetIsOnSegmentAndClosestPointOnSegment(data.CursorPosition, vector, vector2).closestPointOnSegment;
				item.y = data.CursorPosition.y;
				float num3 = math.distance(data.CursorPosition, item);
				if (!(num3 < num))
				{
					continue;
				}
				num = num3;
				data.ClosestSegmentPosition = item;
				data.ClosestSegmentPointA = vector;
				data.ClosestSegmentPointB = vector2;
				if (sameFloor)
				{
					data.SnappedSegment = item2;
					data.PreviewWidgetFound = true;
					if (Vector3.Distance(data.CursorPosition, data.ClosestSegmentPosition) < Vector3.Distance(data.CursorPosition, data.PreviewWidgetPosition))
					{
						data.PreviewWidgetPosition = data.ClosestSegmentPosition;
					}
				}
				else
				{
					data.SnappedSegmentOnAnotherFloor = item2;
				}
			}
			bool isLeaf = item2.NodeA.IsLeaf;
			bool isLeaf2 = item2.NodeB.IsLeaf;
			Vector3 position = item2.NodeA.Position;
			position.y = data.CursorPosition.y;
			Vector3 position2 = item2.NodeB.Position;
			position2.y = data.CursorPosition.y;
			Vector3 vector3 = Vector3.zero;
			bool isCurved = item2.IsCurved;
			if (isCurved)
			{
				vector3 = position + item2.CurveControlPoint;
			}
			if (item2.LotPlacedOnGUID != data.LotGUID || alt || item2.NodeA.PlacementPlayer != -1 || item2.NodeB.PlacementPlayer != -1 || !item2.NodeA.IsSnappable || !item2.NodeB.IsSnappable || item2.Layer != data.CurrentFloorLayer)
			{
				continue;
			}
			if (!isCurved)
			{
				TestNodeExtendedLineAlignment(position2, position, data, isPerpendicular: false, isCurved);
				TestNodeExtendedLineAlignment(position, position2, data, isPerpendicular: false, isCurved);
				if (isLeaf)
				{
					TestNodeExtendedLineAlignment(position, position2, data, isPerpendicular: true, isCurved);
				}
				if (isLeaf2)
				{
					TestNodeExtendedLineAlignment(position2, position, data, isPerpendicular: true, isCurved);
				}
			}
			else
			{
				TestNodeExtendedLineAlignment(vector3, position, data, isPerpendicular: false, isCurved);
				TestNodeExtendedLineAlignment(vector3, position2, data, isPerpendicular: false, isCurved);
				if (isLeaf)
				{
					TestNodeExtendedLineAlignment(position, vector3, data, isPerpendicular: true, isCurved);
				}
				if (isLeaf2)
				{
					TestNodeExtendedLineAlignment(position2, vector3, data, isPerpendicular: true, isCurved);
				}
			}
		}
		num2 = nodeSegmentSettings.SnapDistance;
		if (data.SnappedToGrid)
		{
			num2 = 0.01f;
		}
		else if (!data.GameplaySettings.UsesWallGrid && alt)
		{
			num2 *= 0.3f;
		}
		if (math.sqrt(num) < num2)
		{
			if (data.IsSnappedToAngle)
			{
				data.CursorPosition = GetIntersectionPoint(data.ClosestSegmentPointA, data.ClosestSegmentPointB, data.SnapAngleOriginNode.Position, data.CursorPosition, data.CursorPosition, data);
			}
			else
			{
				data.CursorPosition = data.ClosestSegmentPosition;
			}
		}
		else
		{
			data.SnappedSegment = null;
			data.SnappedSegmentOnAnotherFloor = null;
		}
		if (sameFloor && snapToOtherFloors && !alt)
		{
			SnapToSegment(player, data, sameFloor: false, snapToOtherFloors: true);
		}
	}

	private void SnapToCurvedLines(Player player, UpdateNodeCursorData data)
	{
		if (data.SnappedToGrid)
		{
			return;
		}
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		Vector3 vector3 = Vector3.zero;
		bool flag = false;
		int num = -1;
		if (player.SegmentInPlacement != null && player.SegmentInPlacement.IsCurved)
		{
			num = player.SegmentInPlacement.Layer;
			flag = true;
			vector = player.SegmentInPlacement.NodeA.Position;
			vector2 = player.SegmentInPlacement.NodeB.Position;
			vector3 = player.SegmentInPlacement.CurveControlPoint + vector;
			data.SegmentBounds = player.SegmentInPlacement.GetBounds();
		}
		if (!flag || data.NodeCursor.StickToNode != null || data.NodeCursor.StickToSegment != null)
		{
			return;
		}
		data.OldCursorPosition = data.CursorPosition;
		if (!InputManager.Alt)
		{
			for (float num2 = nodeSegmentSettings.SnapAngleInterval; num2 < 360f; num2 += nodeSegmentSettings.SnapAngleInterval)
			{
				if (num2 != 180f)
				{
					Vector3 vector4 = MathService.RotatePointAroundPivot(vector, vector3, new float3(0f, num2, 0f));
					float3 closestPointOnInfiniteLine = MathService.GetClosestPointOnInfiniteLine(vector3, vector4 - vector3, data.CursorPosition);
					float num3 = math.distance(vector3, vector) / nodeSegmentSettings.CurveSnapWallLengthMultiplier;
					if (math.distance(closestPointOnInfiniteLine, data.CursorPosition) < nodeSegmentSettings.SnapDistance * num3)
					{
						data.CursorPosition = closestPointOnInfiniteLine;
					}
					if (math.distance(vector4, data.CursorPosition) < nodeSegmentSettings.SnapDistance * num3)
					{
						data.CursorPosition = vector4;
					}
				}
			}
		}
		float num4 = (float)math.abs(Mathf.RoundToInt(Vector3.SignedAngle(vector - vector3, vector2 - vector3, Vector3.up))) % 180f;
		bool flag2 = false;
		if (num4 < nodeSegmentSettings.AngleTooSteepTreshold)
		{
			flag2 = true;
		}
		if (!flag2)
		{
			foreach (SegmentObject item in (data.FirstPointLotGUID == 0L || player.IsEditingTown) ? SegmentManager.Instance.GetSegmentsInOwnLots() : SegmentManager.Instance.GetLotSegments(data.FirstPointLotGUID))
			{
				if (item.SegmentType != player.CurrentSegmentType || !item.gameObject.activeInHierarchy || item.PlacementPlayer != -1 || item.Layer != num)
				{
					continue;
				}
				if (item.IsCurved)
				{
					Bounds bounds = item.GetBounds();
					if (bounds.max.x < data.SegmentBounds.min.x || data.SegmentBounds.max.x < bounds.min.x || bounds.max.y < data.SegmentBounds.min.y || data.SegmentBounds.max.y < bounds.min.y)
					{
						continue;
					}
				}
				for (int i = 0; i < item.SegmentPoints.Count - 1; i++)
				{
					Vector3 q = item.SegmentPoints[i];
					Vector3 q2 = item.SegmentPoints[i + 1];
					if (MathService.GetSegmentIntersection(vector3, data.CursorPosition, q, q2, out var _))
					{
						data.CursorPosition = data.OldCursorPosition;
					}
				}
			}
		}
		data.NodeCursorWidget.Transform.localPosition = data.CursorPosition;
		data.NodeCursor.PositionIllegal = data.NodeCursor.PositionIllegal || flag2;
	}

	private void UpdatePointToWallSnap(Player player, UpdateNodeCursorData data)
	{
		HybridReferences instance = HybridReferences.Instance;
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		Widgets widgetSettings = data.WidgetSettings;
		float num = nodeSegmentSettings.SnapDistance;
		NodeAngleWidget nodeAngleWidget = null;
		int widgetIndex = -1;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetSettings.WidgetAngleCurve.GUID);
		if (widgets != null)
		{
			for (int i = 0; i < widgets.Count; i++)
			{
				NodeAngleWidget nodeAngleWidget2 = (NodeAngleWidget)widgets[i];
				if (nodeAngleWidget2.IsPointToWall)
				{
					widgetIndex = i;
					UI.Get<UIFloatingText>(player.PlayerIndex).HideItemByID(nodeAngleWidget2.TextID);
					nodeAngleWidget = nodeAngleWidget2;
				}
			}
		}
		if (data.NodeCursor.StickToNode == null && data.NodeCursor.StickToSegment != null && data.FirstSegmentPoint != null)
		{
			if (nodeAngleWidget == null)
			{
				nodeAngleWidget = WidgetManager.Instance.CreateWidget<NodeAngleWidget>(player.PlayerIndex, widgetSettings.WidgetAngleCurve.GUID, "PointToWallWidget");
				nodeAngleWidget.Transform.localScale = widgetSettings.WidgetAngleCurve.WidgetVisuals[0].Scale;
				if (widgetSettings.WidgetAngleCurve.IsVisible)
				{
					nodeAngleWidget.MeshFilter.mesh = instance.SegmentAngleWidgetMesh;
					nodeAngleWidget.MeshRenderer.material = new Material(instance.SegmentAngleWidgetMaterial);
				}
				nodeAngleWidget.IsPointToWall = true;
			}
			Vector3 closestPointOnSegmentA = data.ClosestPointOnSegmentA;
			closestPointOnSegmentA.y = data.CursorPosition.y;
			Vector3 closestPointOnSegmentB = data.ClosestPointOnSegmentB;
			closestPointOnSegmentB.y = data.CursorPosition.y;
			Vector3 position = data.FirstSegmentPoint.Position;
			position.y = data.CursorPosition.y;
			if (!InputManager.Alt)
			{
				Vector3 vector = closestPointOnSegmentB - closestPointOnSegmentA;
				Vector3 vector2 = Vector3.Dot(position - closestPointOnSegmentA, vector) / Vector3.Dot(vector, vector) * vector;
				Vector3 vector3 = closestPointOnSegmentA + vector2;
				for (float num2 = 0f; num2 < 360f; num2 += nodeSegmentSettings.SnapAngleInterval)
				{
					Vector3 vector4 = (Vector3)MathService.RotatePointAroundPivot(vector3, position, new float3(0f, num2, 0f)) - position;
					Vector3 intersection = default(Vector3);
					bool segmentIntersection = MathService.GetSegmentIntersection(position, position + vector4 * 1000f, closestPointOnSegmentA, closestPointOnSegmentB, out intersection);
					float num3 = math.distance(intersection, data.CursorPosition);
					if (segmentIntersection && num3 < num)
					{
						num = num3;
						data.NodeCursorWidget.Transform.localPosition = intersection;
						data.CursorPosition = intersection;
					}
				}
			}
			float3 float5 = math.normalize(data.CursorPosition - closestPointOnSegmentB);
			Vector3 lookAt = data.CursorPosition - closestPointOnSegmentB;
			int num4 = Mathf.RoundToInt(Vector3.SignedAngle(closestPointOnSegmentA - closestPointOnSegmentB, data.CursorPosition - position, Vector3.up));
			if (num4 <= -90)
			{
				lookAt = data.CursorPosition - closestPointOnSegmentA;
			}
			else if (num4 > 90 || (num4 >= -90 && num4 < 0))
			{
				lookAt = data.CursorPosition - position;
			}
			if (num4 <= 90 && num4 >= -90)
			{
				float5 = math.normalize(data.CursorPosition - closestPointOnSegmentA);
			}
			else if (num4 > 90)
			{
				float5 = math.normalize(position - data.CursorPosition);
			}
			if (num4 > 90)
			{
				num4 = 180 - num4;
			}
			if (num4 < -90)
			{
				num4 += 180;
			}
			nodeAngleWidget.LookAt = lookAt;
			nodeAngleWidget.SignedAngle = num4;
			nodeAngleWidget.Position = data.CursorPosition;
			nodeAngleWidget.Direction = float5;
		}
		else if (nodeAngleWidget != null)
		{
			WidgetManager.Instance.DestroyWidget(player.PlayerIndex, widgetSettings.WidgetAngleCurve.GUID, widgetIndex);
			WidgetManager.Instance.CleanWidgetArray(player.PlayerIndex, widgetSettings.WidgetAngleCurve.GUID);
		}
	}

	private void LastClampCursor(Player player, UpdateNodeCursorData data)
	{
		if (data.FirstSegmentPoint == null)
		{
			return;
		}
		data.ClosestIntersectionPoint = data.CursorPosition;
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
		{
			if (!allSegment.gameObject.activeInHierarchy || allSegment.PlacementPlayer != -1 || (allSegment.SegmentType == SegmentTypes.Wall && allSegment.Layer != data.CurrentFloorLayer) || (player.LotBuiltOnAnywhere != 0L && allSegment.SegmentType == SegmentTypes.LotPerimeter))
			{
				continue;
			}
			bool isCurved = allSegment.IsCurved;
			if (!data.IsCurvedSegment && !isCurved && (allSegment.NodeA == data.FirstSegmentPoint || allSegment.NodeB == data.FirstSegmentPoint || data.FirstSegmentConnectedToPoint == allSegment.gameObject))
			{
				continue;
			}
			if (isCurved)
			{
				Bounds bounds = allSegment.GetBounds();
				if (bounds.max.x < data.SegmentBounds.min.x || data.SegmentBounds.max.x < bounds.min.x || bounds.max.y < data.SegmentBounds.min.y || data.SegmentBounds.max.y < bounds.min.y)
				{
					continue;
				}
			}
			Vector3 position = allSegment.NodeA.Position;
			Vector3 position2 = allSegment.NodeB.Position;
			Vector3 vector = Quaternion.AngleAxis(90f, Vector3.up) * (position - position2);
			Vector3 intersection = Vector3.zero;
			Vector3 vector2 = nodeSegmentSettings.WallSideWidth * vector.normalized;
			if (allSegment.SegmentType != SegmentTypes.LotPerimeter && !data.IsCurvedSegment && allSegment.NodeA != data.FirstSegmentPoint && allSegment.NodeB != data.FirstSegmentPoint)
			{
				if (MathService.GetSegmentIntersection(data.FirstPointPosition, data.CursorPosition, position + vector2, position - vector2, out intersection) && math.distance(intersection, data.FirstPointPosition) < math.distance(data.ClosestIntersectionPoint, data.FirstPointPosition))
				{
					data.ClosestIntersectionPoint = intersection;
				}
				if (MathService.GetSegmentIntersection(data.FirstPointPosition, data.CursorPosition, position2 + vector2, position2 - vector2, out intersection) && math.distance(intersection, data.FirstPointPosition) < math.distance(data.ClosestIntersectionPoint, data.FirstPointPosition))
				{
					data.ClosestIntersectionPoint = intersection;
				}
			}
			for (int i = 0; i < allSegment.SegmentPoints.Count - 1; i++)
			{
				Vector3 q = allSegment.SegmentPoints[i];
				Vector3 q2 = allSegment.SegmentPoints[i + 1];
				Vector3 intersection2 = Vector3.zero;
				if (MathService.GetSegmentIntersection(data.FirstPointPosition, data.CursorPosition, q, q2, out intersection2) && math.distance(intersection2, data.FirstPointPosition) < math.distance(data.ClosestIntersectionPoint, data.FirstPointPosition) && math.distance(data.FirstPointPosition, intersection2) > 0.01f)
				{
					data.ClosestIntersectionPoint = intersection2;
				}
			}
			if (!data.IsCurvedSegment)
			{
				continue;
			}
			Vector3 realFirstPointPosition = data.RealFirstPointPosition;
			realFirstPointPosition.y = allSegment.SegmentPoints[0].y;
			Vector3 cursorPosition = data.CursorPosition;
			cursorPosition.y = allSegment.SegmentPoints[0].y;
			for (int j = 0; j < allSegment.SegmentPoints.Count - 1; j++)
			{
				Vector3 q3 = allSegment.SegmentPoints[j];
				Vector3 q4 = allSegment.SegmentPoints[j + 1];
				Vector3 intersection3 = Vector3.zero;
				for (int k = 0; k < player.SegmentInPlacement.SegmentPoints.Count - 1; k++)
				{
					if (MathService.GetSegmentIntersection(player.SegmentInPlacement.SegmentPoints[k], player.SegmentInPlacement.SegmentPoints[k + 1], q3, q4, out intersection3) && math.distance(realFirstPointPosition, intersection3) > 0.01f && math.distance(cursorPosition, intersection3) > nodeSegmentSettings.SnapDistance)
					{
						data.NodeCursor.PositionIllegal = true;
					}
				}
			}
		}
		if (!player.IsEditingTown && player.LotBuiltOnAnywhere == 0L)
		{
			Wall wallSettings = data.WallSettings;
			Vector3 item = ZoneManager.Instance.ClampInsideLots(data.ClosestIntersectionPoint, (float)wallSettings.DefaultThickness * wallSettings.ThicknessUnits * 0.5f).Item2;
			data.ClosestIntersectionPoint = item;
		}
		data.CursorPosition = data.ClosestIntersectionPoint;
	}

	private void TestNodeExtendedLineAlignment(Vector3 pA, Vector3 pB, UpdateNodeCursorData data, bool isPerpendicular, bool isCurved)
	{
		Vector3 firstPointPosition = data.FirstPointPosition;
		bool isSnappedToAngle = data.IsSnappedToAngle;
		Vector3 angleSnapDirection = data.AngleSnapDirection;
		Vector3 vector = pB - pA;
		if (isPerpendicular)
		{
			vector = Quaternion.AngleAxis(90f, Vector3.up) * vector;
		}
		Vector3 vector2 = MathService.GetClosestPointOnInfiniteLine(pA, vector, data.CursorPosition);
		float x = math.distance(vector2, data.CursorPosition);
		if (isCurved && !isPerpendicular)
		{
			float num = math.distance(pA, vector2);
			float num2 = math.distance(pB, pA);
			float num3 = math.distance(pA, data.CursorPosition);
			float num4 = math.distance(pB, data.CursorPosition);
			if (num <= num2 || num3 < num4)
			{
				return;
			}
		}
		if ((isPerpendicular && MathService.AreDirectionsParralel(vector, pA - firstPointPosition) && math.distance(firstPointPosition, vector2) > math.distance(firstPointPosition, pA)) || math.sqrt(x) >= data.NodeSegmentSettings.SnapDistance)
		{
			return;
		}
		(Vector3, Vector3) tuple = (pA, vector2);
		if (!isPerpendicular)
		{
			bool flag = math.distance(data.CursorPosition, pA) < math.distance(data.CursorPosition, pB);
			tuple.Item1 = (flag ? pA : pB);
			tuple.Item2 = vector2;
		}
		if (math.distance(data.CursorPosition, tuple.Item1) > data.CameraDistance * data.NodeSegmentSettings.ExtensionLineMaxDistanceModifier)
		{
			return;
		}
		Vector3 vector3 = tuple.Item2 - tuple.Item1;
		foreach (SegmentObject item in (data.FirstPointLotGUID == 0L) ? SegmentManager.Instance.GetSegmentsInOwnLots() : SegmentManager.Instance.GetLotSegments(data.FirstPointLotGUID))
		{
			if (!item.gameObject.activeInHierarchy || item.PlacementPlayer != -1 || item.Layer != data.CurrentFloorLayer)
			{
				continue;
			}
			for (int i = 0; i < item.SegmentPoints.Count - 1; i++)
			{
				Vector3 vector4 = item.SegmentPoints[i];
				Vector3 vector5 = item.SegmentPoints[i + 1];
				Vector3 intersection = Vector3.zero;
				if ((!tuple.Item1.Equals(vector4) && !tuple.Item1.Equals(vector5) && MathService.GetSegmentIntersection(tuple.Item1, tuple.Item2, vector4, vector5, out intersection) && math.distance(intersection, tuple.Item1) > 0f && math.distance(intersection, vector4) > 0f && math.distance(intersection, vector5) > 0f) || (!firstPointPosition.Equals(Vector3.zero) && !firstPointPosition.Equals(vector4) && !firstPointPosition.Equals(vector5) && MathService.GetSegmentIntersection(firstPointPosition, tuple.Item2, vector4, vector5, out intersection) && math.distance(intersection, firstPointPosition) > 0f && math.distance(intersection, vector4) > 0f && math.distance(intersection, vector5) > 0f))
				{
					return;
				}
			}
		}
		bool flag2 = true;
		if (isSnappedToAngle && MathService.AreDirectionsParralel(vector3, angleSnapDirection))
		{
			return;
		}
		for (int j = 0; j < data.ExtensionLines.Count; j++)
		{
			(Vector3, Vector3) tuple2 = data.ExtensionLines[j];
			Vector3 vector6 = tuple2.Item2 - tuple2.Item1;
			bool num5 = MathService.AreDirectionsParralel(vector3, vector6);
			if (num5 && vector3.sqrMagnitude < vector6.sqrMagnitude)
			{
				data.ExtensionLines[j] = tuple;
			}
			if (num5 || math.distance(tuple2.Item2, tuple.Item2) < 0.0001f)
			{
				flag2 = false;
			}
		}
		if (flag2)
		{
			data.ExtensionLines.Add(tuple);
		}
	}

	private bool CheckIfPointCanSnap(Vector3 point, ulong currentLotGUID, UpdateNodeCursorData data)
	{
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		foreach (NodeObject item in (currentLotGUID == 0L) ? NodeManager.Instance.GetNodesInOwnLots() : NodeManager.Instance.GetLotNodes(currentLotGUID))
		{
			if (item.IsSnappable && item.PlacementPlayer == -1 && Vector3.Distance(item.Position, point) < nodeSegmentSettings.SnapDistance)
			{
				return false;
			}
		}
		foreach (SegmentObject item2 in (currentLotGUID == 0L) ? SegmentManager.Instance.GetSegmentsInOwnLots() : SegmentManager.Instance.GetLotSegments(currentLotGUID))
		{
			if (item2.gameObject.activeInHierarchy && item2.IsSnappable && item2.PlacementPlayer == -1)
			{
				Vector3 position = item2.NodeA.Position;
				Vector3 position2 = item2.NodeB.Position;
				if (Mathf.Abs(Vector3.Distance(position, point) + Vector3.Distance(position2, point) - Vector3.Distance(position, position2)) < nodeSegmentSettings.SnapDistance)
				{
					return false;
				}
			}
		}
		return true;
	}

	private Vector3 GetIntersectionPoint(Vector3 line0origin, Vector3 line0point, Vector3 line1origin, Vector3 line1point, Vector3 cursorPosition, UpdateNodeCursorData data)
	{
		NodeSegment nodeSegmentSettings = data.NodeSegmentSettings;
		line0origin.y = cursorPosition.y;
		line0point.y = cursorPosition.y;
		line1origin.y = cursorPosition.y;
		line1point.y = cursorPosition.y;
		float num = math.distance(line0point, cursorPosition);
		bool found = false;
		float3 intersectionPointBetweenInfiniteLinesXZ = MathService.GetIntersectionPointBetweenInfiniteLinesXZ(line0origin, line0point, line1origin, line1point, out found);
		float num2 = math.distance(intersectionPointBetweenInfiniteLinesXZ, cursorPosition);
		if (found && num2 < nodeSegmentSettings.SnapDistance)
		{
			return intersectionPointBetweenInfiniteLinesXZ;
		}
		if (num < nodeSegmentSettings.SnapDistance)
		{
			return line0point;
		}
		return cursorPosition;
	}

	private bool ShouldSnap(NodeObject firstPoint, NodeObject testPoint, float maxDistance)
	{
		if (firstPoint == null)
		{
			return true;
		}
		Vector3 position = firstPoint.Position;
		Vector3 position2 = testPoint.Position;
		position.y = 0f;
		position2.y = 0f;
		return Vector3.Distance(position, position2) - 0.25f <= maxDistance;
	}

	private bool IsCursorActive(Player player, Widgets widgetSettings)
	{
		ulong gUID = widgetSettings.WidgetNodeCursor.GUID;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, gUID);
		if (player.State != GameStates.PlaceSegment || player.CatalogueOpened)
		{
			bool num = widget != null;
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetSettings.WidgetAngleCurve.GUID);
			if (num)
			{
				WidgetManager.Instance.DestroyWidget(player.PlayerIndex, gUID, 0);
				WidgetManager.Instance.CleanWidgetArray(player.PlayerIndex, gUID);
				foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
				{
					segmentsInOwnLot.IsSnappable = false;
				}
				foreach (NodeObject nodesInOwnLot in NodeManager.Instance.GetNodesInOwnLots())
				{
					nodesInOwnLot.IsSnappable = false;
				}
				foreach (WidgetVisual widget2 in WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetSettings.WidgetNodeCursorExtensionLine.GUID))
				{
					widget2.Transform.localScale = Vector3.zero;
				}
				player.NodeCursor = null;
			}
			return false;
		}
		return true;
	}

	private void UpdateCircleWidget(Player player, UpdateNodeCursorData data)
	{
		Widgets widgetSettings = data.WidgetSettings;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetSettings.WidgetNodeCircle.GUID);
		if (widgets == null)
		{
			return;
		}
		foreach (VisualNodeCircleWidget item in widgets)
		{
			if (!(item.Node != null))
			{
				if (data.PreviewWidgetFound)
				{
					item.Transform.localPosition = data.PreviewWidgetPosition + new Vector3(0f, 0.011f, 0f);
					item.Transform.localScale = data.WidgetSettings.WidgetNodeCircle.WidgetVisuals[0].Scale;
				}
				else
				{
					item.Transform.localScale = Vector3.zero;
				}
			}
		}
	}

	private void UpdateNodeCursorSize(Player player, UpdateNodeCursorData data)
	{
		int num = player.CurrentFullWallHeight;
		if (player.CurrentSegmentType == SegmentTypes.Wall)
		{
			if (data.NodeCursor.StickToSegment != null)
			{
				int cluster = data.NodeCursor.StickToSegment.Cluster;
				int layer = data.NodeCursor.StickToSegment.Layer;
				num = WallHeightManager.Instance.GetWallHeight(data.NodeCursor.StickToSegment.LotPlacedOnGUID, cluster, layer);
			}
			if (data.NodeCursor.StickToNode != null)
			{
				int cluster2 = data.NodeCursor.StickToNode.Cluster;
				int layer2 = data.NodeCursor.StickToNode.Layer;
				num = WallHeightManager.Instance.GetWallHeight(data.NodeCursor.StickToNode.LotPlacedOnGUID, cluster2, layer2);
			}
			if (player.CurrentWallHeightType == WallHeightType.HalfWall)
			{
				num = player.CurrentHalfWallHeight;
			}
		}
		data.NodeCursorWidget.Transform.localScale = new float3(data.NodeCursorWidget.Transform.localScale.x, 100f * (float)num * data.WallSettings.StepHeight + 0.01f, data.NodeCursorWidget.Transform.localScale.z);
	}
}
