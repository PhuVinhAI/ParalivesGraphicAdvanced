using UnityEngine;

namespace TriLibCore.Mappers;

public class AnimatorOverrideAnimationClipMapper : AnimationClipMapper
{
	public AnimatorOverrideController AnimatorOverrideController;

	public override AnimationClip[] MapArray(AssetLoaderContext assetLoaderContext, AnimationClip[] sourceAnimationClips)
	{
		Animator component = assetLoaderContext.RootGameObject.GetComponent<Animator>();
		if (component == null || AnimatorOverrideController == null)
		{
			if (assetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning("Tried to execute an AnimatorOverrideController Mapper on a GameObject without an Animator or without setting an AnimatorOverrideController.");
			}
			return sourceAnimationClips;
		}
		component.runtimeAnimatorController = AnimatorOverrideController;
		return sourceAnimationClips;
	}
}
