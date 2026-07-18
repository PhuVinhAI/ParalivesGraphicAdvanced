using System.IO;
using UnityEngine;

namespace TriLibCore.Samples;

public class LoadModelFromStreamSample : MonoBehaviour
{
	private string ModelPath => "Models/TriLibSampleModel.obj";

	private void Start()
	{
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		assetLoaderOptions.ExternalDataMapper = ScriptableObject.CreateInstance<ExternalDataMapperSample>();
		assetLoaderOptions.TextureMapper = ScriptableObject.CreateInstance<TextureMapperSample>();
		AssetLoader.LoadModelFromStream(File.OpenRead(ModelPath), ModelPath, null, OnLoad, OnMaterialsLoad, OnProgress, OnError, null, assetLoaderOptions);
	}

	private void OnError(IContextualizedError obj)
	{
		Debug.LogError($"An error occurred while loading your Model: {obj.GetInnerException()}");
	}

	private void OnProgress(AssetLoaderContext assetLoaderContext, float progress)
	{
		Debug.Log($"Loading Model. Progress: {progress:P}");
	}

	private void OnMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		Debug.Log("Materials loaded. Model fully loaded.");
	}

	private void OnLoad(AssetLoaderContext assetLoaderContext)
	{
		Debug.Log("Model loaded. Loading materials.");
	}
}
