using System;
using UnityEngine;

namespace TriLibCore.Mappers;

[CreateAssetMenu(menuName = "TriLib/Mappers/Animation Clip/Legacy To Humanoid Animation Clip Mapper", fileName = "LegacyToHumanoidAnimationClipMapper")]
[Obsolete("This mapper is not used anymore as Unity does not support runtime Generic AnimationClips creation")]
public class LegacyToHumanoidAnimationClipMapper : AnimationClipMapper
{
	public AnimationClip MecanimAnimationClipTemplate;

	public override AnimationClip[] MapArray(AssetLoaderContext assetLoaderContext, AnimationClip[] sourceAnimationClips)
	{
		return sourceAnimationClips;
	}
}
