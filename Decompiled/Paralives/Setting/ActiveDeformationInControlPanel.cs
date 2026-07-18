namespace Setting;

public class ActiveDeformationInControlPanel
{
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong DeformationGUID;

	public float Value;

	[SettingItemReference(typeof(Genetics), "FloatTraitTypes", true)]
	public ulong Type;
}
