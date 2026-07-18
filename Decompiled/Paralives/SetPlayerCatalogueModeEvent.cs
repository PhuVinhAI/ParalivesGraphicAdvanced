using Setting;

public class SetPlayerCatalogueModeEvent : ParaMessageSystem<MessageSetPlayerCatalogueMode>
{
	public override void UpdateMessage(MessageSetPlayerCatalogueMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (player.CanGoToBuildMode())
		{
			if (player.State == GameStates.Photo)
			{
				UI.Get<UIPhotoMode>(player.PlayerIndex).ExitPhotoMode(GotoBuildMode);
			}
			else
			{
				GotoBuildMode();
			}
		}
	}

	private void GotoBuildMode()
	{
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(0);
		uIBuildModeCatalog.Show();
		uIBuildModeCatalog.SetModeFromShortcut(GameStates.BuildMode, SegmentTypes.Null, Settings.Get<BuildModeCatalogTags>().Catalogue);
	}
}
