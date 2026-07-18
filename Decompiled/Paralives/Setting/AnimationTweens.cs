using UnityEngine;

namespace Setting;

public class AnimationTweens : SettingBase
{
	public AnimationTween[] AllAnimationTweens;

	[Header("Defaults")]
	[SettingItemReference(typeof(AnimationTweens), "AllAnimationTweens", true)]
	[Tooltip("Used for all items")]
	public ulong ItemPlacementDefaultAnimationTween;

	[Tooltip("Used for walls")]
	[SettingItemReference(typeof(AnimationTweens), "AllAnimationTweens", true)]
	public ulong WallPlacementAnimationTween;

	public AnimationTween GetTweenByGUID(ulong guid)
	{
		AnimationTween[] allAnimationTweens = AllAnimationTweens;
		foreach (AnimationTween animationTween in allAnimationTweens)
		{
			if (animationTween.GUID == guid)
			{
				return animationTween;
			}
		}
		return null;
	}
}
