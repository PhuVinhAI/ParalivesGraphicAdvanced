using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Mappers;

[CreateAssetMenu(menuName = "TriLib/Mappers/Animation Clip/By Name Animator Override Animation Clip Mapper", fileName = "ByNameAnimatorOverrideAnimationClipMapper")]
public class ByNameAnimatorOverrideAnimationClipMapper : AnimatorOverrideAnimationClipMapper
{
	[Header("Left = Animator Override Clip Names, Right = Loaded Clip Names")]
	public StringComparisonMode StringComparisonMode;

	public bool CaseInsensitive = true;

	public override AnimationClip[] MapArray(AssetLoaderContext assetLoaderContext, AnimationClip[] sourceAnimationClips)
	{
		if (AnimatorOverrideController != null)
		{
			foreach (AnimationClip animationClip in sourceAnimationClips)
			{
				List<KeyValuePair<AnimationClip, AnimationClip>> list = new List<KeyValuePair<AnimationClip, AnimationClip>>(AnimatorOverrideController.overridesCount);
				AnimatorOverrideController.GetOverrides(list);
				for (int j = 0; j < list.Count; j++)
				{
					KeyValuePair<AnimationClip, AnimationClip> keyValuePair = list[j];
					string left = keyValuePair.Key.name;
					string right = animationClip.name;
					if (StringComparer.Matches(StringComparisonMode, CaseInsensitive, left, right))
					{
						list[j] = new KeyValuePair<AnimationClip, AnimationClip>(keyValuePair.Key, animationClip);
					}
				}
				AnimatorOverrideController.ApplyOverrides(list);
			}
		}
		return base.MapArray(assetLoaderContext, sourceAnimationClips);
	}
}
