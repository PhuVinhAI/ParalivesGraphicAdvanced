using GameSettings;

public class AssetSavedGameStats : AssetJSONBase<Stats>
{
	public const string SavedGameStatsFileExtension = "gamestats";

	public override AssetType AssetType => AssetType.SavedGameStats;

	public override bool LoadAtStart => true;
}
