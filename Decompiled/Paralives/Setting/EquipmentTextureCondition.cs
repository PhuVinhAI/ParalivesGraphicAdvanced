using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class EquipmentTextureCondition
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong Deformation;

	[Header("Above or equal this value")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float Value;
}
