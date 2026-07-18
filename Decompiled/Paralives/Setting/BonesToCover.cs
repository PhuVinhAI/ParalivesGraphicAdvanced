using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "", DisplayNameFieldName = "BoneName")]
public class BonesToCover
{
	public ulong GUID;

	public string BoneName;

	public float Radius = 0.3f;

	public Vector3 Offset;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong OnlyEnableIfSliderIsActive;
}
