using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Emotion
{
	public ulong GUID;

	[TranslatedText("Emotion_", "")]
	public string DisplayName;

	public bool IsPositiveEmotion = true;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	public bool OverridesEmotionBasedWantOfferCooldown;

	[VisibilityBasedOnBoolField("OverridesEmotionBasedWantOfferCooldown", true)]
	[Minutes(true)]
	public float EmotionBasedWantOfferCooldown;

	public bool OverridesBackgroundColor;

	[VisibilityBasedOnBoolField("OverridesBackgroundColor", true)]
	public Color BackgroundColor;
}
