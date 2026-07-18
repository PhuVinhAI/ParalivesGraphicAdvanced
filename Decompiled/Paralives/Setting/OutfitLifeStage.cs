namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OutfitLifeStage
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public UlongAndGuid[] LifeStage;
}
