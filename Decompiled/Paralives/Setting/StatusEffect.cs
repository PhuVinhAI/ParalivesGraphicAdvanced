using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StatusEffect
{
	public ulong GUID;

	[TranslatedText("StatusEffect_", "")]
	public string DisplayName;

	[TranslatedText("StatusEffectDescription_", "DisplayName")]
	public ulong Description;

	[Tooltip("If set to false, this status only lasts one frame and needs to be re-added each frame")]
	public bool HasSpecificDuration;

	[VisibilityBasedOnBoolField("HasSpecificDuration", true)]
	[Minutes(true)]
	public float DurationInMinutes;

	[Tooltip("If set to true, this status will last for Together.TimeToFillTheTogetherBar x StatusEffects.TogetherCardIntervalMultiplier")]
	[VisibilityBasedOnBoolField("HasSpecificDuration", true)]
	public bool UsesTogetherCardInterval;

	public EmotionDisplays EmotionDisplay;

	[VisibilityBasedOnEnumField("EmotionDisplay", new int[] { 2, 1, 3 }, false, false)]
	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[VisibilityBasedOnEnumField("EmotionDisplay", new int[] { 3 }, false, false)]
	public Color BackgroundColor;

	[VisibilityBasedOnEnumField("EmotionDisplay", new int[] { 2, 1, 3 }, false, false)]
	public bool IsShownAsMainEmotion;

	public StatusEffectEffect[] Effects;

	[Tooltip("If set to true, this will be re-added every time")]
	public bool Stackable;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	[Header("Debug")]
	[Tooltip("Give this status effect to the selected character for one hour")]
	public Action ActionInjectToSelectedCharacter;
}
