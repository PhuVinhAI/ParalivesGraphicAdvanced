using Setting;

public class SetPlayerTerrainModeEvent : ParaMessageSystem<MessageSetPlayerTerrainMode>
{
	public override void UpdateMessage(MessageSetPlayerTerrainMode message)
	{
		PlayerManager.Instance.Players[message.PlayerIndex].State = GameStates.Terrain;
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(message.PlayerIndex);
		uIBuildModeCatalog.Show();
		uIBuildModeCatalog.SetModeFromShortcut(GameStates.Terrain, SegmentTypes.Null, Settings.Get<BuildModeCatalogTags>().TerrainTools);
	}
}
