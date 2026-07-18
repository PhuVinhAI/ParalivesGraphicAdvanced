using Setting;

public class SetPlayerLotModeEvent : ParaMessageSystem<MessageSetPlayerLotMode>
{
	public override void UpdateMessage(MessageSetPlayerLotMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (player.IsEditingTown)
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
		uIBuildModeCatalog.SetModeFromShortcut(GameStates.PlaceSegment, SegmentTypes.LotPerimeter, Settings.Get<BuildModeCatalogTags>().LotPerimeterModeTag);
	}
}
