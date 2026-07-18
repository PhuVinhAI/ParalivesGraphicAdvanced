using Setting;

public class UIStoryboardElementEditCharacterAnimation
{
	[AssetInspector(AssetType.Animation)]
	public ulong Animation;

	[SettingItemReference(typeof(Animations), "AllAnimations", true)]
	public ulong AnimationContainer;

	[VisibilityBasedOnUndefinedUlongField("Animation", false)]
	public float AnimationFadeInDuration;

	[VisibilityBasedOnUndefinedUlongField("Animation", false)]
	public bool FreezeAnimationPose;

	[VisibilityBasedOnBoolField("FreezeAnimationPose", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float FreezeAnimationPoseNormalizedTime;
}
