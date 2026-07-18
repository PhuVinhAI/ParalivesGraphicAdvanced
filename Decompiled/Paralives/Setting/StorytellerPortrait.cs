namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StorytellerPortrait : SettingBase
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Portrait;
}
