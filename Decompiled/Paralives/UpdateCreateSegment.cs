using Setting;
using UnityEngine;

public class UpdateCreateSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.NodeInPlacement == null)
		{
			return;
		}
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCursor.GUID);
		if (widget == null)
		{
			return;
		}
		player.NodeInPlacement.StickToNode = player.NodeCursor.StickToNode;
		player.NodeInPlacement.StickToSegment = player.NodeCursor.StickToSegment;
		player.NodeInPlacement.Position = new Vector3(widget.Transform.localPosition.x, 0f, widget.Transform.localPosition.z);
		if (player.CurrentSegmentType == SegmentTypes.LotPerimeter)
		{
			player.NodeInPlacement.Position = new Vector3(player.NodeInPlacement.Position.x, 0.02f, player.NodeInPlacement.Position.z);
		}
		UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_Cancel", "escape");
		if (Settings.Get<Gameplay>().UsesWallGrid)
		{
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_NoGridAngleSnap", "alt");
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_GridSizeDivide", "shift");
		}
		else
		{
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_NoSnap", "alt");
		}
		if (player.SegmentInPlacement == null)
		{
			return;
		}
		if (player.SegmentInPlacement.SegmentType == SegmentTypes.Wall && player.ExistingStartNode.ConnectedSegments.Count == 0 && player.SegmentBeingSplit == null)
		{
			SegmentWallObject segmentWallObject = (SegmentWallObject)player.SegmentInPlacement;
			SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[segmentWallObject.WallSections.Count - 1];
			int num = 0;
			if (segmentWallSectionObject.RealEndHeight != 0)
			{
				segmentWallSectionObject.EndHeight = segmentWallSectionObject.RealEndHeight;
				num = segmentWallSectionObject.EndHeight;
			}
			if (player.NodeInPlacement.StickToSegment != null && player.NodeInPlacement.StickToSegment.SegmentType == SegmentTypes.Wall)
			{
				num = WallHeightManager.Instance.GetWallHeight(player.NodeInPlacement.LotPlacedOnGUID, player.NodeInPlacement.StickToSegment.Cluster, player.NodeInPlacement.StickToSegment.Layer);
				segmentWallSectionObject.RealEndHeight = segmentWallSectionObject.EndHeight;
				segmentWallSectionObject.EndHeight = num;
			}
			if (player.NodeInPlacement.StickToNode != null && player.NodeInPlacement.StickToNode.SegmentType == SegmentTypes.Wall)
			{
				num = WallHeightManager.Instance.GetWallHeight(player.NodeInPlacement.LotPlacedOnGUID, player.NodeInPlacement.StickToNode.Cluster, player.NodeInPlacement.StickToNode.Layer);
				segmentWallSectionObject.RealEndHeight = segmentWallSectionObject.EndHeight;
				segmentWallSectionObject.EndHeight = num;
			}
			if (num != 0)
			{
				segmentWallObject.Height = num;
			}
		}
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(player.SegmentInPlacement);
		SegmentManager.Instance.DirtyMeshes.AddUnique(player.SegmentInPlacement);
	}
}
