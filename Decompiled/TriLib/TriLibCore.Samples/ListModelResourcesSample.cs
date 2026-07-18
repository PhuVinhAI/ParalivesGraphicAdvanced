using System.Collections.Generic;
using TriLibCore.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace TriLibCore.Samples;

public class ListModelResourcesSample : MonoBehaviour
{
	[SerializeField]
	private Text ResourcesText;

	private GameObject _loadedGameObject;

	private string ModelPath => "Models/TriLibSampleModel.obj";

	public void LoadModel()
	{
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		AssetLoaderFilePicker.Create().LoadModelFromFilePickerAsync("Select a Model file", OnLoad, OnMaterialsLoad, OnProgress, OnBeginLoad, OnError, null, assetLoaderOptions);
	}

	private void Start()
	{
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		AssetLoader.LoadModelFromFile(ModelPath, OnLoad, OnMaterialsLoad, OnProgress, OnError, null, assetLoaderOptions);
	}

	private void OnBeginLoad(bool filesSelected)
	{
		if (filesSelected)
		{
			Debug.Log("User selected a Model.");
			if (_loadedGameObject != null)
			{
				Object.Destroy(_loadedGameObject);
			}
			ResourcesText.text = "Loading Model";
			_loadedGameObject = null;
		}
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
		string text = "";
		string filename = assetLoaderContext.Filename;
		if (!string.IsNullOrEmpty(filename))
		{
			text = text + "Model: '" + filename + "'\n";
		}
		foreach (KeyValuePair<ITexture, TextureLoadingContext> item in (IEnumerable<KeyValuePair<ITexture, TextureLoadingContext>>)assetLoaderContext.LoadedTextures)
		{
			string resolvedFilename = item.Key.ResolvedFilename;
			if (!string.IsNullOrEmpty(resolvedFilename))
			{
				text = text + "Texture: '" + resolvedFilename + "'\n";
			}
		}
		foreach (KeyValuePair<string, string> item2 in (IEnumerable<KeyValuePair<string, string>>)assetLoaderContext.LoadedExternalData)
		{
			string value = item2.Value;
			if (!string.IsNullOrEmpty(value))
			{
				text = text + "External Data: '" + value + "'\n";
			}
		}
		ResourcesText.text = text;
	}

	private void OnLoad(AssetLoaderContext assetLoaderContext)
	{
		Debug.Log("Model loaded. Loading materials.");
		_loadedGameObject = assetLoaderContext.RootGameObject;
	}
}
