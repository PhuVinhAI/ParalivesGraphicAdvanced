using Setting;

public class EndRaiseSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up || player.PlayerActionBlockedByUIWindow)
		{
			SegmentRaisePreviewWidget segmentRaisePreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentRaisePreview.GUID) as SegmentRaisePreviewWidget;
			if (!(segmentRaisePreviewWidget == null) && !(segmentRaisePreviewWidget.SegmentToRaise == null))
			{
				SystemManager.Instance.RegisterMessage(new MessageChangeSegmentHeight
				{
					Difference = segmentRaisePreviewWidget.Difference,
					SegmentToChange = segmentRaisePreviewWidget.SegmentToRaise,
					PlayerIndex = player.PlayerIndex
				});
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentRaisePreview.GUID);
			}
		}
	}
}
