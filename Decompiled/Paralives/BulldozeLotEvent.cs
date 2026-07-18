public class BulldozeLotEvent : ParaMessageSystem<MessageBulldozeLot>
{
	public override void UpdateMessage(MessageBulldozeLot message)
	{
		if (!message.DoNotShowPrompt)
		{
			UI.Get<UIPrompt>(message.PlayerIndex).ShowOkCancel("UIPrompt_BulldozeLot", "UIPrompt_BulldozeLotWarning", delegate
			{
				OnBulldoze(message);
			}, defaultIsOK: true, null, 0uL, 0uL);
		}
		else
		{
			OnBulldoze(message);
		}
	}

	private void OnBulldoze(MessageBulldozeLot message)
	{
		LotManager.Instance.BulldozeLot(message.LotGUID, message.PlayerIndex, message.DoNotShowPrompt, message.DoNotClearUndoStack, message.DoNotGiveMoney, fromPlayer: true);
	}
}
