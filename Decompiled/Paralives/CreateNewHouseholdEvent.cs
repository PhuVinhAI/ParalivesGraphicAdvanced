using Setting;

public class CreateNewHouseholdEvent : ParaMessageSystem<MessageCreateNewHousehold>
{
	public override void UpdateMessage(MessageCreateNewHousehold message)
	{
		UI.Get<UIPrompt>().ShowYesNo("UIPrompt_NewHousehold", "UIPrompt_NewHouseholdWarning", delegate
		{
			HouseholdManager.Instance.CreateNewHousehold(message.PlayerIndex);
			PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).HybridCamera.FreeCamera.TargetDistance = Settings.Get<FreeCamera>().MaxZoomDistance;
			UI.Get<UIEscapeMenu>(message.PlayerIndex).Hide();
		}, defaultIsYes: true, null, 0uL, 0uL);
	}
}
