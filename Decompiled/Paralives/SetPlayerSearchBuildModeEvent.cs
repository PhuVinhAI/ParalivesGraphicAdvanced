using Setting;

public class SetPlayerSearchBuildModeEvent : ParaMessageSystem<MessageSetPlayerSearchBuildMode>
{
	public override void UpdateMessage(MessageSetPlayerSearchBuildMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (player.CanGoToBuildMode())
		{
			if (player.State == GameStates.Photo)
			{
				UI.Get<UIPhotoMode>(player.PlayerIndex).ExitPhotoMode(null);
			}
			player.State = GameStates.BuildMode;
			UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(message.PlayerIndex);
			uIBuildModeCatalog.SelectTag(0, Settings.Get<BuildModeCatalogTags>().Search);
			uIBuildModeCatalog.Show();
			uIBuildModeCatalog.InputFieldSearch.ActivateInputField();
			uIBuildModeCatalog.InputFieldSearch.Select();
		}
	}
}
