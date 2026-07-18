namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("Slider", "")]
public class SliderValue
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong Slider;

	public float Value;
}
