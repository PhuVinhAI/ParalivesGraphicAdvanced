using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateSegmentAngleWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetAngleCurve.GUID);
		if (player.SegmentInPlacement == null || widgets == null)
		{
			return;
		}
		NodeAngleWidget nodeAngleWidget = null;
		int widgetIndex = -1;
		for (int i = 0; i < widgets.Count; i++)
		{
			NodeAngleWidget nodeAngleWidget2 = widgets[i] as NodeAngleWidget;
			if (nodeAngleWidget2.IsSegmentWidget)
			{
				nodeAngleWidget = nodeAngleWidget2;
				widgetIndex = i;
			}
		}
		if (nodeAngleWidget == null)
		{
			return;
		}
		UI.Get<UIFloatingText>(player.PlayerIndex).HideItemByID(nodeAngleWidget.TextID);
		Vector3 localPosition = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCursor.GUID).Transform.localPosition;
		if (player.SegmentInPlacement.IsCurved)
		{
			WidgetManager.Instance.DestroyWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetAngleCurve.GUID, widgetIndex);
			WidgetManager.Instance.CleanWidgetArray(player.PlayerIndex, Settings.Get<Widgets>().WidgetAngleCurve.GUID);
			return;
		}
		Vector3 position = nodeAngleWidget.StartNode.Position;
		position.y = localPosition.y;
		Vector3 vector = Vector3.Normalize(localPosition - position);
		int num = 360;
		Vector3 lookAt = Vector3.zero;
		bool flipTextAngle = true;
		SegmentObject nodeEditSplitStartSegment = player.SegmentInPlacement.NodeA.NodeEditSplitStartSegment;
		Vector3 vector2 = Vector3.zero;
		if (nodeEditSplitStartSegment != null)
		{
			vector2 = (nodeEditSplitStartSegment.NodeA.Position - nodeEditSplitStartSegment.NodeB.Position).normalized;
		}
		foreach (NodeAngleSnaps nodeAngleSnap in player.NodeAngleSnaps)
		{
			for (int j = 0; j < nodeAngleSnap.AngleSnaps.Count; j++)
			{
				Vector3 item = nodeAngleSnap.AngleSnaps[j].Item1;
				int num2 = ((nodeEditSplitStartSegment == null) ? Mathf.RoundToInt(Vector3.SignedAngle(item, vector, Vector3.up)) : Mathf.RoundToInt(Vector3.SignedAngle(vector2, vector, Vector3.up)));
				int num3 = Mathf.Abs(num2);
				if (num3 < num)
				{
					flipTextAngle = true;
					num = num3;
					if (num3 > num2 || num3 == 180)
					{
						flipTextAngle = false;
						lookAt = -vector;
					}
					else
					{
						lookAt = -item;
					}
				}
			}
		}
		nodeAngleWidget.LookAt = lookAt;
		nodeAngleWidget.SignedAngle = num;
		nodeAngleWidget.Position = position;
		nodeAngleWidget.Direction = vector;
		nodeAngleWidget.FlipTextAngle = flipTextAngle;
	}
}
