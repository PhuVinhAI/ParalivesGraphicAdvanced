using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Extensions;

public static class AnimationExtensions
{
	public static List<AnimationClip> GetAllAnimationClips(this Animation animation)
	{
		List<AnimationClip> list = new List<AnimationClip>();
		foreach (AnimationState item in animation)
		{
			list.Add(item.clip);
		}
		return list;
	}
}
