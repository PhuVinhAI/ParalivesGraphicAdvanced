using UnityEngine;

namespace TriLibCore.Mappers;

public class AnimationClipMapper : ScriptableObject
{
	public virtual AnimationClip[] MapArray(AssetLoaderContext assetLoaderContext, AnimationClip[] sourceAnimationClips)
	{
		return sourceAnimationClips;
	}
}
