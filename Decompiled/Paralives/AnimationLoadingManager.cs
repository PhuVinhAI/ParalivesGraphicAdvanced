using TriLibCore;
using TriLibCore.General;
using UnityEngine;

public class AnimationLoadingManager : FBXOBJLoadingManagerBase<AnimationLoadingManager>
{
	public override void SetAssetLoaderOptions(AssetLoaderOptions assetLoaderOptions, FBXOBJLoadRequest request)
	{
		base.SetAssetLoaderOptions(assetLoaderOptions, request);
		assetLoaderOptions.AnimationType = AnimationType.Legacy;
		assetLoaderOptions.AnimationWrapMode = WrapMode.Loop;
	}

	protected override void Complete(FBXOBJLoadRequest request)
	{
		if (request.AssetData is AssetAnimation)
		{
			AssetAnimation assetAnimation = request.AssetData as AssetAnimation;
			AnimationClip animation = null;
			AssetUnloader assetUnloader = request.GetAssetUnloader();
			for (int i = 0; i < assetUnloader.Allocations.Count; i++)
			{
				Object obj = assetUnloader.Allocations[i];
				if (obj is AnimationClip)
				{
					animation = (AnimationClip)obj;
					assetUnloader.Allocations.RemoveAt(i);
					i--;
					break;
				}
			}
			assetAnimation.Animation = animation;
		}
		Object.Destroy(request.RootGameObject);
		request.RootGameObject = null;
	}
}
