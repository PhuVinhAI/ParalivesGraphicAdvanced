using UnityEngine;

namespace Setting;

public class TownMap : SettingBase
{
	[Slider(0f, 1f)]
	public float CameraRatioToShowTownMap = 0.65f;

	[SettingItemReference(typeof(PostProcessingPresets), "AllPostProcessingPresets", true)]
	public ulong TownMapPostProcessingPresetGUID;

	public Color BackgroundColorForCharacterThumbnailInOccupation;

	[Header("Debug")]
	public bool EnableDisplayingTowniesInTownMapUI;
}
