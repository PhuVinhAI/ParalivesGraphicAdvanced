using System.Collections.Generic;
using TriLibCore.Extensions;
using TriLibCore.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace TriLibCore.Samples;

public class LoadExtraAnimationsSample : MonoBehaviour
{
	[SerializeField]
	private Button _playAnimationTemplate;

	private Animation _baseAnimation;

	private readonly IList<AssetLoaderContext> _loadedAnimations = new List<AssetLoaderContext>();

	private string BaseModelPath => "Models/BuddyBase.fbx";

	private void Start()
	{
		LoadBaseModel();
		LoadAnimation("BuddyIdle.fbx");
		LoadAnimation("BuddyWalk.fbx");
		LoadAnimation("BuddyJump.fbx");
	}

	private void LoadAnimation(string modelFilename)
	{
		string path = FileUtils.SanitizePath(FileUtils.GetFileDirectory(BaseModelPath) + "/" + modelFilename);
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		assetLoaderOptions.ImportMeshes = false;
		assetLoaderOptions.ImportTextures = false;
		assetLoaderOptions.ImportMaterials = false;
		AssetLoader.LoadModelFromFile(path, OnAnimationModelLoad, null, OnProgress, OnError, base.gameObject, assetLoaderOptions);
	}

	private void OnAnimationModelLoad(AssetLoaderContext assetLoaderContext)
	{
		Debug.Log("Animation loaded: " + FileUtils.GetShortFilename(assetLoaderContext.Filename));
		if (_baseAnimation != null)
		{
			AddAnimation(assetLoaderContext);
		}
		else
		{
			_loadedAnimations.Add(assetLoaderContext);
		}
		assetLoaderContext.RootGameObject.SetActive(value: false);
	}

	private void AddAnimation(AssetLoaderContext loadedAnimationContext)
	{
		Animation component = loadedAnimationContext.RootGameObject.GetComponent<Animation>();
		if (component != null)
		{
			string shortFilename = FileUtils.GetShortFilename(loadedAnimationContext.Filename);
			foreach (AnimationClip allAnimationClip in component.GetAllAnimationClips())
			{
				string animationName = shortFilename + "_" + allAnimationClip.name;
				_baseAnimation.AddClip(allAnimationClip, animationName);
				Button button = Object.Instantiate(_playAnimationTemplate, _playAnimationTemplate.transform.parent);
				button.GetComponentInChildren<Text>().text = shortFilename;
				button.gameObject.SetActive(value: true);
				button.onClick.AddListener(delegate
				{
					_baseAnimation.CrossFade(animationName);
				});
			}
		}
		Object.Destroy(loadedAnimationContext.RootGameObject);
	}

	private void LoadBaseModel()
	{
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		AssetLoader.LoadModelFromFile(BaseModelPath, OnBaseModelLoad, OnBaseModelMaterialsLoad, OnProgress, OnError, base.gameObject, assetLoaderOptions);
	}

	private void OnError(IContextualizedError obj)
	{
		Debug.LogError($"An error occurred while loading your Model: {obj.GetInnerException()}");
	}

	private void OnProgress(AssetLoaderContext assetLoaderContext, float progress)
	{
	}

	private void OnBaseModelMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		Debug.Log("Base Model loaded:" + FileUtils.GetShortFilename(assetLoaderContext.Filename));
		_baseAnimation = assetLoaderContext.RootGameObject.GetComponent<Animation>();
		for (int num = _loadedAnimations.Count - 1; num >= 0; num--)
		{
			AddAnimation(_loadedAnimations[num]);
			_loadedAnimations.RemoveAt(num);
		}
	}

	private void OnBaseModelLoad(AssetLoaderContext assetLoaderContext)
	{
	}
}
