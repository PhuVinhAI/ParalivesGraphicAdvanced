namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("Slider", "")]
public class AutoEquipSliderLogic
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong Slider;

	[Slider(0f, 1f)]
	[Round(2)]
	public float SliderThreshold;

	public ComparaisonOperator SliderThresholdOperation;

	[Slider(0f, 1f)]
	[Round(2)]
	public float FadeRange;
}
