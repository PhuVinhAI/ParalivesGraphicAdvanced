using UnityEngine;

namespace TriLibCore.Mappers;

public abstract class AnimatorControllerMapper : ScriptableObject
{
	public abstract void Map(AssetLoaderContext assetLoaderContext, AnimationClip source);
}
