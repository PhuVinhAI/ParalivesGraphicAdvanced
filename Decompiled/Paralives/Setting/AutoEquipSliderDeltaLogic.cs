namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AutoEquipSliderDeltaLogic
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong Slider1;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong Slider2;

	[Slider(-1f, 1f)]
	[Round(2)]
	public float SliderDeltaThreshold;

	public ComparaisonOperator SliderThresholdOperation;

	[Slider(0f, 1f)]
	[Round(2)]
	public float FadeRange;
}
