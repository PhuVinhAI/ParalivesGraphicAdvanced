namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("DeformationSliderGUID", "")]
public class RangeLimiterReferencedDeformation
{
	public ulong GUID;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong DeformationSliderGUID;

	public float Weight = 1f;

	[Slider(0f, 1f)]
	[Round(2)]
	public float StartValue;

	[Slider(0f, 1f)]
	[Round(2)]
	public float EndValue = 1f;
}
