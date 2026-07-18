using Setting;
using UnityEngine;

public class CleanupSegmentPlacementEvent : ParaMessageSystem<MessageCleanupSegmentPlacement>
{
	public override void UpdateMessage(MessageCleanupSegmentPlacement message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		foreach (GameObject item in player.DestroyWhenSegmentIsDone)
		{
			Object.Destroy(item);
		}
		player.DestroyWhenSegmentIsDone.Clear();
		if (player.ExistingStartNode != null)
		{
			player.ExistingStartNode.PlacementPlayer = -1;
			player.ExistingStartNode = null;
		}
		player.NodeAngleSnaps.Clear();
		Widgets widgets = Settings.Get<Widgets>();
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgets.WidgetAngleCurve.GUID);
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgets.WidgetCurvedWallControl.GUID);
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgets.WidgedCurvedWallExtensionLine.GUID);
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgets.WidgetMeasuringLine.GUID);
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgets.WidgetMeasurineLinePoint.GUID);
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgets.WidgetRightAngle.GUID);
		ulong profilePerfectCurveText = Settings.Get<FloatingText>().ProfilePerfectCurveText;
		UI.Get<UIFloatingText>(player.PlayerIndex).HideAllItemsWithProfile(profilePerfectCurveText);
	}
}
