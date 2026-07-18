using Animancer;
using Setting;
using UnityEngine;

[TranslatedLabel("UIPhotoMode_")]
public class UIPhotoModeData
{
	[Header("Situation")]
	[Slider(0f, 1440f)]
	[Round(0)]
	public float TimeOfDay;

	[AssetInspector(AssetType.Animation)]
	public ulong Animation;

	[Slider(0f, 1f)]
	[Round(2)]
	public float AnimationTime;

	[SettingItemReference(typeof(CensoredEffect), "BoneGroups", true)]
	public ulong CharacterCensoring;

	[VisibilityBasedOnUndefinedUlongField("CharacterCensoring", false)]
	[SettingItemReference(typeof(CensoredEffect), "Rendering", true)]
	public ulong CensoringEffect;

	[Header("ImageEffects")]
	public bool DepthOfField;

	[VisibilityBasedOnBoolField("DepthOfField", true)]
	public float FocusDistance = 2f;

	[VisibilityBasedOnBoolField("DepthOfField", true)]
	[Round(0)]
	[Slider(1f, 300f)]
	public float FocalLength = 50f;

	[VisibilityBasedOnBoolField("DepthOfField", true)]
	[Round(1)]
	[Slider(1f, 32f)]
	public float Aperture = 5.6f;

	[SettingItemReference(typeof(PostProcessingPresets), "AllPostProcessingPresets", true)]
	public ulong Filter;

	[Slider(0f, 1f)]
	[Round(2)]
	[VisibilityBasedOnUndefinedUlongField("Filter", false)]
	public float FilterIntensity = 1f;

	public AnimancerState CurrentAnimancerState { get; set; }
}
