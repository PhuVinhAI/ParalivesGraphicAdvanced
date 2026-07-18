namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TimeSpeed
{
	public ulong GUID;

	public string DisplayName;

	public float SpeedMultiplier;

	public float SpeedMultiplierWhenScrollingCredits;

	[AssetInspector(AssetType.Texture)]
	public ulong IconTexture;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioToPlay;
}
