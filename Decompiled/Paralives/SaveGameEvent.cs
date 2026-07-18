using Setting;

public class SaveGameEvent : ParaMessageSystem<MessageSaveGame>
{
	public override void UpdateMessage(MessageSaveGame message)
	{
		Player.SaveStatus saveStatus = PlayerManager.Instance.HybridPlayer1.Player.CanSave();
		if (!message.Force)
		{
			switch (saveStatus)
			{
			default:
				UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("Error_CannotSaveRightNow_" + saveStatus));
				return;
			case Player.SaveStatus.NotLoaded:
				return;
			case Player.SaveStatus.CanSave:
				break;
			}
		}
		GameSavingManager.Instance.CreateRequest(fromAutoSave: false, isCopyingSaveAsDefaultTown: false, message.ShouldQuitAfterwards, message.ShouldMainMenuAfterwards);
	}
}
