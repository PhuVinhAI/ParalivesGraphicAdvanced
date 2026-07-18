using Setting;

public class SetPlayerWallModeEvent : ParaMessageSystem<MessageSetPlayerWallMode>
{
	public override void UpdateMessage(MessageSetPlayerWallMode message)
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
		uIBuildModeCatalog.SetModeFromShortcut(GameStates.PlaceSegment, SegmentTypes.Wall, Settings.Get<BuildModeCatalogTags>().WallModeTag);
	}
}
