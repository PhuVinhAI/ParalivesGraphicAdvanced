namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class WeightedBodyPreset
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Preset), "Presets", true)]
	public ulong BodyPreset;

	public int Weight;
}
