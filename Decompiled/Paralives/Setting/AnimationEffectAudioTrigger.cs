namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("AudioContainer", "")]
public class AnimationEffectAudioTrigger
{
	[AlwaysHidden]
	public ulong GUID;

	[Slider(0f, 100f)]
	[Round(0)]
	public float StartTimePercentage;

	public bool Skinnable;

	[VisibilityBasedOnBoolField("Skinnable", false)]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioContainer;

	[VisibilityBasedOnBoolField("Skinnable", true)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinTag;

	public bool StopAudioWhenAnimationStops;

	public bool StopAudioWhenActionStops;

	[VisibilityBasedOnBoolField("StopAudioWhenActionStops", true)]
	public bool CanPlayIfAlreadyPlaying = true;

	public bool StopAudioWhenInteractionStops = true;
}
