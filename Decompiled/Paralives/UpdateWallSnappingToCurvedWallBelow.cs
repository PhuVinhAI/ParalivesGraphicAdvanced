using System;
using Setting;
using UnityEngine;

public class UpdateWallSnappingToCurvedWallBelow : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!player.PlayerActionsAreAllowed || player.SegmentInPlacement == null)
		{
			return;
		}
		NodeObject startingNodeBelow = GetStartingNodeBelow(player);
		if (startingNodeBelow == null || player.GetLotLayer(startingNodeBelow.LotPlacedOnGUID) < 1 || (player.SegmentInPlacement.IsCurved && !player.SegmentInPlacement.IsCurvedPreview))
		{
			return;
		}
		NodeObject snappedNode = player.SnappedNode;
		NodeObject nodeObject = player.SnappedNodeBelow;
		if ((snappedNode == null && nodeObject == null) || InputManager.Alt)
		{
			player.SegmentInPlacement.IsCurved = false;
			player.SegmentInPlacement.IsCurvedPreview = false;
			player.SegmentInPlacement.CurveControlPoint = Vector3.zero;
			WidgetProfile widgetMeasuringLine = Settings.Get<Widgets>().WidgetMeasuringLine;
			if (widgetMeasuringLine.IsVisible)
			{
				MeasuringLineWidget measuringLineWidget = WidgetManager.Instance.CreateWidget<MeasuringLineWidget>(player.PlayerIndex, widgetMeasuringLine.GUID, "Measuring Line");
				measuringLineWidget.Segment = player.SegmentInPlacement;
				measuringLineWidget.MeshRenderer.sharedMaterial = HybridReferences.Instance.MeasuringLineMaterial;
			}
			return;
		}
		if (snappedNode != null)
		{
			foreach (SegmentObject connectedSegment in player.ExistingStartNode.ConnectedSegments)
			{
				if (snappedNode.ConnectedSegments.Contains(connectedSegment) && connectedSegment.IsCurved)
				{
					return;
				}
			}
		}
		if (nodeObject == null)
		{
			foreach (NodeObject item in (startingNodeBelow.LotPlacedOnGUID == 0L) ? NodeManager.Instance.GetNodesInOwnLots() : NodeManager.Instance.GetLotNodes(startingNodeBelow.LotPlacedOnGUID))
			{
				if (snappedNode.Position == item.Position && snappedNode.Layer - 1 == item.Layer && item != startingNodeBelow)
				{
					nodeObject = item;
				}
			}
		}
		if (nodeObject == null || nodeObject == startingNodeBelow)
		{
			return;
		}
		foreach (SegmentObject connectedSegment2 in nodeObject.ConnectedSegments)
		{
			if (startingNodeBelow.ConnectedSegments.Contains(connectedSegment2) && connectedSegment2.IsCurved)
			{
				SegmentWallObject segmentWallObject = (SegmentWallObject)connectedSegment2;
				bool num = startingNodeBelow == connectedSegment2.NodeA;
				player.SegmentInPlacement.IsCurved = true;
				player.SegmentInPlacement.IsCurvedPreview = true;
				player.SegmentInPlacement.CurveControlPoint = connectedSegment2.CurveControlPoint;
				player.SegmentInPlacement.Length = connectedSegment2.Length;
				player.SegmentInPlacement.SegmentPoints = connectedSegment2.SegmentPoints.Copy();
				if (!num)
				{
					player.SegmentInPlacement.SegmentPoints.Reverse();
					player.SegmentInPlacement.CurveControlPoint = connectedSegment2.CurveControlPoint + connectedSegment2.NodeA.Position - connectedSegment2.NodeB.Position;
				}
				player.SegmentInPlacement.CurveControlPoint.y += (float)segmentWallObject.Height * Settings.Get<Wall>().StepHeight;
				break;
			}
		}
	}

	private NodeObject GetStartingNodeBelow(Player player)
	{
		NodeObject existingStartNode = player.ExistingStartNode;
		if (player.GetLotLayer(player.ExistingStartNode.LotPlacedOnGUID) < 1)
		{
			return null;
		}
		if (existingStartNode.Layer > 0)
		{
			foreach (NodeObject item in (existingStartNode.LotPlacedOnGUID == 0L) ? NodeManager.Instance.GetNodesInOwnLots() : NodeManager.Instance.GetLotNodes(existingStartNode.LotPlacedOnGUID))
			{
				if (existingStartNode.Position == item.Position && existingStartNode.Layer - 1 == item.Layer)
				{
					return item;
				}
			}
		}
		return null;
	}
}
