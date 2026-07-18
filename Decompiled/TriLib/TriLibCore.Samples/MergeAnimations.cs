using TriLibCore.General;
using TriLibCore.Mappers;
using UnityEngine;

namespace TriLibCore.Samples;

public class MergeAnimations : MonoBehaviour
{
	public string ModelFilename;

	public string[] AnimationNamesA;

	public string[] AnimationNamesB;

	private MergeAnimationClipsMapper _mergeAnimationClipsMapper;

	private string ModelPath => ModelFilename;

	private void Start()
	{
		if (ModelFilename != null)
		{
			AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
			assetLoaderOptions.AnimationType = AnimationType.Legacy;
			_mergeAnimationClipsMapper = ScriptableObject.CreateInstance<MergeAnimationClipsMapper>();
			_mergeAnimationClipsMapper.AnimationNamesA = AnimationNamesA;
			_mergeAnimationClipsMapper.AnimationNamesB = AnimationNamesB;
			assetLoaderOptions.AnimationClipMappers = new AnimationClipMapper[1] { _mergeAnimationClipsMapper };
			AssetLoader.LoadModelFromFile(ModelPath, null, OnMaterialsLoad, null, null, null, assetLoaderOptions);
		}
	}

	private void OnMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		if (!assetLoaderContext.RootGameObject.TryGetComponent<Animation>(out var component) || _mergeAnimationClipsMapper.MergedAnimationClips == null)
		{
			return;
		}
		foreach (AnimationClipWithCurves mergedAnimationClip in _mergeAnimationClipsMapper.MergedAnimationClips)
		{
			Debug.Log("Playing merged animation: " + mergedAnimationClip.Name);
			component.Play(mergedAnimationClip.Name);
		}
	}
}
