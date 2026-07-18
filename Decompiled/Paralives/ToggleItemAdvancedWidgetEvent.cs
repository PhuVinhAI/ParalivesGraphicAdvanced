using Setting;

public class ToggleItemAdvancedWidgetEvent : ParaMessageSystem<MessageToggleItemAdvancedWidget>
{
	public override void UpdateMessage(MessageToggleItemAdvancedWidget message)
	{
		int playerIndex = message.PlayerIndex;
		bool num = WidgetManager.Instance.GetWidget(playerIndex, Settings.Get<Widgets>().WidgetMovementRotationScale.GUID) == null;
		ItemObjectRoot onTargetObject = null;
		if (num)
		{
			Player player = PlayerManager.Instance.Players[playerIndex];
			if (player.ItemSelected != null)
			{
				onTargetObject = player.ItemSelected;
			}
		}
		SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
		{
			PlayerIndex = playerIndex,
			OnTargetObject = onTargetObject
		});
	}
}
