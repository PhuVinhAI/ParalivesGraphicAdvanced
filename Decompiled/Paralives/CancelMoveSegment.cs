using Setting;

public class CancelMoveSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		SegmentMovePreviewWidget segmentMovePreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID) as SegmentMovePreviewWidget;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		if (hybridPlayer.ButtonCancel.Down && !(segmentMovePreviewWidget == null))
		{
			if (hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick)
			{
				hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick = false;
			}
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID);
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentSidePreview.GUID);
		}
	}
}
